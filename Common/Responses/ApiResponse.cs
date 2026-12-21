using System.Text.Json.Serialization;

namespace EyeCare.Api.Common.Responses;

/// <summary>
/// The single envelope used for every success and error response in the API.
/// </summary>
public sealed class ApiResponse<T>
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// Error code. Omitted from success responses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Code { get; init; }

    public T? Data { get; init; }

    public List<ApiError>? Errors { get; init; }

    public string TraceId { get; init; } = TraceContext.Current;

    public static ApiResponse<T> Ok(T? data, string message = "Success") => new()
    {
        Success = true,
        Message = message,
        Data = data,
        Errors = null
    };

    public static ApiResponse<T> Fail(string code, string message, IEnumerable<ApiError>? errors = null) => new()
    {
        Success = false,
        Message = message,
        Code = code,
        Data = default,
        Errors = errors?.ToList()
    };
}
