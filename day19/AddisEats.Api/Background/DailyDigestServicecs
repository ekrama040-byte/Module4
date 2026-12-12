using AddisEats.Api.Notifications;
using AddisEats.Api.Services;

namespace AddisEats.Api.Background;

public class DailyDigestService : BackgroundService
{
    private static readonly TimeZoneInfo AddisTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DailyDigestService> _logger;

    public DailyDigestService(IServiceScopeFactory scopeFactory, ILogger<DailyDigestService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = GetDelayUntilNextAddis2100(DateTime.UtcNow);
            _logger.LogInformation(
                "DailyDigestService scheduled next run in {DelayMinutes:F1} minutes (21:00 EAT)",
                delay.TotalMinutes);

            try
            {
                await Task.Delay(delay, stoppingToken);
                await SendDailyDigestAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("DailyDigestService stopped cleanly.");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DailyDigestService failed; will retry on next scheduled window.");
            }
        }
    }

    internal static TimeSpan GetDelayUntilNextAddis2100(DateTime utcNow)
    {
        var addisNow = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.SpecifyKind(utcNow, DateTimeKind.Utc), AddisTimeZone);

        var nextRunLocal = addisNow.Date.AddHours(21);
        if (addisNow >= nextRunLocal)
        {
            nextRunLocal = nextRunLocal.AddDays(1);
        }

        var nextRunUtc = TimeZoneInfo.ConvertTimeToUtc(nextRunLocal, AddisTimeZone);
        return nextRunUtc - utcNow;
    }

    private async Task SendDailyDigestAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var todayAddis = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, AddisTimeZone).Date;
        var summary = orderService.GetDailySummary(todayAddis);

        var subject = $"Addis Eats - Daily Digest ({todayAddis:yyyy-MM-dd})";
        var text = $"Daily Digest for {todayAddis:yyyy-MM-dd} (EAT)\nTotal Orders: {summary.OrderCount}\nGross Volume: ETB {summary.TotalEtb:N2}";
        var html = $"<!DOCTYPE html><html><body><h2>Daily Digest ({todayAddis:yyyy-MM-dd} EAT)</h2><p>Total Orders: <strong>{summary.OrderCount}</strong><br/>Gross Volume: <strong>ETB {summary.TotalEtb:N2}</strong></p></body></html>";

        var message = new EmailMessage(
            To: "ops@example.test",
            Subject: subject,
            HtmlBody: html,
            PlainTextBody: text,
            IdempotencyKey: $"daily-digest:{todayAddis:yyyy-MM-dd}");

        await emailSender.SendAsync(message, ct);
        _logger.LogInformation("Daily digest sent for {Date} with {OrderCount} orders", todayAddis.ToString("yyyy-MM-dd"), summary.OrderCount);
    }
}