using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace EyeCare.Api.Common.Responses;

/// <summary>
/// Gives the static <see cref="ApiResponse{T}"/> factories access to the current request trace id.
/// </summary>
internal static class TraceContext
{
    private static IHttpContextAccessor? _httpContextAccessor;

    public static void Configure(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public static string Current =>
        _httpContextAccessor?.HttpContext?.TraceIdentifier
        ?? Activity.Current?.Id
        ?? string.Empty;
}
