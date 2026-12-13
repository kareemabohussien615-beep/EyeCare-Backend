using EyeCare.Api.Common.Responses;
using EyeCare.Api.Middleware;
using Microsoft.AspNetCore.Diagnostics;

namespace EyeCare.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Logs one line per request (method, path, status, duration, trace id).
    /// Must stay the outermost application middleware so it sees the final status.
    /// </summary>
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app) =>
        app.UseMiddleware<RequestLoggingMiddleware>();

    /// <summary>
    /// Registers the global exception handler (IExceptionHandler based,
    /// no custom try/catch middleware).
    /// </summary>
    public static IApplicationBuilder UseApiExceptionHandling(this IApplicationBuilder app) =>
        app.UseExceptionHandler();

    /// <summary>
    /// Ensures responses with an empty body (unknown route 404, 405, 415, 401, ...)
    /// still follow the unified API contract.
    /// </summary>
    public static IApplicationBuilder UseApiStatusCodePages(this IApplicationBuilder app) =>
        app.UseStatusCodePages(WriteStatusCodeResponseAsync);

    private static async Task WriteStatusCodeResponseAsync(StatusCodeContext context)
    {
        var httpContext = context.HttpContext;

        if (httpContext.Response.HasStarted)
        {
            return;
        }

        var (code, message) = httpContext.Response.StatusCode switch
        {
            StatusCodes.Status400BadRequest => ("BAD_REQUEST", "The request is invalid."),
            StatusCodes.Status401Unauthorized => ("UNAUTHORIZED", "Authentication is required."),
            StatusCodes.Status403Forbidden => ("FORBIDDEN", "You are not allowed to perform this action."),
            StatusCodes.Status404NotFound => ("NOT_FOUND", "The requested resource was not found."),
            StatusCodes.Status405MethodNotAllowed => ("METHOD_NOT_ALLOWED", "The HTTP method is not allowed for this resource."),
            StatusCodes.Status406NotAcceptable => ("NOT_ACCEPTABLE", "The requested response format is not supported."),
            StatusCodes.Status408RequestTimeout => ("REQUEST_TIMEOUT", "The request timed out."),
            StatusCodes.Status415UnsupportedMediaType => ("UNSUPPORTED_MEDIA_TYPE", "The request media type is not supported."),
            StatusCodes.Status429TooManyRequests => ("TOO_MANY_REQUESTS", "Too many requests. Please try again later."),
            >= StatusCodes.Status500InternalServerError => ("INTERNAL_ERROR", "An unexpected error occurred. Please try again later."),
            _ => ("HTTP_ERROR", "The request could not be completed.")
        };

        httpContext.Response.ContentType = "application/json";

        await httpContext.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(code, message));
    }
}
