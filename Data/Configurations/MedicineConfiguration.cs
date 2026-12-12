using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
{
    public void Configure(EntityTypeBuilder<Medicine> builder)
    {
        builder.HasKey(m => m.MedicineId);

        builder.HasData(
            new Medicine { MedicineId = 1, Name = "Artificial Tears", Description = "Lubricant for dry eyes", DosageForm = "Eye Drops", RequiresPrescription = false },
            new Medicine { MedicineId = 2, Name = "Tobramycin", Description = "Antibiotic for eye infections", DosageForm = "Eye Drops", RequiresPrescription = true },
            new Medicine { MedicineId = 3, Name = "Olopatadine", Description = "Relief for eye allergy", DosageForm = "Eye Drops", RequiresPrescription = true }
        );
    }
}