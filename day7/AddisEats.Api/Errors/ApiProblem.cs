using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Errors;

public static class ApiProblem
{
    public static ObjectResult Create(
        int statusCode,
        string code,
        string title,
        string detail,
        string? instance = null)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = instance
        };

        problem.Extensions["code"] = code;

        return new ObjectResult(problem)
        {
            StatusCode = statusCode
        };
    }
}