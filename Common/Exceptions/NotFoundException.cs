namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// The requested resource does not exist (404 NOT_FOUND).
/// </summary>
public sealed class NotFoundException : AppException
{
    public NotFoundException(
        string message = "The requested resource was not found.",
        string code = "NOT_FOUND",
        Exception? innerException = null)
        : base(StatusCodes.Status404NotFound, code, message, innerException: innerException)
    {
    }
}
