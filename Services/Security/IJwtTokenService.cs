using EyeCare.Api.Models;

namespace EyeCare.Api.Services.Security;

public sealed record AccessTokenResult(string Token, DateTime ExpiresAt);

public interface IJwtTokenService
{
    /// <summary>
    /// Builds the access token. isVerified is for doctors, admin is for admin permission claims.
    /// </summary>
    AccessTokenResult GenerateAccessToken(User user, int? profileId, bool? isVerified = null, Admin? admin = null);

    /// <summary>Random 64-byte value (Base64). Store only its hash.</summary>
    string GenerateRefreshToken();

    /// <summary>SHA-256 hash used when storing refresh and email tokens.</summary>
    string HashToken(string token);
}