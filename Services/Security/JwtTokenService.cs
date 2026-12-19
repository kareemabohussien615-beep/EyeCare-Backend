using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Models;
using EyeCare.Api.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EyeCare.Api.Services.Security;

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
    }

    public AccessTokenResult GenerateAccessToken(User user, int? profileId, bool? isVerified = null, Admin? admin = null)
    {
        // Claims Contract (Team Rules, section 5). Names are fixed.
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("role", user.Role),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (profileId.HasValue)
        {
            claims.Add(new Claim("profileId", profileId.Value.ToString()));
        }

        if (user.Role == Roles.Doctor && isVerified.HasValue)
        {
            claims.Add(new Claim("isVerified", ToClaimBool(isVerified.Value)));
        }

        if (user.Role == Roles.Admin && admin is not null)
        {
            claims.Add(new Claim("canManageUsers", ToClaimBool(admin.CanManageUsers)));
            claims.Add(new Claim("canManageDoctors", ToClaimBool(admin.CanManageDoctors)));
            claims.Add(new Claim("canManagePharmacies", ToClaimBool(admin.CanManagePharmacies)));
            claims.Add(new Claim("canMonitorActivity", ToClaimBool(admin.CanMonitorActivity)));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(_settings.AccessTokenMinutes);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AccessTokenResult(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    public string GenerateRefreshToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public string HashToken(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string ToClaimBool(bool value) => value ? "true" : "false";
}