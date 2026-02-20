using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.Api.Infrastructure;

/// <summary>
/// Builds RFC 7807 ProblemDetails for consistent API error responses.
/// </summary>
public static class ProblemDetailsHelper
{
    public static ProblemDetails BadRequest(string title, string detail, string? instance = null)
    {
        return new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = title,
            Status = StatusCodes.Status400BadRequest,
            Detail = detail,
            Instance = instance
        };
    }

    public static ProblemDetails NotFound(string title, string detail, string? instance = null)
    {
        return new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            Title = title,
            Status = StatusCodes.Status404NotFound,
            Detail = detail,
            Instance = instance
        };
    }

    public static ProblemDetails ValidationError(string title, string detail, IDictionary<string, string[]?>? errors = null, string? instance = null)
    {
        var problem = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = title,
            Status = StatusCodes.Status400BadRequest,
            Detail = detail,
            Instance = instance
        };
        if (errors != null)
            problem.Extensions["errors"] = errors;
        return problem;
    }

    public static ProblemDetails ServerError(string title, string detail, bool includeTrace = false, string? trace = null)
    {
        var problem = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            Title = title,
            Status = StatusCodes.Status500InternalServerError,
            Detail = detail
        };
        if (includeTrace && !string.IsNullOrEmpty(trace))
            problem.Extensions["traceId"] = trace;
        return problem;
    }
}
