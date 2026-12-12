namespace AddisEats.Api.Notifications;

public record EmailMessage(
    string To,
    string Subject,
    string HtmlBody,
    string PlainTextBody,
    string IdempotencyKey
);