using AddisEats.Api.Errors;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class RejectUnknownQueryParamsAttribute : ActionFilterAttribute
{
    private readonly HashSet<string> _allowed;

    public RejectUnknownQueryParamsAttribute(params string[] allowedParams)
    {
        _allowed = new HashSet<string>(allowedParams, StringComparer.OrdinalIgnoreCase);
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var unknown = context.HttpContext.Request.Query.Keys
            .Where(key => !_allowed.Contains(key))
            .ToList();

        if (unknown.Count > 0)
        {
            context.Result = ApiProblem.Create(
                StatusCodes.Status400BadRequest,
                "UNKNOWN_QUERY_PARAMETER",
                "Unknown query parameter",
                $"Unrecognized query parameter(s): {string.Join(", ", unknown)}.",
                context.HttpContext.Request.Path);
        }
    }
}