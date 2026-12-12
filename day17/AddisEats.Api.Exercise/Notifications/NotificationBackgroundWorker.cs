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
    case ComplaintSubmittedEvent submitted:
    var beforeLen = submitted.Text.Length;
    var sanitized = ComplaintPiiSanitizer.StripPhoneNumbers(submitted.Text);
    var afterLen = sanitized.Length;

    _logger.LogInformation(
        "Sanitized Complaint {ComplaintId} before AI call: LengthBefore={LengthBefore} LengthAfter={LengthAfter}",
        submitted.ComplaintId, beforeLen, afterLen);

    var aiClient = scope.ServiceProvider.GetRequiredService<IAiClient>();
    var complaintService = scope.ServiceProvider.GetRequiredService<IComplaintService>();
    var aiResult = await aiClient.ClassifyComplaintAsync(sanitized, stoppingToken);

    if (aiResult.IsSuccess && aiResult.Value!.Category != ComplaintCategory.Other)
    {
        complaintService.ApplyClassification(
            submitted.ComplaintId, aiResult.Value, aiResult.Value.Category.ToString().ToLowerInvariant());
    }
    else
    {
        complaintService.ApplyClassification(
            submitted.ComplaintId,
            new ComplaintClassification(ComplaintCategory.Other, 0.0, "Routed to default review queue."),
            "default-review");
    }
    break;
}