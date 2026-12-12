private async Task HandleOrderStatusChangedAsync(
    OrderStatusChangedEvent e, List<INotificationChannel> channels, CancellationToken ct)
{
    // 1. Real-time push (change-only DTO, no PII)
    var changeDto = new OrderStatusChangedDto(e.OrderId, e.NewStatus, e.ChangedAtUtc);
    await _hubContext.Clients
        .Group(OrderHub.OrderGroup(e.OrderId))
        .SendAsync("OrderStatusChanged", changeDto, ct);

    // 2. Durable notification channel (SMS)
    var tpl = NotificationTemplates.OrderStatusUpdated(
        e.OrderId, e.CustomerName, e.NewStatus, e.ChangedAtUtc);

    var smsPayload = new NotificationPayload(
        e.CustomerId, e.CustomerPhone, tpl.Subject, tpl.Html, tpl.Text,
        $"order-status-sms:{e.OrderId}:{e.NewStatus}", IsTransactional: true);

    await DispatchWithRetryAsync(channels.First(c => c.ChannelName == "Sms"), smsPayload, true, ct);
}