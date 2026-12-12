namespace EyeCare.Api.Models;

public class PrescriptionItem : BaseEntity
{
    public int PrescriptionId { get; set; }
    public int ItemNo { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;

    public Prescription Prescription { get; set; } = null!;
}