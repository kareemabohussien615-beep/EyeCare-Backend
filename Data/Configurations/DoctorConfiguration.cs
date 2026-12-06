using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors", table =>
            table.HasCheckConstraint(
                "CK_Doctors_ConsultationFee",
                "[ConsultationFee] >= 0"));

        builder.HasKey(d => d.DoctorId);

        builder.Property(d => d.DoctorId).ValueGeneratedOnAdd();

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
        // preserved in Users (UserId 1-10) and their old Specialty values are
        // normalised into the Specializations table.
        builder.HasData(
            new Doctor
            {
                DoctorId = 1,
                UserId = 1,
                LicenseNo = "EG-OPH-1001",
                City = "Cairo",
                ConsultationFee = 350m,
                Bio = "Retina specialist with 12 years of experience.",
                IsVerified = true,
                SpecializationId = 1
            },
            new Doctor
            {
                DoctorId = 2,
                UserId = 2,
                LicenseNo = "EG-OPH-1002",
                City = "Giza",
                ConsultationFee = 300m,
                Bio = "Cornea and refractive surgery specialist.",
                IsVerified = true,
                SpecializationId = 2
            },
            new Doctor
            {
                DoctorId = 3,
                UserId = 3,
                LicenseNo = "EG-OPH-1003",
                City = "Alexandria",
                ConsultationFee = 400m,
                Bio = "Glaucoma consultant focused on early detection.",
                IsVerified = true,
                SpecializationId = 3
            },
            new Doctor
            {
                DoctorId = 4,
                UserId = 4,
                LicenseNo = "EG-OPH-1004",
                City = "Cairo",
                ConsultationFee = 450m,
                Bio = "Cataract surgeon.",
                IsVerified = true,
                SpecializationId = 4
            },
            new Doctor
            {
                DoctorId = 5,
                UserId = 5,
                LicenseNo = "EG-OPH-1005",
                City = "Cairo",
                ConsultationFee = 500m,
                Bio = "Pediatric ophthalmology consultant.",
                IsVerified = true,
                SpecializationId = 5
            },
            new Doctor
            {
                DoctorId = 6,
                UserId = 6,
                LicenseNo = "EG-OPH-1006",
                City = "Giza",
                ConsultationFee = 380m,
                Bio = "Retina and vitreous specialist.",
                IsVerified = true,
                SpecializationId = 1
            },
            new Doctor
            {
                DoctorId = 7,
                UserId = 7,
                LicenseNo = "EG-OPH-1007",
                City = "Alexandria",
                ConsultationFee = 320m,
                Bio = "Cornea specialist.",
                IsVerified = true,
                SpecializationId = 2
            },
            new Doctor
            {
                DoctorId = 8,
                UserId = 8,
                LicenseNo = "EG-OPH-1008",
                City = "Cairo",
                ConsultationFee = 420m,
                Bio = "Glaucoma specialist.",
                IsVerified = true,
                SpecializationId = 3
            },
            new Doctor
            {
                DoctorId = 9,
                UserId = 9,
                LicenseNo = "EG-OPH-1009",
                City = "Giza",
                ConsultationFee = 360m,
                Bio = "Cataract and lens specialist.",
                IsVerified = true,
                SpecializationId = 4
            },
            new Doctor
            {
                DoctorId = 10,
                UserId = 10,
                LicenseNo = "EG-OPH-1010",
                City = "Cairo",
                ConsultationFee = 250m,
                Bio = "General ophthalmology.",
                IsVerified = true,
                SpecializationId = 6
            });
    }
}
