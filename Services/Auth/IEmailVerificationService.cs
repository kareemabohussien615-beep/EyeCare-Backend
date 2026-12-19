namespace EyeCare.Api.Services.Auth;

public interface IEmailVerificationService
{
    /// <summary>
    /// Invalidates older unused tokens, creates a new one and sends the verification link.
    /// </summary>
    Task SendAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifies the token ("{tokenId}.{randomPart}") and marks the email as verified.
    /// Already-verified users succeed silently.
    /// </summary>
    Task VerifyAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a new link if the account exists and is not verified.
    /// Never reveals whether the email is registered.
    /// </summary>
    Task ResendAsync(string email, CancellationToken cancellationToken = default);
}