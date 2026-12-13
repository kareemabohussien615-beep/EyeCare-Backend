namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// A business rule violation that is not a validation issue (400 BAD_REQUEST).
/// </summary>
public sealed class BadRequestException : AppException
{
    public BadRequestException(
        string message = "The request is invalid.",
        string code = "BAD_REQUEST",
        Exception? innerException = null)
        : base(StatusCodes.Status400BadRequest, code, message, innerException: innerException)
    {
    }
}
