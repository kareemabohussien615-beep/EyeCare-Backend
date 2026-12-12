namespace EyeCare.Api.Models;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public int MedicineId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public MedicineOrder Order { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}