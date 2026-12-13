namespace EyeCare.Api.Services.Email;

/// <summary>
/// Development implementation that logs the message instead of sending it.
/// It never logs credentials, and the log contains only the recipient, subject
/// and body that were passed by the caller.
/// </summary>
public sealed class LoggingEmailSender(ILogger<LoggingEmailSender> logger) : IEmailSender
{
    public Task SendAsync(
        string to,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Email (logging sender) to {Recipient} with subject {Subject}. Body: {Body}",
            to,
            subject,
            body);

        return Task.CompletedTask;
    }
}
