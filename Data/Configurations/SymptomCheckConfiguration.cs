using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class SymptomCheckConfiguration : IEntityTypeConfiguration<SymptomCheck>
{
    public void Configure(EntityTypeBuilder<SymptomCheck> builder)
    {
        builder.HasKey(s => s.CheckId);
        builder.HasOne(s => s.Patient).WithMany().HasForeignKey(s => s.PatientId);

        builder.HasData(
            new SymptomCheck { CheckId = 1, PatientId = 1, CheckDate = new DateTime(2026, 11, 20), AffectedEye = "Both", Redness = true, Itching = true, Discharge = false, Pain = false, Summary = "Redness and itching", Advice = "Avoid rubbing your eyes", RecommendDoctor = false },
            new SymptomCheck { CheckId = 2, PatientId = 2, CheckDate = new DateTime(2026, 11, 22), AffectedEye = "Left", Redness = true, Itching = false, Discharge = false, Pain = true, Summary = "Painful red eye", Advice = "See an eye doctor soon", RecommendDoctor = true },
            new SymptomCheck { CheckId = 3, PatientId = 3, CheckDate = new DateTime(2026, 11, 28), AffectedEye = "Right", Redness = true, Itching = false, Discharge = true, Pain = false, Summary = "Redness with discharge", Advice = "Keep the eye clean and see a doctor", RecommendDoctor = true }
        );
    }
}