using EyeCare.Api.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace EyeCare.Api.Services.Implementations;

/// <summary>
/// Development implementation that writes the email to the application log.
/// A real SMTP implementation can replace it without changing callers.
/// </summary>
public sealed class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;

    public LoggingEmailSender(ILogger<LoggingEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(
        string to,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Email sent (logging sender). To: {To}, Subject: {Subject}, Body: {Body}",
            to,
            subject,
            body);

        return Task.CompletedTask;
    }
}
