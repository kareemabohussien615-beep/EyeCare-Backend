using System.ComponentModel.DataAnnotations;

namespace EyeCare.Api.Options;

public sealed class AppSettings
{
    public const string SectionName = "AppSettings";

    [Required]
    [Url]
    public string FrontendUrl { get; set; } = string.Empty;
}
