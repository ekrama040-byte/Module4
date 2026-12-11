using AddisEats.Api.Events;
using AddisEats.Api.Models;

namespace AddisEats.Api.Notifications;

public class NotificationBackgroundWorker : BackgroundService
{
    private const int MaxAttempts = 5;
    private readonly IDomainEventBus _eventBus;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDeadLetterStore _deadLetters;
    private readonly ILogger<NotificationBackgroundWorker> _logger;
    private readonly IHubContext<OrderHub> _hubContext;

    public NotificationBackgroundWorker(
        IDomainEventBus eventBus,
        IServiceScopeFactory scopeFactory,
        IDeadLetterStore deadLetters,
        ILogger<NotificationBackgroundWorker> logger)
    {
        _eventBus = eventBus;
        _scopeFactory = scopeFactory;
        _deadLetters = deadLetters;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var evt in _eventBus.ReadAllAsync(stoppingToken))
        {
            using var scope = _scopeFactory.CreateScope();
            var channels = scope.ServiceProvider.GetServices<INotificationChannel>().ToList();

            switch (evt)
            {
                case OrderPlacedEvent placed:
                    await HandleOrderPlacedAsync(placed, channels, stoppingToken);
                    break;
                case OrderStatusChangedEvent statusChanged:
                    await HandleOrderStatusChangedAsync(statusChanged, channels, stoppingToken);
                    break;
                case PromotionalOfferEvent promo:
                    await HandlePromoAsync(promo, channels, stoppingToken);
                    break;
            }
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

        await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Email"), customerEmail, true, ct);
        await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Sms"), customerSms, true, ct);
        await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Email"), restaurantEmail, true, ct);
    }

    private async Task HandleOrderStatusChangedAsync(
        OrderStatusChangedEvent e, List<INotificationChannel> channels, CancellationToken ct)
    {
        var tpl = NotificationTemplates.OrderStatusUpdated(e.OrderId, e.CustomerName, e.NewStatus, e.ChangedAtUtc);

        var smsPayload = new NotificationPayload(
            e.CustomerId, e.CustomerPhone, tpl.Subject, tpl.Html, tpl.Text,
            $"order-status-sms:{e.OrderId}:{e.NewStatus}", IsTransactional: true);

        await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Sms"), smsPayload, true, ct);
    }

    private async Task HandlePromoAsync(
        PromotionalOfferEvent e, List<INotificationChannel> channels, CancellationToken ct)
    { 
        var update = new OrderStatusUpdateDto(e.OrderId, e.NewStatus, e.ChangedAtUtc);
       await _hubContext.Clients
       .Group(OrderHub.OrderGroup(e.OrderId))
       .SendAsync("OrderStatusUpdated", update, ct);
        // Non-transactional: respect user preferences (false = opted out)
        var userOptedIn = false; // Replace with user preference lookup
        var payload = new NotificationPayload(
            e.CustomerId, e.CustomerEmail, "Addis Eats - Special Offer",
            $"<p>{System.Net.WebUtility.HtmlEncode(e.OfferHeadline)}</p>",
            e.OfferHeadline, $"promo-email:{e.CampaignId}:{e.CustomerId}", IsTransactional: false);

        await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Email"), payload, userOptedIn, ct);
    }

    private async Task DispatchWithRetryAsync(
        INotificationChannel channel,
        NotificationPayload payload,
        bool userAllowsMarketing,
        CancellationToken ct)
    {
        // Transactional messages are exempt from user marketing preferences
        if (!payload.IsTransactional && !userAllowsMarketing)
        {
            _logger.LogInformation(
                "Skipped non-transactional {Channel} for IdempotencyKey={IdempotencyKey} due to user preferences",
                channel.ChannelName, payload.IdempotencyKey);
            return;
        }

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                await channel.SendAsync(payload, ct);
                return;
            }
            catch (Exception ex) when (attempt < MaxAttempts)
            {
                var delayMs = (int)Math.Pow(2, attempt) * 200; // 400ms, 800ms, 1600ms, 3200ms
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
                    "{Channel} failed after {MaxAttempts} attempts for IdempotencyKey={IdempotencyKey}; moved to dead-letter table",
                    channel.ChannelName, MaxAttempts, payload.IdempotencyKey);
            }
        }
    }
}