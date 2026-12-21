using Microsoft.AspNetCore.Http;

namespace EyeCare.Api.Common.Exceptions;

public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Authentication is required.", string code = "UNAUTHORIZED")
        : base(StatusCodes.Status401Unauthorized, code, message)
    {
    }
}
