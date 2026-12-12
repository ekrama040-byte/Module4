using System.Diagnostics;

namespace AddisEats.Api.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();
        var elapsedMs = stopwatch.ElapsedMilliseconds;
        var method = context.Request.Method;
        var path = context.Request.Path.Value;
        var status = context.Response.StatusCode;
        var correlationId = context.TraceIdentifier;

        if (elapsedMs > 1000)
        {
            _logger.LogWarning(
                "Slow request {Method} {Path} responded {StatusCode} in {ElapsedMs}ms [CorrelationId: {CorrelationId}]",
                method, path, status, elapsedMs, correlationId);
        }
        else
        {
            _logger.LogInformation(
                "Request {Method} {Path} responded {StatusCode} in {ElapsedMs}ms [CorrelationId: {CorrelationId}]",
                method, path, status, elapsedMs, correlationId);
        }
    }
}