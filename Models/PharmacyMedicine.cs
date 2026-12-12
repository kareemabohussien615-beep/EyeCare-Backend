namespace EyeCare.Api.Models;

public class PharmacyMedicine : BaseEntity
{
    public int PharmacyId { get; set; }
    public int MedicineId { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool Availability { get; set; }

    public Pharmacy Pharmacy { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}