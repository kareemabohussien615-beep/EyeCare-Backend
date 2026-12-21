using EyeCare.Api.Common.Responses;

namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// Base class for exceptions that map to a specific HTTP status code and API error code.
/// </summary>
public class AppException : Exception
{
    public AppException(
        int statusCode,
        string code,
        string message,
        IEnumerable<ApiError>? errors = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        Code = code;
        Errors = errors?.ToList();
    }

    public int StatusCode { get; }

    public string Code { get; }

    public IReadOnlyList<ApiError>? Errors { get; }
}
