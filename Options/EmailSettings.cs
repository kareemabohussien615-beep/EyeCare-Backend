using System.ComponentModel.DataAnnotations;

namespace EyeCare.Api.Options;

/// <summary>
/// SMTP settings. No password/secret is stored in configuration; credentials
/// belong in User Secrets (or another secret store) when a real sender is added.
/// </summary>
public sealed class EmailSettings
{
    public const string SectionName = "EmailSettings";

    [Required]
    public string Host { get; init; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; init; } = 587;

    [Required]
    [EmailAddress]
    public string Sender { get; init; } = string.Empty;
}
