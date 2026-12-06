namespace EyeCare.Api.Models;

/// <summary>
/// Metadata for an uploaded eye image. The file itself is not stored in the database.
/// </summary>
public class EyeImage : BaseEntity
{
    public int ImageId { get; set; }

    public int PatientId { get; set; }

    public string FilePath { get; set; } = string.Empty;

    public string MimeType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public string ImageType { get; set; } = string.Empty;

    public string EyeSide { get; set; } = string.Empty;

    public string QualityStatus { get; set; } = string.Empty;

    public DateTime UploadDate { get; set; }

    public Patient Patient { get; set; } = null!;

    public ICollection<AIResult> AIResults { get; set; } = new List<AIResult>();
}
