using EyeCare.Api.DTOs.Auth;

namespace EyeCare.Api.Services.Auth;

public interface IPasswordService
{
    /// <summary>
    /// Emails a reset link if the account exists. Never reveals whether it does.
    /// </summary>
    Task ForgotAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Sets a new password with a token from the email, and signs the user out everywhere.</summary>
    Task ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Changes the password of a signed-in user, and signs the user out everywhere.</summary>
    Task ChangeAsync(int userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
}
