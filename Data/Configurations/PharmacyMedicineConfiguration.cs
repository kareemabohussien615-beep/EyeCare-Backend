using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class PharmacyMedicineConfiguration : IEntityTypeConfiguration<PharmacyMedicine>
{
    public void Configure(EntityTypeBuilder<PharmacyMedicine> builder)
    {
        builder.HasKey(x => new { x.PharmacyId, x.MedicineId });
        builder.Property(x => x.Price).HasPrecision(10, 2);
        builder.HasOne(x => x.Pharmacy).WithMany().HasForeignKey(x => x.PharmacyId);
        builder.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId);

        builder.HasData(
            new PharmacyMedicine { PharmacyId = 1, MedicineId = 1, Price = 45m, StockQuantity = 50, Availability = true },
            new PharmacyMedicine { PharmacyId = 1, MedicineId = 2, Price = 30m, StockQuantity = 20, Availability = true },
            new PharmacyMedicine { PharmacyId = 2, MedicineId = 3, Price = 75m, StockQuantity = 15, Availability = true },
            new PharmacyMedicine { PharmacyId = 3, MedicineId = 1, Price = 40m, StockQuantity = 0, Availability = false }
        );
    }
}