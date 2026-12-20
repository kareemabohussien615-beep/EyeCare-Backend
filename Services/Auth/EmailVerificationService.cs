using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using EyeCare.Api.Common.Constants;
using EyeCare.Api.Common.Exceptions;
using EyeCare.Api.Models;
using EyeCare.Api.Options;
using EyeCare.Api.Repositories.Interfaces;
using EyeCare.Api.Services.Activity;
using EyeCare.Api.Services.Email;
using EyeCare.Api.Services.Security;
using Microsoft.Extensions.Options;

namespace EyeCare.Api.Services.Auth;

public sealed class EmailVerificationService : IEmailVerificationService
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(24);

    private readonly IUnitOfWork _uow;
    private readonly IJwtTokenService _tokens;
    private readonly IEmailSender _emailSender;
    private readonly IActivityLogService _activityLog;
    private readonly AppSettings _appSettings;
    private readonly ILogger<EmailVerificationService> _logger;

    public EmailVerificationService(
        IUnitOfWork uow,
        IJwtTokenService tokens,
        IEmailSender emailSender,
        IActivityLogService activityLog,
        IOptions<AppSettings> appSettings,
        ILogger<EmailVerificationService> logger)
    {
        _uow = uow;
        _tokens = tokens;
        _emailSender = emailSender;
        _activityLog = activityLog;
        _appSettings = appSettings.Value;
        _logger = logger;
    }

    public async Task SendAsync(int userId, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new InvalidOperationException($"User {userId} was not found.");

        var now = DateTime.UtcNow;

        // Invalidate older unused tokens.
        var oldTokens = await _uow.EmailVerificationTokens.FindAsync(
            t => t.UserId == userId && t.UsedAt == null && t.ExpiresAt > now, ct);

        foreach (var old in oldTokens)
        {
            old.ExpiresAt = now;
            _uow.EmailVerificationTokens.Update(old);
        }

        // Only the SHA-256 hash of the random part is stored.
        var randomPart = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

        var entity = new EmailVerificationToken
        {
            UserId = userId,
            TokenHash = _tokens.HashToken(randomPart),
            CreatedAt = now,
            ExpiresAt = now.Add(TokenLifetime)
        };

        await _uow.EmailVerificationTokens.AddAsync(entity, ct);

        // Saving gives us the TokenId, which is part of the token we send.
        await _uow.SaveChangesAsync(ct);

        var token = $"{entity.TokenId}.{randomPart}";
        var link = $"{_appSettings.FrontendUrl.TrimEnd('/')}/verify-email?token={Uri.EscapeDataString(token)}";

        var body =
            "Welcome to EyeCare!\n\n" +
            "Please verify your email by opening this link (valid for 24 hours):\n" +
            $"{link}\n\n" +
            "If you did not create this account, you can ignore this email.";

        await _emailSender.SendAsync(user.Email, "Verify your EyeCare email", body, ct);
    }

    public async Task VerifyAsync(string token, CancellationToken ct = default)
    {
        token = token.Trim();

        var separator = token.IndexOf('.');
        if (separator <= 0
            || separator == token.Length - 1
            || !int.TryParse(token.AsSpan(0, separator), out var tokenId))
        {
            throw InvalidToken();
        }

        var randomPart = token[(separator + 1)..];

        var stored = await _uow.EmailVerificationTokens.GetByIdAsync(tokenId);
        if (stored is null)
        {
            throw InvalidToken();
        }

        var expectedHash = Encoding.UTF8.GetBytes(stored.TokenHash);
        var actualHash = Encoding.UTF8.GetBytes(_tokens.HashToken(randomPart));

        if (!CryptographicOperations.FixedTimeEquals(expectedHash, actualHash))
        {
            throw InvalidToken();
        }

        var user = await _uow.Users.GetByIdAsync(stored.UserId);
        if (user is null)
        {
            throw InvalidToken();
        }

        // Idempotent: an already verified user gets a success response.
        if (user.IsEmailVerified)
        {
            return;
        }

        var now = DateTime.UtcNow;
        if (stored.UsedAt is not null || stored.ExpiresAt <= now)
        {
            throw InvalidToken();
        }

        user.IsEmailVerified = true;
        stored.UsedAt = now;

        _uow.Users.Update(user);
        _uow.EmailVerificationTokens.Update(stored);
        await _uow.SaveChangesAsync(ct);

        await _activityLog.LogAsync(user.UserId, ActivityActions.EmailVerified);
    }

    public async Task ResendAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var user = await _uow.Users.FirstOrDefaultAsync(u => u.Email == normalized, ct);

        if (user is null || user.IsEmailVerified)
        {
            return;
        }

        try
        {
            await SendAsync(user.UserId, ct);
        }
        catch (Exception ex)
        {
            // The response must look the same whatever happens, so we only log.
            _logger.LogError(ex, "Failed to resend the verification email to user {UserId}", user.UserId);
        }
    }

    private static BadRequestException InvalidToken()
        => new("Invalid, expired or already used verification token.");
}