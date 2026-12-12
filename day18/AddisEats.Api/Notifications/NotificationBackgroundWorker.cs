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
    var sanitized = ComplaintPiiSanitizer.Sanitize(submitted.Text);
    var afterLen = sanitized.Length;

    _logger.LogInformation(
        "Sanitized Complaint {ComplaintId} before AI call: LengthBefore={LengthBefore} LengthAfter={LengthAfter}",
        submitted.ComplaintId, beforeLen, afterLen);

    var aiClient = scope.ServiceProvider.GetRequiredService<IAiClient>();
    var complaintService = scope.ServiceProvider.GetRequiredService<IComplaintService>();
    var aiResult = await aiClient.ClassifyComplaintAsync(sanitized, stoppingToken);

    if (aiResult.IsSuccess)
    {
        var classification = aiResult.Value!;
        var queue = classification.Category == ComplaintCategory.Other
            ? "default-review"
            : classification.Category.ToString().ToLowerInvariant();

        complaintService.ApplyClassification(submitted.ComplaintId, classification, queue);
    }
    else
    {
        // Any provider timeout, error, or invalid output is coerced to Other (never throws)
        _logger.LogWarning(
            "AI classification failed for Complaint {ComplaintId} with Code={ErrorCode}; coercing to Other",
            submitted.ComplaintId, aiResult.Error!.Code);

        complaintService.ApplyClassification(
            submitted.ComplaintId,
            ClassificationValidator.FallbackOther(),
            "default-review");
    }
    break;
}