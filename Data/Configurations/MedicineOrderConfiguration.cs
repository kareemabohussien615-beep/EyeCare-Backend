using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class MedicineOrderConfiguration : IEntityTypeConfiguration<MedicineOrder>
{
    public void Configure(EntityTypeBuilder<MedicineOrder> builder)
    {
        builder.HasKey(o => o.OrderId);
        builder.Property(o => o.TotalPrice).HasPrecision(10, 2);
        builder.HasOne(o => o.Patient).WithMany().HasForeignKey(o => o.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(o => o.Pharmacy).WithMany().HasForeignKey(o => o.PharmacyId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(o => o.Prescription).WithMany().HasForeignKey(o => o.PrescriptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new MedicineOrder { OrderId = 1, PatientId = 1, PharmacyId = 1, PrescriptionId = 1, OrderDate = new DateTime(2026, 11, 23), Status = "Delivered", DeliveryOption = "Delivery", TotalPrice = 90m },
            new MedicineOrder { OrderId = 2, PatientId = 5, PharmacyId = 1, PrescriptionId = null, OrderDate = new DateTime(2026, 12, 1), Status = "Pending", DeliveryOption = "Pickup", TotalPrice = 45m },
            new MedicineOrder { OrderId = 3, PatientId = 4, PharmacyId = 1, PrescriptionId = 4, OrderDate = new DateTime(2026, 12, 3), Status = "Pending", DeliveryOption = "Delivery", TotalPrice = 45m }
        );
    }
}