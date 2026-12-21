using EyeCare.Api.Common.Responses;
using Microsoft.AspNetCore.Http;

namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// Business-level field validation failure thrown from services.
/// Request validation is handled by the validation filter and never goes through exceptions.
/// </summary>
public sealed class ValidationException : AppException
{
    public ValidationException(string message = "Validation failed", IEnumerable<ApiError>? errors = null)
        : base(StatusCodes.Status400BadRequest, "VALIDATION_ERROR", message, errors)
    {
    }

    public ValidationException(IEnumerable<ApiError> errors, string message = "Validation failed")
        : this(message, errors)
    {
    }
}
