using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.DTOs.Auth;
using EyeCare.Api.Models;
using EyeCare.Api.Options;
using EyeCare.Api.Repositories.Interfaces;
using EyeCare.Api.Services.Security;
using Microsoft.Extensions.Options;

namespace EyeCare.Api.Services.Auth;

public sealed class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwt;
    private readonly JwtSettings _settings;

    public AuthService(
        IUnitOfWork uow,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwt,
        IOptions<JwtSettings> options)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
        _jwt = jwt;
        _settings = options.Value;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _uow.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        // Same error for an unknown email and a wrong password.
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.", "INVALID_CREDENTIALS");
        }

        if (!user.IsEmailVerified)
        {
            throw new ForbiddenException("Please verify your email before logging in.", "EMAIL_NOT_VERIFIED");
        }

        if (!user.IsActive)
        {
            var message = user.Role == Roles.Pharmacist
                ? "Your pharmacist account is pending admin approval."
                : "Your account is disabled.";

            throw new ForbiddenException(message, "ACCOUNT_DISABLED");
        }

        return await IssueTokensAsync(user, null, ct);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var hash = _jwt.HashToken(request.RefreshToken);
        var stored = await _uow.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

        if (stored is null)
        {
            throw InvalidRefreshToken();
        }

        // A revoked token was used again: revoke every token of this user.
        if (stored.RevokedAt is not null)
        {
            await RevokeAllAsync(stored.UserId, ct);
            throw InvalidRefreshToken();
        }

        if (stored.ExpiresAt <= DateTime.UtcNow)
        {
            throw InvalidRefreshToken();
        }

        var user = await _uow.Users.GetByIdAsync(stored.UserId);
        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException("The account is not active.");
        }

        // The new access token is built from fresh data, so approvals show up after a refresh.
        return await IssueTokensAsync(user, stored, ct);
    }

    public async Task LogoutAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var hash = _jwt.HashToken(request.RefreshToken);
        var stored = await _uow.RefreshTokens.FirstOrDefaultAsync(
            t => t.TokenHash == hash && t.RevokedAt == null, ct);

        if (stored is null)
        {
            return;
        }

        stored.RevokedAt = DateTime.UtcNow;
        _uow.RefreshTokens.Update(stored);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<UserDto> GetCurrentUserAsync(int userId, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        if (user is null)
        {
            throw new UnauthorizedException("The account no longer exists.");
        }

        var profile = await LoadProfileAsync(user, ct);
        return AuthMapper.ToUserDto(user, profile);
    }

    private async Task<AuthResponse> IssueTokensAsync(User user, RefreshToken? replacing, CancellationToken ct)
    {
        var profile = await LoadProfileAsync(user, ct);

        bool? isVerified = user.Role == Roles.Doctor
            ? profile.VerificationStatus == VerificationStatuses.Verified
            : null;

        var accessToken = _jwt.GenerateAccessToken(user, profile.ProfileId, isVerified, profile.Admin);

        var rawRefreshToken = _jwt.GenerateRefreshToken();
        var newHash = _jwt.HashToken(rawRefreshToken);
        var now = DateTime.UtcNow;

        await _uow.RefreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.UserId,
            TokenHash = newHash,
            CreatedAt = now,
            ExpiresAt = now.AddDays(_settings.RefreshTokenDays)
        }, ct);

        // Rotation: the old token is revoked in the same save as the new one is added.
        if (replacing is not null)
        {
            replacing.RevokedAt = now;
            replacing.ReplacedByTokenHash = newHash;
            _uow.RefreshTokens.Update(replacing);
        }

        await _uow.SaveChangesAsync(ct);

        return AuthMapper.ToAuthResponse(accessToken, rawRefreshToken, AuthMapper.ToUserDto(user, profile));
    }

    private async Task<UserProfileInfo> LoadProfileAsync(User user, CancellationToken ct)
    {
        switch (user.Role)
        {
            case Roles.Patient:
                var patient = await _uow.Patients.FirstOrDefaultAsync(p => p.UserId == user.UserId, ct);
                return new UserProfileInfo(patient?.PatientId, patient?.FullName, null, null);

            case Roles.Doctor:
                var doctor = await _uow.Doctors.FirstOrDefaultAsync(d => d.UserId == user.UserId, ct);
                return new UserProfileInfo(doctor?.DoctorId, doctor?.FullName, doctor?.VerificationStatus, null);

            case Roles.Pharmacist:
                var pharmacist = await _uow.Pharmacists.FirstOrDefaultAsync(p => p.UserId == user.UserId, ct);
                return new UserProfileInfo(pharmacist?.PharmacistId, null, null, null);

            case Roles.Admin:
                var admin = await _uow.Admins.FirstOrDefaultAsync(a => a.UserId == user.UserId, ct);
                return new UserProfileInfo(admin?.AdminId, null, null, admin);

            default:
                return new UserProfileInfo(null, null, null, null);
        }
    }

    private async Task RevokeAllAsync(int userId, CancellationToken ct)
    {
        var tokens = await _uow.RefreshTokens.FindAsync(t => t.UserId == userId && t.RevokedAt == null, ct);
        var now = DateTime.UtcNow;

        foreach (var token in tokens)
        {
            token.RevokedAt = now;
            _uow.RefreshTokens.Update(token);
        }

        await _uow.SaveChangesAsync(ct);
    }

    private static UnauthorizedException InvalidRefreshToken()
        => new("Invalid, expired or revoked refresh token.");
}