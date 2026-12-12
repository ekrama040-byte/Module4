using System.Collections.Concurrent;
using System.Text;

namespace AddisEats.Api.Notifications;

public class FileEmailSender : IEmailSender
{
    private static readonly ConcurrentDictionary<string, byte> _sentKeys = new();
    private readonly string _outboxPath;
    private readonly ILogger<FileEmailSender> _logger;

    public FileEmailSender(IConfiguration config, IHostEnvironment env, ILogger<FileEmailSender> logger)
    {
        _logger = logger;
        var configured = config["Email:OutboxPath"] ?? "../addis-eats-outbox";
        _outboxPath = Path.GetFullPath(Path.Combine(env.ContentRootPath, configured));
        Directory.CreateDirectory(_outboxPath);
    }

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        if (!_sentKeys.TryAdd(message.IdempotencyKey, 0))
        {
            _logger.LogInformation(
                "Skipped duplicate email for IdempotencyKey={IdempotencyKey}",
                message.IdempotencyKey);
            return;
        }

        try
        {
            var boundary = $"----=_Part_{Guid.NewGuid():N}";
            var eml = new StringBuilder();
            eml.AppendLine("From: no-reply@addiseats.et");
            eml.AppendLine($"To: {message.To}");
            eml.AppendLine($"Subject: {message.Subject}");
            eml.AppendLine($"X-Idempotency-Key: {message.IdempotencyKey}");
            eml.AppendLine("MIME-Version: 1.0");
            eml.AppendLine($"Content-Type: multipart/alternative; boundary=\"{boundary}\"");
            eml.AppendLine();
            eml.AppendLine($"--{boundary}");
            eml.AppendLine("Content-Type: text/plain; charset=utf-8");
            eml.AppendLine();
            eml.AppendLine(message.PlainTextBody);
            eml.AppendLine();
            eml.AppendLine($"--{boundary}");
            eml.AppendLine("Content-Type: text/html; charset=utf-8");
            eml.AppendLine();
            eml.AppendLine(message.HtmlBody);
            eml.AppendLine();
            eml.AppendLine($"--{boundary}--");

            var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}.eml";
            var fullPath = Path.Combine(_outboxPath, fileName);
            await File.WriteAllTextAsync(fullPath, eml.ToString(), Encoding.UTF8, ct);

            _logger.LogInformation(
                "Wrote email {FileName} for IdempotencyKey={IdempotencyKey}",
                fileName, message.IdempotencyKey);
        }
        catch
        {
            _sentKeys.TryRemove(message.IdempotencyKey, out _);
            throw;
        }
    }
}