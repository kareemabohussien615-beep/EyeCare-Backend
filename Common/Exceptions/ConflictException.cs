namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// The resource already exists / duplicate request (409 CONFLICT).
/// </summary>
public sealed class ConflictException : AppException
{
    public ConflictException(
        string message = "The resource already exists.",
        string code = "CONFLICT",
        Exception? innerException = null)
        : base(StatusCodes.Status409Conflict, code, message, innerException: innerException)
    {
    }
}
