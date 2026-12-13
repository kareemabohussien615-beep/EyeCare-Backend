using System.Diagnostics;

namespace EyeCare.Api.Middleware;

/// <summary>
/// Logs one line per request with the method, path, final status code, duration
/// and trace id. Bodies, headers, tokens and query strings are deliberately not logged.
/// Registered as the outermost application middleware so it observes the final
/// status produced by the exception handler and the status-code pages middleware.
/// </summary>
public sealed class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext httpContext)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await next(httpContext);
        }
        finally
        {
            stopwatch.Stop();

            logger.LogInformation(
                "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds:0.0} ms (traceId: {TraceId})",
                httpContext.Request.Method,
                httpContext.Request.Path.Value,
                httpContext.Response.StatusCode,
                stopwatch.Elapsed.TotalMilliseconds,
                Activity.Current?.Id ?? httpContext.TraceIdentifier);
        }
    }
}
