using Microsoft.AspNetCore.Http;

namespace EyeCare.Api.Common.Exceptions;

public sealed class BadRequestException : AppException
{
    public BadRequestException(string message = "The request is invalid.", string code = "BAD_REQUEST")
        : base(StatusCodes.Status400BadRequest, code, message)
    {
    }
}
