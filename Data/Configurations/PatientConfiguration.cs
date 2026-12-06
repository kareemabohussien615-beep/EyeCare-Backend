using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients", table =>
            table.HasCheckConstraint(
                "CK_Patients_Gender",
                "[Gender] IN ('Male', 'Female', 'Other')"));

        builder.HasKey(p => p.PatientId);

        builder.Property(p => p.PatientId).ValueGeneratedOnAdd();

        builder.Property(p => p.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Gender)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(p => p.BirthDate)
            .HasColumnType("date");

        builder.Property(p => p.Address)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(p => p.MedicalNotes)
            .HasMaxLength(1000);

        builder.HasIndex(p => p.UserId)
            .IsUnique();

        builder.HasOne(p => p.User)
            .WithOne(u => u.Patient)
            .HasForeignKey<Patient>(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Patient
            {
                PatientId = 1,
                UserId = 11,
                FullName = "Omar Khaled",
                Gender = "Female",
                BirthDate = new DateOnly(1991, 4, 12),
                Address = "12 Nile View Street, Cairo",
                MedicalNotes = "Mild dry eye; uses lubricating drops."
            },
            new Patient
            {
                PatientId = 2,
                UserId = 12,
                FullName = "Salma Mostafa",
                Gender = "Male",
                BirthDate = new DateOnly(1985, 9, 3),
                Address = "48 Garden City, Giza",
                MedicalNotes = "Family history of glaucoma."
            },
            new Patient
            {
                PatientId = 3,
                UserId = 13,
                FullName = "Yousef Adel",
                Gender = "Female",
                BirthDate = new DateOnly(1998, 1, 27),
                Address = "7 Corniche Road, Alexandria",
                MedicalNotes = null
            },
            new Patient
            {
                PatientId = 4,
                UserId = 14,
                FullName = "Nour Hassan",
                Gender = "Male",
                BirthDate = new DateOnly(1979, 11, 15),
                Address = "22 El Nasr Street, Cairo",
                MedicalNotes = "Diabetic retinopathy screening."
            },
            new Patient
            {
                PatientId = 5,
                UserId = 15,
                FullName = "Karim Tarek",
                Gender = "Female",
                BirthDate = new DateOnly(2001, 6, 8),
                Address = "9 University Avenue, Giza",
                MedicalNotes = "Seasonal eye allergy."
            });
    }
}
