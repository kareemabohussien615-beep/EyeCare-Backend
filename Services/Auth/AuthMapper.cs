using EyeCare.Api.DTOs.Auth;
using EyeCare.Api.Models;
using EyeCare.Api.Services.Security;

namespace EyeCare.Api.Services.Auth;

/// <summary>
/// Role-specific data that lives outside the User table:
/// profile id, full name (patients and doctors only), doctor verification status
/// and the admin permissions.
/// </summary>
public sealed record UserProfileInfo(
    int? ProfileId,
    string? FullName,
    string? VerificationStatus,
    Admin? Admin);

/// <summary>
/// The only place that builds UserDto and AuthResponse.
/// </summary>
public static class AuthMapper
{
    public static UserDto ToUserDto(User user, UserProfileInfo profile) => new(
        user.UserId,
        user.Email,
        user.Role,
        user.Phone,
        profile.FullName,
        profile.ProfileId,
        user.IsEmailVerified,
        profile.VerificationStatus);

    public static AuthResponse ToAuthResponse(AccessTokenResult accessToken, string refreshToken, UserDto user) => new(
        accessToken.Token,
        refreshToken,
        accessToken.ExpiresAt,
        user);
}