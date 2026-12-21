using Microsoft.AspNetCore.Http;

namespace EyeCare.Api.Common.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(string message = "The resource already exists.", string code = "CONFLICT")
        : base(StatusCodes.Status409Conflict, code, message)
    {
    }
}
