namespace EyeCare.Api.Models;

/// <summary>
/// One AI analysis run for an image.
/// The ERD keys this table by (ImageId, ResultNo) so an image can be re-analysed
/// with a newer model while previous results are retained.
/// </summary>
public class AIResult : BaseEntity
{
    public int ImageId { get; set; }

    public int ResultNo { get; set; }

    public string PredictedDisease { get; set; } = string.Empty;

    public decimal ConfidenceScore { get; set; }

    public bool IsUncertain { get; set; }

    public string ModelVersion { get; set; } = string.Empty;

    public DateTime AnalyzedAt { get; set; }

    public EyeImage EyeImage { get; set; } = null!;

    public DoctorReview? DoctorReview { get; set; }
}
