using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class EyeImageConfiguration : IEntityTypeConfiguration<EyeImage>
{
    public void Configure(EntityTypeBuilder<EyeImage> builder)
    {
        builder.ToTable("EyeImages", table =>
        {
            table.HasCheckConstraint(
                "CK_EyeImages_ImageType",
                "[ImageType] IN ('Fundus', 'OCT', 'CT', 'XRay')");

            table.HasCheckConstraint(
                "CK_EyeImages_EyeSide",
                "[EyeSide] IN ('Left', 'Right', 'Both')");

            table.HasCheckConstraint(
                "CK_EyeImages_QualityStatus",
                "[QualityStatus] IN ('Good', 'Acceptable', 'Poor')");
        });

        builder.HasKey(i => i.ImageId);

        builder.Property(i => i.ImageId).ValueGeneratedOnAdd();

        builder.Property(i => i.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(i => i.MimeType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.ImageType)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(i => i.EyeSide)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(i => i.QualityStatus)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(i => i.UploadDate)
            .HasColumnType("datetime2");

        builder.HasOne(i => i.Patient)
            .WithMany(p => p.EyeImages)
            .HasForeignKey(i => i.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new EyeImage
            {
                ImageId = 1,
                PatientId = 1,
                FilePath = "/uploads/eye-images/sample-001.jpg",
                MimeType = "image/jpeg",
                FileSize = 245760,
                ImageType = "Fundus",
                EyeSide = "Right",
                QualityStatus = "Good",
                UploadDate = new DateTime(2026, 11, 20, 9, 15, 0, DateTimeKind.Utc)
            },
            new EyeImage
            {
                ImageId = 2,
                PatientId = 2,
                FilePath = "/uploads/eye-images/sample-002.jpg",
                MimeType = "image/jpeg",
                FileSize = 231424,
                ImageType = "Fundus",
                EyeSide = "Left",
                QualityStatus = "Good",
                UploadDate = new DateTime(2026, 11, 21, 10, 20, 0, DateTimeKind.Utc)
            },
            new EyeImage
            {
                ImageId = 3,
                PatientId = 3,
                FilePath = "/uploads/eye-images/sample-003.jpg",
                MimeType = "image/jpeg",
                FileSize = 512000,
                ImageType = "OCT",
                EyeSide = "Right",
                QualityStatus = "Acceptable",
                UploadDate = new DateTime(2026, 11, 22, 11, 30, 0, DateTimeKind.Utc)
            },
            new EyeImage
            {
                ImageId = 4,
                PatientId = 4,
                FilePath = "/uploads/eye-images/sample-004.jpg",
                MimeType = "image/jpeg",
                FileSize = 198656,
                ImageType = "Fundus",
                EyeSide = "Left",
                QualityStatus = "Good",
                UploadDate = new DateTime(2026, 11, 23, 8, 45, 0, DateTimeKind.Utc)
            },
            new EyeImage
            {
                ImageId = 5,
                PatientId = 5,
                FilePath = "/uploads/eye-images/sample-005.jpg",
                MimeType = "image/jpeg",
                FileSize = 302080,
                ImageType = "Fundus",
                EyeSide = "Right",
                QualityStatus = "Poor",
                UploadDate = new DateTime(2026, 11, 24, 14, 5, 0, DateTimeKind.Utc)
            },
            new EyeImage
            {
                ImageId = 6,
                PatientId = 1,
                FilePath = "/uploads/eye-images/sample-006.jpg",
                MimeType = "image/jpeg",
                FileSize = 450560,
                ImageType = "OCT",
                EyeSide = "Left",
                QualityStatus = "Good",
                UploadDate = new DateTime(2026, 11, 25, 9, 50, 0, DateTimeKind.Utc)
            },
            new EyeImage
            {
                ImageId = 7,
                PatientId = 2,
                FilePath = "/uploads/eye-images/sample-007.jpg",
                MimeType = "image/jpeg",
                FileSize = 276480,
                ImageType = "Fundus",
                EyeSide = "Right",
                QualityStatus = "Acceptable",
                UploadDate = new DateTime(2026, 11, 26, 16, 10, 0, DateTimeKind.Utc)
            },
            new EyeImage
            {
                ImageId = 8,
                PatientId = 4,
                FilePath = "/uploads/eye-images/sample-008.jpg",
                MimeType = "image/jpeg",
                FileSize = 264192,
                ImageType = "Fundus",
                EyeSide = "Left",
                QualityStatus = "Good",
                UploadDate = new DateTime(2026, 11, 27, 12, 0, 0, DateTimeKind.Utc)
            });
    }
}
