using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace EyeCare.Api.Common.Responses;

/// <summary>
/// Writes the unified envelope for responses that would otherwise have an empty body
/// (for example unknown route 404, 405 and 415).
/// </summary>
public static class StatusCodePagesWriter
{
    public static async Task WriteAsync(StatusCodeContext context)
    {
        var httpContext = context.HttpContext;
        var response = httpContext.Response;

        if (response.HasStarted)
        {
            return;
        }

        var (code, message) = response.StatusCode switch
        {
            StatusCodes.Status400BadRequest => ("BAD_REQUEST", "The request is invalid."),
            StatusCodes.Status401Unauthorized => ("UNAUTHORIZED", "Authentication is required."),
            StatusCodes.Status403Forbidden => ("FORBIDDEN", "You do not have permission to access this resource."),
            StatusCodes.Status404NotFound => ("NOT_FOUND", "The requested resource was not found."),
            StatusCodes.Status405MethodNotAllowed => ("METHOD_NOT_ALLOWED", "The HTTP method is not allowed for this resource."),
            StatusCodes.Status415UnsupportedMediaType => ("UNSUPPORTED_MEDIA_TYPE", "The request media type is not supported."),
            StatusCodes.Status500InternalServerError => ("INTERNAL_ERROR", "An unexpected error occurred."),
            _ => ("HTTP_ERROR", "The request could not be completed.")
        };

        var payload = ApiResponse<object>.Fail(code, message);
        await response.WriteAsJsonAsync(payload);
    }
}
