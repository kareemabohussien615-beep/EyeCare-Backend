using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.DTOs.Auth;
using EyeCare.Api.Models;
using EyeCare.Api.Options;
using EyeCare.Api.Repositories.Interfaces;
using EyeCare.Api.Services.Activity;
using EyeCare.Api.Services.Email;
using EyeCare.Api.Services.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EyeCare.Api.Services.Auth;

public sealed class PasswordService(
    IUnitOfWork uow,
    IPasswordHasher passwordHasher,
    IJwtTokenService tokens,
    IEmailSender emailSender,
    IActivityLogService activityLog,
    IOptions<AppSettings> appSettings,
    ILogger<PasswordService> logger) : IPasswordService
{
    private const int TokenMinutes = 30;

    public async Task ForgotAsync(ForgotPasswordRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await uow.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null)
        {
            return;
        }

        try
        {
            await SendLinkAsync(user, ct);
        }
        catch (Exception ex)
        {
            // The response must look the same whatever happens, so we only log.
            logger.LogError(ex, "Failed to send the password reset email to user {UserId}", user.UserId);
        }
    }

    public async Task ResetAsync(ResetPasswordRequest request, CancellationToken ct = default)
    {
        // Token format: {tokenId}.{randomPart}
        var parts = request.Token.Trim().Split('.', 2);
        if (parts.Length != 2 || !int.TryParse(parts[0], out var tokenId))
        {
            throw InvalidToken();
        }

        var stored = await uow.PasswordResetTokens.FirstOrDefaultAsync(t => t.TokenId == tokenId, ct);
        if (stored is null || !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(stored.TokenHash),
                Encoding.UTF8.GetBytes(tokens.HashToken(parts[1]))))
        {
            throw InvalidToken();
        }

        var newHash = passwordHasher.Hash(request.NewPassword);

        await uow.ExecuteInTransactionAsync(async () =>
        {
            // One statement checks and uses the token, so two requests cannot both use it.
            var now = DateTime.UtcNow;
            var used = await uow.PasswordResetTokens.Query()
                .Where(t => t.TokenId == tokenId && t.UsedAt == null && t.ExpiresAt > now)
                .ExecuteUpdateAsync(set => set.SetProperty(t => t.UsedAt, now), ct);

            if (used == 0)
            {
                throw InvalidToken();
            }

            await SetPasswordAsync(stored.UserId, newHash, ct);
        });

        await activityLog.LogAsync(stored.UserId, ActivityActions.PasswordReset);
    }

    public async Task ChangeAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default)
    {
        var user = await uow.Users.FirstOrDefaultAsync(u => u.UserId == userId, ct)
            ?? throw new UnauthorizedException("The account no longer exists.");

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new BadRequestException("The current password is wrong.");
        }

        if (request.NewPassword == request.CurrentPassword)
        {
            throw new BadRequestException("The new password must be different from the current one.");
        }

        var newHash = passwordHasher.Hash(request.NewPassword);
        await uow.ExecuteInTransactionAsync(() => SetPasswordAsync(userId, newHash, ct));

        await activityLog.LogAsync(userId, ActivityActions.PasswordChanged);
    }

    private async Task SendLinkAsync(User user, CancellationToken ct)
    {
        await ExpireUnusedTokensAsync(user.UserId, ct);

        // Only the SHA-256 hash of the random part is stored.
        var randomPart = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
        var entity = new PasswordResetToken
        {
            UserId = user.UserId,
            TokenHash = tokens.HashToken(randomPart),
            ExpiresAt = DateTime.UtcNow.AddMinutes(TokenMinutes)
        };

        await uow.PasswordResetTokens.AddAsync(entity, ct);

        // Saving gives us the TokenId, which is part of the token we send.
        await uow.SaveChangesAsync(ct);

        var token = Uri.EscapeDataString($"{entity.TokenId}.{randomPart}");
        var link = $"{appSettings.Value.FrontendUrl.TrimEnd('/')}/reset-password?token={token}";

        var body =
            $"To choose a new EyeCare password, open this link (valid for {TokenMinutes} minutes):\n" +
            $"{link}\n\n" +
            "If you did not ask for this, you can ignore this email. Your password has not changed.";

        await emailSender.SendAsync(user.Email, "Reset your EyeCare password", body, ct);
    }

    private async Task SetPasswordAsync(int userId, string passwordHash, CancellationToken ct)
    {
        await uow.Users.Query()
            .Where(u => u.UserId == userId)
            .ExecuteUpdateAsync(set => set.SetProperty(u => u.PasswordHash, passwordHash), ct);

        // An older reset link must not be able to replace the new password.
        await ExpireUnusedTokensAsync(userId, ct);
        await uow.RefreshTokens.RevokeAllAsync(userId, ct);
    }

    private Task ExpireUnusedTokensAsync(int userId, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        return uow.PasswordResetTokens.Query()
            .Where(t => t.UserId == userId && t.UsedAt == null && t.ExpiresAt > now)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.ExpiresAt, now), ct);
    }

    private static BadRequestException InvalidToken() =>
        new("Invalid, expired or already used reset token.");
}
