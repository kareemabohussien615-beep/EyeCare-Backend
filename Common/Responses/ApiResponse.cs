using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace EyeCare.Api.Common.Responses;

/// <summary>
/// The single response envelope used for both success and error responses.
/// </summary>
public sealed class ApiResponse<T>
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public string? Code { get; init; }

    public T? Data { get; init; }

    public List<ApiError>? Errors { get; init; }

    public string? TraceId { get; init; }

    /// <summary>
    /// Creates a success envelope for the given data.
    /// </summary>
    public static ApiResponse<T> Ok(T data, string message = "Success") => new()
    {
        Success = true,
        Message = message,
        Code = null,
        Data = data,
        Errors = null,
        TraceId = ApiResponseContext.TraceId
    };

    /// <summary>
    /// Creates an error envelope. <paramref name="errors"/> is only set for validation errors.
    /// </summary>
    public static ApiResponse<T> Fail(string code, string message, List<ApiError>? errors = null) => new()
    {
        Success = false,
        Message = message,
        Code = code,
        Data = default,
        Errors = errors,
        TraceId = ApiResponseContext.TraceId
    };
}

/// <summary>
/// Gives the static response helpers access to the current request so the trace id
/// is always filled automatically. Configured once at startup in Program.cs.
/// </summary>
public static class ApiResponseContext
{
    private static IHttpContextAccessor? _httpContextAccessor;

    public static void Configure(IHttpContextAccessor? httpContextAccessor) =>
        _httpContextAccessor = httpContextAccessor;

    /// <summary>
    /// The W3C trace id of the current request (falls back to the ASP.NET Core trace identifier).
    /// </summary>
    public static string? TraceId =>
        Activity.Current?.Id ?? _httpContextAccessor?.HttpContext?.TraceIdentifier;
}
