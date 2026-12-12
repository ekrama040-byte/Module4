using AddisEats.Api.Ai;
using AddisEats.Api.Dtos;
using AddisEats.Api.Events;
using AddisEats.Api.Hubs;
using AddisEats.Api.Models;
using AddisEats.Api.Notifications;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Background;

public class NotificationWorker : BackgroundService
{
    private const int MaxAttempts = 5;
    private readonly IBackgroundJobQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDeadLetterStore _deadLetters;
    private readonly IHubContext<OrderHub> _hubContext;
    private readonly ILogger<NotificationWorker> _logger;

    public NotificationWorker(
        IBackgroundJobQueue queue,
        IServiceScopeFactory scopeFactory,
        IDeadLetterStore deadLetters,
        IHubContext<OrderHub> hubContext,
        ILogger<NotificationWorker> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _deadLetters = deadLetters;
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var job in _queue.DequeueAllAsync(stoppingToken))
            {
                using var scope = _scopeFactory.CreateScope();
                var channels = scope.ServiceProvider.GetServices<INotificationChannel>().ToList();

                switch (job)
                {
                    case OrderPlacedEvent placed:
                        await HandleOrderPlacedAsync(placed, channels, stoppingToken);
                        break;

                    case OrderStatusChangedEvent statusChanged:
                        await HandleOrderStatusChangedAsync(statusChanged, channels, stoppingToken);
                        break;

                    case ComplaintSubmittedEvent complaint:
                        await HandleComplaintAsync(complaint, scope.ServiceProvider, stoppingToken);
                        break;
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("NotificationWorker stopped cleanly.");
        }
    }

    private async Task HandleOrderPlacedAsync(
        OrderPlacedEvent e, List<INotificationChannel> channels, CancellationToken ct)
    {
        var customerTpl = NotificationTemplates.OrderConfirmed(
            e.OrderId, e.CustomerName, e.RestaurantName, e.TotalEtb, e.CreatedAtUtc);

        var customerEmail = new NotificationPayload(
            e.CustomerId, e.CustomerEmail, customerTpl.Subject, customerTpl.Html, customerTpl.Text,
            $"order-confirmed-email:{e.OrderId}", IsTransactional: true);

        var customerSms = new NotificationPayload(
            e.CustomerId, e.CustomerPhone, customerTpl.Subject, customerTpl.Html, customerTpl.Text,
            $"order-confirmed-sms:{e.OrderId}", IsTransactional: true);

        var restTpl = NotificationTemplates.RestaurantNewOrder(
            e.OrderId, e.RestaurantName, e.TotalEtb, e.CreatedAtUtc);

        var restaurantEmail = new NotificationPayload(
            e.RestaurantId, e.RestaurantEmail, restTpl.Subject, restTpl.Html, restTpl.Text,
            $"restaurant-new-order-email:{e.OrderId}", IsTransactional: true);

        await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Email"), customerEmail, ct);
        await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Sms"), customerSms, ct);
        await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Email"), restaurantEmail, ct);
    }

    private async Task HandleOrderStatusChangedAsync(
        OrderStatusChangedEvent e, List<INotificationChannel> channels, CancellationToken ct)
    {
        var changeDto = new OrderStatusChangedDto(e.OrderId, e.NewStatus, e.ChangedAtUtc);
        await _hubContext.Clients
            .Group(OrderHub.OrderGroup(e.OrderId))
            .SendAsync("OrderStatusChanged", changeDto, ct);

        var tpl = NotificationTemplates.OrderStatusUpdated(
            e.OrderId, e.CustomerName, e.NewStatus, e.ChangedAtUtc);

        var smsPayload = new NotificationPayload(
            e.CustomerId, e.CustomerPhone, tpl.Subject, tpl.Html, tpl.Text,
            $"order-status-sms:{e.OrderId}:{e.NewStatus}", IsTransactional: true);

        await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Sms"), smsPayload, ct);
    }

    private async Task HandleComplaintAsync(
        ComplaintSubmittedEvent submitted, IServiceProvider sp, CancellationToken ct)
    {
        var sanitized = ComplaintPiiSanitizer.Sanitize(submitted.Text);
        var aiClient = sp.GetRequiredService<IAiClient>();
        var complaintService = sp.GetRequiredService<IComplaintService>();

        var aiResult = await aiClient.ClassifyComplaintAsync(sanitized, ct);
        if (aiResult.IsSuccess)
        {
            var c = aiResult.Value!;
            var queue = c.Category == ComplaintCategory.Other
                ? "default-review"
                : c.Category.ToString().ToLowerInvariant();
            complaintService.ApplyClassification(submitted.ComplaintId, c, queue);
        }
        else
        {
            complaintService.ApplyClassification(
                submitted.ComplaintId,
                ClassificationValidator.FallbackOther(),
                "default-review");
        }
    }

    private async Task DispatchWithRetryAsync(
        INotificationChannel channel, NotificationPayload payload, CancellationToken ct)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                await channel.SendAsync(payload, ct);
                return;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (attempt < MaxAttempts)
            {
                var delayMs = (int)Math.Pow(2, attempt) * 200;
                _logger.LogWarning(
                    ex,
                    "{Channel} attempt {Attempt}/{MaxAttempts} failed for IdempotencyKey={IdempotencyKey}; retrying in {DelayMs}ms",
                    channel.ChannelName, attempt, MaxAttempts, payload.IdempotencyKey, delayMs);

                await Task.Delay(delayMs, ct);
            }
            catch (Exception ex)
            {
                _deadLetters.Add(new DeadLetterNotification(
                    Guid.NewGuid(),
                    channel.ChannelName,
                    payload.IdempotencyKey,
                    payload.RecipientAddress,
                    ex.Message,
                    MaxAttempts,
                    DateTime.UtcNow));

                _logger.LogError(
                    ex,
                    "{Channel} failed after {MaxAttempts} attempts for IdempotencyKey={IdempotencyKey}; dead-lettered",
                    channel.ChannelName, MaxAttempts, payload.IdempotencyKey);
            }
        }
    }
}