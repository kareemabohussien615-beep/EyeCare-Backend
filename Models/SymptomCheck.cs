namespace EyeCare.Api.Models;

public class SymptomCheck : BaseEntity
{
    public int CheckId { get; set; }
    public int PatientId { get; set; }
    public DateTime CheckDate { get; set; } = DateTime.UtcNow;
    public string AffectedEye { get; set; } = string.Empty;
    public bool Redness { get; set; }
    public bool Itching { get; set; }
    public bool Discharge { get; set; }
    public bool Pain { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string Advice { get; set; } = string.Empty;
    public bool RecommendDoctor { get; set; }

    public Patient Patient { get; set; } = null!;
}