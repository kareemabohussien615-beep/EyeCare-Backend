namespace EyeCare.Api.Services.Email;

/// <summary>
/// Abstraction over email delivery so callers do not depend on SMTP.
/// </summary>
public interface IEmailSender
{
    Task SendAsync(
        string to,
        string subject,
        string body,
        CancellationToken cancellationToken = default);
}
