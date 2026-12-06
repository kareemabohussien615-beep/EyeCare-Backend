using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class DoctorReviewConfiguration : IEntityTypeConfiguration<DoctorReview>
{
    public void Configure(EntityTypeBuilder<DoctorReview> builder)
    {
        builder.ToTable("DoctorReviews", table =>
            table.HasCheckConstraint(
                "CK_DoctorReviews_ReviewStatus",
                "[ReviewStatus] IN ('Pending', 'Confirmed', 'NeedsFollowUp', 'Rejected')"));

        builder.HasKey(r => r.ReviewId);

        builder.Property(r => r.ReviewId).ValueGeneratedOnAdd();

        builder.Property(r => r.ReviewStatus)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(r => r.Notes)
            .HasMaxLength(1000);

        builder.Property(r => r.Recommendations)
            .HasMaxLength(1000);

        builder.Property(r => r.AssignedAt)
            .HasColumnType("datetime2");

        builder.Property(r => r.ReviewDate)
            .HasColumnType("datetime2");

        // A review targets exactly one AI result: (ImageId, ResultNo) is unique.
        builder.HasIndex(r => new { r.ImageId, r.ResultNo })
            .IsUnique();

        builder.HasOne(r => r.AIResult)
            .WithOne(a => a.DoctorReview)
            .HasForeignKey<DoctorReview>(r => new { r.ImageId, r.ResultNo })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Doctor)
            .WithMany(d => d.Reviews)
            .HasForeignKey(r => r.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Optional 1:1 follow-up appointment created from a review.
        builder.HasIndex(r => r.FollowUpAppointmentId)
            .IsUnique()
            .HasFilter("[FollowUpAppointmentId] IS NOT NULL");

        builder.HasOne(r => r.FollowUpAppointment)
            .WithOne(a => a.FollowUpReview)
            .HasForeignKey<DoctorReview>(r => r.FollowUpAppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new DoctorReview
            {
                ReviewId = 1,
                ImageId = 1,
                ResultNo = 1,
                DoctorId = 1,
                AssignedAt = new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc),
                ReviewStatus = "Confirmed",
                Notes = "Mild non-proliferative diabetic retinopathy.",
                Recommendations = "Schedule follow-up in 8 weeks and optimise glycaemic control.",
                ReviewDate = new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc),
                FollowUpAppointmentId = 1
            },
            new DoctorReview
            {
                ReviewId = 2,
                ImageId = 2,
                ResultNo = 1,
                DoctorId = 2,
                AssignedAt = new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc),
                ReviewStatus = "Confirmed",
                Notes = "Optic disc cupping suspicious for glaucoma.",
                Recommendations = "Perform visual field test and repeat pressure check.",
                ReviewDate = new DateTime(2026, 11, 23, 10, 0, 0, DateTimeKind.Utc),
                FollowUpAppointmentId = 2
            },
            new DoctorReview
            {
                ReviewId = 3,
                ImageId = 3,
                ResultNo = 1,
                DoctorId = 3,
                AssignedAt = new DateTime(2026, 11, 23, 12, 0, 0, DateTimeKind.Utc),
                ReviewStatus = "NeedsFollowUp",
                Notes = "Possible macular edema; image quality limited.",
                Recommendations = "Repeat OCT and review in person.",
                ReviewDate = new DateTime(2026, 11, 24, 11, 0, 0, DateTimeKind.Utc),
                FollowUpAppointmentId = null
            },
            new DoctorReview
            {
                ReviewId = 4,
                ImageId = 4,
                ResultNo = 1,
                DoctorId = 4,
                AssignedAt = new DateTime(2026, 11, 24, 9, 0, 0, DateTimeKind.Utc),
                ReviewStatus = "Confirmed",
                Notes = "Age-related cataract changes.",
                Recommendations = "Discuss cataract surgery options.",
                ReviewDate = new DateTime(2026, 11, 25, 10, 0, 0, DateTimeKind.Utc),
                FollowUpAppointmentId = null
            },
            new DoctorReview
            {
                ReviewId = 5,
                ImageId = 1,
                ResultNo = 2,
                DoctorId = 1,
                AssignedAt = new DateTime(2026, 11, 26, 9, 0, 0, DateTimeKind.Utc),
                ReviewStatus = "Pending",
                Notes = "Re-analysis result awaiting final review.",
                Recommendations = null,
                ReviewDate = null,
                FollowUpAppointmentId = null
            });
    }
}
