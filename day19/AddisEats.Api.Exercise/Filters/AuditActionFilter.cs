using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

public class AuditActionFilter : IActionFilter
{
    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(ILogger<AuditActionFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var actionName = context.ActionDescriptor.DisplayName;
        var safeArgs = context.ActionArguments.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value is int or long or decimal or bool
                ? kvp.Value
                : $"[{kvp.Value?.GetType().Name ?? "null"} redacted]");

        _logger.LogInformation(
            "AUDIT Action={ActionName} Arguments={@SafeArgs}",
            actionName,
            safeArgs);
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}