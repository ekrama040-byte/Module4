using System.Text.Json;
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
        var argsJson = JsonSerializer.Serialize(context.ActionArguments);

        _logger.LogInformation(
            "AUDIT Action={ActionName} Arguments={Arguments} TraceId={TraceId}",
            actionName,
            argsJson,
            context.HttpContext.TraceIdentifier);
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}