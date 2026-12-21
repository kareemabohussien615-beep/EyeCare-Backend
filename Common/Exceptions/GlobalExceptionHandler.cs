using EyeCare.Api.Common.Responses;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// Converts every unhandled exception into the unified API envelope.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private const string InternalErrorMessage = "An unexpected error occurred. Please try again later.";

    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
        {
            _logger.LogWarning(
                exception,
                "The response has already started, so the error envelope cannot be written. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
            return false;
        }

        var traceId = httpContext.TraceIdentifier;

        if (exception is AppException appException)
        {
            _logger.LogWarning(
                "Handled application exception {ErrorCode} with status {StatusCode}. TraceId: {TraceId}, {Method} {Path}",
                appException.Code,
                appException.StatusCode,
                traceId,
                httpContext.Request.Method,
                httpContext.Request.Path);

            var appResponse = ApiResponse<object>.Fail(
                appException.Code,
                appException.Message,
                appException.Errors);

            httpContext.Response.StatusCode = appException.StatusCode;
            await httpContext.Response.WriteAsJsonAsync(appResponse, cancellationToken: cancellationToken);
            return true;
        }

        _logger.LogError(
            exception,
            "Unhandled exception. TraceId: {TraceId}, {Method} {Path}",
            traceId,
            httpContext.Request.Method,
            httpContext.Request.Path);

        List<ApiError>? errors = null;
        if (_environment.IsDevelopment())
        {
            errors =
            [
                new ApiError("stackTrace", exception.StackTrace ?? "Stack trace is not available.")
            ];
        }

        var response = ApiResponse<object>.Fail("INTERNAL_ERROR", InternalErrorMessage, errors);
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken: cancellationToken);
        return true;
    }
}
