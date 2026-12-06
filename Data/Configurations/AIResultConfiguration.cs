using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class AIResultConfiguration : IEntityTypeConfiguration<AIResult>
{
    public void Configure(EntityTypeBuilder<AIResult> builder)
    {
        builder.ToTable("AIResults", table =>
            table.HasCheckConstraint(
                "CK_AIResults_ConfidenceScore",
                "[ConfidenceScore] >= 0 AND [ConfidenceScore] <= 1"));

        // The ERD uses a composite primary key so re-analysis can keep history.
        builder.HasKey(r => new { r.ImageId, r.ResultNo });

        builder.Property(r => r.ImageId).ValueGeneratedNever();

        builder.Property(r => r.ResultNo).ValueGeneratedNever();

        builder.Property(r => r.PredictedDisease)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(r => r.ConfidenceScore)
            .HasColumnType("decimal(5,4)");

        builder.Property(r => r.ModelVersion)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.AnalyzedAt)
            .HasColumnType("datetime2");

        builder.HasOne(r => r.EyeImage)
            .WithMany(i => i.AIResults)
            .HasForeignKey(r => r.ImageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new AIResult
            {
                ImageId = 1,
                ResultNo = 1,
                PredictedDisease = "Diabetic Retinopathy",
                ConfidenceScore = 0.93m,
                IsUncertain = false,
                ModelVersion = "v1.2.0",
                AnalyzedAt = new DateTime(2026, 11, 20, 9, 20, 0, DateTimeKind.Utc)
            },
            new AIResult
            {
                ImageId = 2,
                ResultNo = 1,
                PredictedDisease = "Glaucoma Suspect",
                ConfidenceScore = 0.81m,
                IsUncertain = false,
                ModelVersion = "v1.2.0",
                AnalyzedAt = new DateTime(2026, 11, 21, 10, 25, 0, DateTimeKind.Utc)
            },
            new AIResult
            {
                ImageId = 3,
                ResultNo = 1,
                PredictedDisease = "Macular Edema",
                ConfidenceScore = 0.67m,
                IsUncertain = true,
                ModelVersion = "v1.1.0",
                AnalyzedAt = new DateTime(2026, 11, 22, 11, 35, 0, DateTimeKind.Utc)
            },
            new AIResult
            {
                ImageId = 4,
                ResultNo = 1,
                PredictedDisease = "Cataract",
                ConfidenceScore = 0.88m,
                IsUncertain = false,
                ModelVersion = "v1.2.0",
                AnalyzedAt = new DateTime(2026, 11, 23, 8, 50, 0, DateTimeKind.Utc)
            },
            new AIResult
            {
                ImageId = 5,
                ResultNo = 1,
                PredictedDisease = "Normal",
                ConfidenceScore = 0.72m,
                IsUncertain = true,
                ModelVersion = "v1.2.0",
                AnalyzedAt = new DateTime(2026, 11, 24, 14, 10, 0, DateTimeKind.Utc)
            },
            new AIResult
            {
                ImageId = 1,
                ResultNo = 2,
                PredictedDisease = "Diabetic Retinopathy",
                ConfidenceScore = 0.95m,
                IsUncertain = false,
                ModelVersion = "v2.0.0",
                AnalyzedAt = new DateTime(2026, 11, 25, 9, 55, 0, DateTimeKind.Utc)
            },
            new AIResult
            {
                ImageId = 6,
                ResultNo = 1,
                PredictedDisease = "Corneal Abrasion",
                ConfidenceScore = 0.78m,
                IsUncertain = false,
                ModelVersion = "v2.0.0",
                AnalyzedAt = new DateTime(2026, 11, 25, 10, 0, 0, DateTimeKind.Utc)
            },
            new AIResult
            {
                ImageId = 7,
                ResultNo = 1,
                PredictedDisease = "Dry Eye Syndrome",
                ConfidenceScore = 0.84m,
                IsUncertain = false,
                ModelVersion = "v2.0.0",
                AnalyzedAt = new DateTime(2026, 11, 26, 16, 15, 0, DateTimeKind.Utc)
            },
            new AIResult
            {
                ImageId = 8,
                ResultNo = 1,
                PredictedDisease = "Normal",
                ConfidenceScore = 0.69m,
                IsUncertain = true,
                ModelVersion = "v2.0.0",
                AnalyzedAt = new DateTime(2026, 11, 27, 12, 5, 0, DateTimeKind.Utc)
            });
    }
}
