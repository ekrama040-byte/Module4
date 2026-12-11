using AddisEats.Api.Notifications;

namespace AddisEats.Api.Events;

public class OrderPlacedNotificationHandler : IOrderEventHandler
{
    private readonly IEmailSender _emailSender;
    private readonly ILogger<OrderPlacedNotificationHandler> _logger;

    public OrderPlacedNotificationHandler(IEmailSender emailSender, ILogger<OrderPlacedNotificationHandler> logger)
    {
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task HandleAsync(OrderPlacedEvent evt, CancellationToken ct = default)
    {
        try
        {
            var (subject, html, plain) = OrderConfirmationTemplate.Render(
                evt.OrderId,
                evt.CustomerName,
                evt.RestaurantName,
                evt.TotalEtb,
                evt.CreatedAtUtc);

            var message = new EmailMessage(
                To: evt.CustomerEmail,
                Subject: subject,
                HtmlBody: html,
                PlainTextBody: plain,
                IdempotencyKey: $"order-confirmed:{evt.OrderId}");

            await _emailSender.SendAsync(message, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send confirmation email for Order {OrderId}", evt.OrderId);
        }
    }
}