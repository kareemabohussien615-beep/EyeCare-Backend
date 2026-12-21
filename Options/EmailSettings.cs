using System.ComponentModel.DataAnnotations;

namespace EyeCare.Api.Options;

public sealed class EmailSettings
{
    public const string SectionName = "EmailSettings";

    [Required]
    public string Host { get; set; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; set; } = 25;

    [Required]
    [EmailAddress]
    public string Sender { get; set; } = string.Empty;
}
