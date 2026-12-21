using Microsoft.AspNetCore.Http;

namespace EyeCare.Api.Common.Exceptions;

public sealed class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You do not have permission to access this resource.", string code = "FORBIDDEN")
        : base(StatusCodes.Status403Forbidden, code, message)
    {
    }
}
