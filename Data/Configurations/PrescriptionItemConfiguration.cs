using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class PrescriptionItemConfiguration : IEntityTypeConfiguration<PrescriptionItem>
{
    public void Configure(EntityTypeBuilder<PrescriptionItem> builder)
    {
        builder.HasKey(i => new { i.PrescriptionId, i.ItemNo });
        builder.HasOne(i => i.Prescription).WithMany().HasForeignKey(i => i.PrescriptionId);

        builder.HasData(
            new PrescriptionItem { PrescriptionId = 1, ItemNo = 1, MedicineName = "Artificial Tears", Dosage = "1 drop", Frequency = "4 times daily", Duration = "2 weeks" },
            new PrescriptionItem { PrescriptionId = 2, ItemNo = 1, MedicineName = "Timolol", Dosage = "1 drop", Frequency = "Twice daily", Duration = "1 month" },
            new PrescriptionItem { PrescriptionId = 3, ItemNo = 1, MedicineName = "Prednisolone", Dosage = "1 drop", Frequency = "Twice daily", Duration = "1 week" },
            new PrescriptionItem { PrescriptionId = 4, ItemNo = 1, MedicineName = "Artificial Tears", Dosage = "1 drop", Frequency = "As needed", Duration = "Until surgery" }
        );
    }
}