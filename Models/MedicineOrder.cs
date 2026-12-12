namespace EyeCare.Api.Models;

public class MedicineOrder : BaseEntity
{
    public int OrderId { get; set; }
    public int PatientId { get; set; }
    public int PharmacyId { get; set; }
    public int? PrescriptionId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Pending";
    public string DeliveryOption { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }

    public Patient Patient { get; set; } = null!;
    public Pharmacy Pharmacy { get; set; } = null!;
    public Prescription? Prescription { get; set; }
}