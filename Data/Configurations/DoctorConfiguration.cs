using EyeCare.Api.Common.Constants;
using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors", table =>
        {
            table.HasCheckConstraint(
                "CK_Doctors_ConsultationFee",
                "[ConsultationFee] >= 0");
            table.HasCheckConstraint(
                "CK_Doctors_VerificationStatus",
                $"[VerificationStatus] IN ('{VerificationStatuses.Pending}', '{VerificationStatuses.Verified}', '{VerificationStatuses.Rejected}')");
        });

        builder.HasKey(d => d.DoctorId);

        builder.Property(d => d.DoctorId).ValueGeneratedOnAdd();

        builder.Property(d => d.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(d => d.LicenseNo)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(d => d.LicenseNo)
            .IsUnique();

        builder.Property(d => d.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.ConsultationFee)
            .HasColumnType("decimal(18,2)");

        builder.Property(d => d.Bio)
            .HasMaxLength(1000);

        builder.Property(d => d.VerificationStatus)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue(VerificationStatuses.Pending);

        builder.HasIndex(d => d.UserId)
            .IsUnique();

        builder.HasOne(d => d.User)
            .WithOne(u => u.Doctor)
            .HasForeignKey<Doctor>(d => d.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Specialization)
            .WithMany(s => s.Doctors)
            .HasForeignKey(d => d.SpecializationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Reuses the ten doctors already seeded by InitialCreate. Their names are
        // preserved here, and their old Specialty values are normalised into the
        // Specializations table.
        builder.HasData(
            new Doctor
            {
                DoctorId = 1,
                UserId = 1,
                FullName = "Dr. Ahmed Ali",
                LicenseNo = "EG-OPH-1001",
                City = "Cairo",
                ConsultationFee = 350m,
                Bio = "Retina specialist with 12 years of experience.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 1
            },
            new Doctor
            {
                DoctorId = 2,
                UserId = 2,
                FullName = "Dr. Mona Hassan",
                LicenseNo = "EG-OPH-1002",
                City = "Giza",
                ConsultationFee = 300m,
                Bio = "Cornea and refractive surgery specialist.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 2
            },
            new Doctor
            {
                DoctorId = 3,
                UserId = 3,
                FullName = "Dr. Omar Samir",
                LicenseNo = "EG-OPH-1003",
                City = "Alexandria",
                ConsultationFee = 400m,
                Bio = "Glaucoma consultant focused on early detection.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 3
            },
            new Doctor
            {
                DoctorId = 4,
                UserId = 4,
                FullName = "Dr. Sara Adel",
                LicenseNo = "EG-OPH-1004",
                City = "Cairo",
                ConsultationFee = 450m,
                Bio = "Cataract surgeon.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 4
            },
            new Doctor
            {
                DoctorId = 5,
                UserId = 5,
                FullName = "Dr. Khaled Nabil",
                LicenseNo = "EG-OPH-1005",
                City = "Cairo",
                ConsultationFee = 500m,
                Bio = "Pediatric ophthalmology consultant.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 5
            },
            new Doctor
            {
                DoctorId = 6,
                UserId = 6,
                FullName = "Dr. Heba Mostafa",
                LicenseNo = "EG-OPH-1006",
                City = "Giza",
                ConsultationFee = 380m,
                Bio = "Retina and vitreous specialist.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 1
            },
            new Doctor
            {
                DoctorId = 7,
                UserId = 7,
                FullName = "Dr. Youssef Tarek",
                LicenseNo = "EG-OPH-1007",
                City = "Alexandria",
                ConsultationFee = 320m,
                Bio = "Cornea specialist.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 2
            },
            new Doctor
            {
                DoctorId = 8,
                UserId = 8,
                FullName = "Dr. Nada Ibrahim",
                LicenseNo = "EG-OPH-1008",
                City = "Cairo",
                ConsultationFee = 420m,
                Bio = "Glaucoma specialist.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 3
            },
            new Doctor
            {
                DoctorId = 9,
                UserId = 9,
                FullName = "Dr. Mahmoud Fathy",
                LicenseNo = "EG-OPH-1009",
                City = "Giza",
                ConsultationFee = 360m,
                Bio = "Cataract and lens specialist.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 4
            },
            new Doctor
            {
                DoctorId = 10,
                UserId = 10,
                FullName = "Dr. Rania Said",
                LicenseNo = "EG-OPH-1010",
                City = "Cairo",
                ConsultationFee = 250m,
                Bio = "General ophthalmology.",
                VerificationStatus = VerificationStatuses.Verified,
                SpecializationId = 6
            });
    }
}
