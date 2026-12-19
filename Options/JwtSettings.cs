using System.ComponentModel.DataAnnotations;

namespace EyeCare.Api.Options;

/// <summary>
/// JWT settings. SecretKey must come from User Secrets, never from a committed file.
/// </summary>
public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Required]
    [MinLength(32)]
    public string SecretKey { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int AccessTokenMinutes { get; init; } = 15;

    [Range(1, 90)]
    public int RefreshTokenDays { get; init; } = 7;
}