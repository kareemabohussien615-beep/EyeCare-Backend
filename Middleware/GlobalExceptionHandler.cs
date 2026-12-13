using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.Common.Responses;
using Microsoft.AspNetCore.Diagnostics;

namespace EyeCare.Api.Middleware;

/// <summary>
/// Translates every unhandled exception into the unified API error envelope.
/// Expected failures (<see cref="AppException"/>) keep their status code and code;
/// anything else becomes a generic 500 INTERNAL_ERROR without leaking details.
/// </summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
        {
            // The response is already being sent, nothing can be rewritten.
            logger.LogWarning(
                "Cannot handle {ExceptionType}: the response has already started. TraceId: {TraceId}",
                exception.GetType().Name,
                ApiResponseContext.TraceId);

            return false;
        }

        ApiResponse<object> response;
        int statusCode;

        if (exception is AppException appException)
        {
            statusCode = appException.StatusCode;
            response = ApiResponse<object>.Fail(
                appException.Code,
                appException.Message,
                appException.Errors);

            logger.LogWarning(
                "Handled application exception {Code} with status {StatusCode}. TraceId: {TraceId}",
                appException.Code,
                appException.StatusCode,
                response.TraceId);
        }
        else
        {
            statusCode = StatusCodes.Status500InternalServerError;
            response = ApiResponse<object>.Fail(
                "INTERNAL_ERROR",
                "An unexpected error occurred. Please try again later.");

            logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                response.TraceId);
        }

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/json";

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}
