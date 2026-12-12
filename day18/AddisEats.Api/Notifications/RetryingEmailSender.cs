namespace AddisEats.Api.Notifications;

public class RetryingEmailSender : IEmailSender
{
    private readonly FileEmailSender _inner;
    private readonly ILogger<RetryingEmailSender> _logger;
    private readonly int _simulatedTimeouts;
    private int _attemptCounter;

    public RetryingEmailSender(
        FileEmailSender inner,
        IConfiguration config,
        ILogger<RetryingEmailSender> logger)
    {
        _inner = inner;
        _logger = logger;
        _simulatedTimeouts = config.GetValue<int>("Email:SimulateTimeouts", 0);
    }

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        const int maxAttempts = 3;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                if (_attemptCounter < _simulatedTimeouts)
                {
                    _attemptCounter++;
                    throw new TimeoutException($"Simulated SMTP timeout on attempt {attempt}.");
                }

                await _inner.SendAsync(message, ct);
                return;
            }
            catch (TimeoutException ex) when (attempt < maxAttempts)
            {
                var delayMs = (int)Math.Pow(2, attempt) * 200; // 400ms, 800ms
                _logger.LogWarning(
                    ex,
                    "Email send attempt {Attempt} timed out for IdempotencyKey={IdempotencyKey}. Retrying in {DelayMs}ms",
                    attempt, message.IdempotencyKey, delayMs);

                await Task.Delay(delayMs, ct);
            }
        }
    }
}