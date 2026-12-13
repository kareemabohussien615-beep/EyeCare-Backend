using EyeCare.Api.Common.Responses;

namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// Business-level field errors thrown from services (400 VALIDATION_ERROR).
/// Request/model validation does not go through this exception; it is returned
/// directly by the validation pipeline.
/// </summary>
public sealed class ValidationException : AppException
{
    public ValidationException(IEnumerable<ApiError> errors, string message = "Validation failed")
        : base(StatusCodes.Status400BadRequest, "VALIDATION_ERROR", message, errors)
    {
    }

    public ValidationException(string field, string message)
        : base(
            StatusCodes.Status400BadRequest,
            "VALIDATION_ERROR",
            "Validation failed",
            [new ApiError(field, message)])
    {
    }

    public ValidationException(string message)
        : base(
            StatusCodes.Status400BadRequest,
            "VALIDATION_ERROR",
            message,
            [new ApiError(string.Empty, message)])
    {
    }
}
