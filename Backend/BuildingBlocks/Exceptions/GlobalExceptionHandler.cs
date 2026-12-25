using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Backend.BuildingBlocks.Exceptions;

public sealed class DomainException(string message, int statusCode = StatusCodes.Status400BadRequest, string? title = null)
    : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title ?? "Domain error";
}

public sealed class ConcurrencyException(string message = "The resource was modified by another request.")
    : Exception(message);

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            DomainException de => (de.StatusCode, de.Title, de.Message),
            ConcurrencyException ce => (StatusCodes.Status409Conflict, "Concurrency conflict", ce.Message),
            UnauthorizedAccessException ue => (StatusCodes.Status401Unauthorized, "Unauthorized", ue.Message),
            KeyNotFoundException knf => (StatusCodes.Status404NotFound, "Not found", knf.Message),
            _ => (StatusCodes.Status500InternalServerError, "Internal server error", "An unexpected error occurred.")
        };

        if (statusCode >= 500)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
        }

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
