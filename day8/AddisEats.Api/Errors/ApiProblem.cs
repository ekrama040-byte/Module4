using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Errors;

public static class ApiProblem
{
    public static ObjectResult Create(
        HttpContext httpContext,
        int statusCode,
        string code,
        string title,
        string detail,
        IDictionary<string, string[]>? errors = null)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (errors is { Count: > 0 })
        {
            problem.Extensions["errors"] = errors;
        }

        return new ObjectResult(problem)
        {
            StatusCode = statusCode
        };
    }

    public static ObjectResult FromError(HttpContext httpContext, Error error) =>
        Create(httpContext, error.StatusCode, error.Code, error.Title, error.Detail);
}