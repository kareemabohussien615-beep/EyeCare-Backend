using Microsoft.AspNetCore.Http;

namespace EyeCare.Api.Common.Exceptions;

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message = "The requested resource was not found.", string code = "NOT_FOUND")
        : base(StatusCodes.Status404NotFound, code, message)
    {
    }
}
