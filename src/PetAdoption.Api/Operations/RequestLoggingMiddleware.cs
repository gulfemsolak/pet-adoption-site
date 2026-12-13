using System.Diagnostics;
using System.Globalization;

namespace PetAdoption.Api.Operations;

/// <summary>
/// Logs one line per request with method, path (no query string), status,
/// duration and trace id. Bodies, form fields, query strings, headers and
/// cookies are never logged, so applicant names and emails stay out of the
/// logs (PET-7 / OPS-02).
/// </summary>
public sealed class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var started = Stopwatch.GetTimestamp();
        var failed = false;
        try
        {
            await next(context);
        }
        catch
        {
            failed = true;
            throw;
        }
        finally
        {
            logger.LogInformation(
                "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds} ms (trace {TraceId})",
                context.Request.Method,
                context.Request.Path.Value,
                failed ? StatusCodes.Status500InternalServerError : context.Response.StatusCode,
                Stopwatch.GetElapsedTime(started).TotalMilliseconds.ToString("0.0", CultureInfo.InvariantCulture),
                GetTraceId(context));
        }
    }

    public static string GetTraceId(HttpContext context) =>
        Activity.Current?.Id ?? context.TraceIdentifier;
}
