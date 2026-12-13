namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// Authenticated but not allowed to perform the action (403 FORBIDDEN).
/// </summary>
public sealed class ForbiddenException : AppException
{
    public ForbiddenException(
        string message = "You are not allowed to perform this action.",
        string code = "FORBIDDEN",
        Exception? innerException = null)
        : base(StatusCodes.Status403Forbidden, code, message, innerException: innerException)
    {
    }
}
