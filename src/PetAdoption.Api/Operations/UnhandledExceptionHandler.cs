using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PetAdoption.Api.Operations;

/// <summary>
/// Used outside Development: logs an unhandled error with method, path and
/// trace id (no query string, form or body) and answers with ProblemDetails
/// that carry the same trace id, so a user report can be matched to the log.
/// </summary>
public sealed class UnhandledExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<UnhandledExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = RequestLoggingMiddleware.GetTraceId(httpContext);
        logger.LogError(
            exception,
            "Unhandled error on {Method} {Path} (trace {TraceId})",
            httpContext.Request.Method,
            httpContext.Request.Path.Value,
            traceId);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
                Extensions = { ["traceId"] = traceId }
            }
        });
    }
}
