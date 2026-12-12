namespace EyeCare.Api.Models;

public class Medicine : BaseEntity
{
    public int MedicineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DosageForm { get; set; } = string.Empty;
    public bool RequiresPrescription { get; set; }
}