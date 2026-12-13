namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// Missing, expired or invalid credentials/token (401 UNAUTHORIZED).
/// </summary>
public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(
        string message = "Authentication is required.",
        string code = "UNAUTHORIZED",
        Exception? innerException = null)
        : base(StatusCodes.Status401Unauthorized, code, message, innerException: innerException)
    {
    }
}
