using EyeCare.Api.Common.Responses;

namespace EyeCare.Api.Common.Exceptions;

/// <summary>
/// Base exception for expected application failures that are translated
/// into the unified API error envelope by the global exception handler.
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

    public List<ApiError>? Errors { get; }
}
