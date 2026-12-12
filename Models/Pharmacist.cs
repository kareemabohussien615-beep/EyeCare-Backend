namespace EyeCare.Api.Models;

public class Pharmacist : BaseEntity
{
    public int PharmacistId { get; set; }
    public int UserId { get; set; }
    public int PharmacyId { get; set; }
    public string LicenseNo { get; set; } = string.Empty;
    public DateOnly HireDate { get; set; }

    public User User { get; set; } = null!;
    public Pharmacy Pharmacy { get; set; } = null!;
}