using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(i => new { i.OrderId, i.MedicineId });
        builder.Property(i => i.UnitPrice).HasPrecision(10, 2);
        builder.HasOne(i => i.Order).WithMany().HasForeignKey(i => i.OrderId);
        builder.HasOne(i => i.Medicine).WithMany().HasForeignKey(i => i.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new OrderItem { OrderId = 1, MedicineId = 1, Quantity = 2, UnitPrice = 45m },
            new OrderItem { OrderId = 2, MedicineId = 1, Quantity = 1, UnitPrice = 45m },
            new OrderItem { OrderId = 3, MedicineId = 1, Quantity = 1, UnitPrice = 45m }
        );
    }
}