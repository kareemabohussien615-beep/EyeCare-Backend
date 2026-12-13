using System.ComponentModel.DataAnnotations;

namespace EyeCare.Api.Options;

/// <summary>
/// General application settings shared across features.
/// </summary>
public sealed class AppSettings
{
    public const string SectionName = "AppSettings";

    /// <summary>
    /// Base URL of the frontend application (used later for links in emails, redirects, ...).
    /// </summary>
    [Required]
    public string FrontendUrl { get; init; } = string.Empty;
}
