using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.ToTable("Prescriptions");

        builder.HasKey(p => p.PrescriptionId);

        builder.Property(p => p.PrescriptionId).ValueGeneratedOnAdd();

        builder.Property(p => p.IssueDate)
            .HasColumnType("date");

        builder.Property(p => p.Instructions)
            .HasMaxLength(1000);

        builder.HasOne(p => p.Patient)
            .WithMany(p => p.Prescriptions)
            .HasForeignKey(p => p.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Doctor)
            .WithMany(d => d.Prescriptions)
            .HasForeignKey(p => p.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Appointment)
            .WithMany(a => a.Prescriptions)
            .HasForeignKey(p => p.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Prescription
            {
                PrescriptionId = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentId = null,
                IssueDate = new DateOnly(2026, 11, 22),
                Instructions = "Instill one drop of lubricating eye drops in both eyes three times daily for 30 days."
            },
            new Prescription
            {
                PrescriptionId = 2,
                PatientId = 2,
                DoctorId = 2,
                AppointmentId = null,
                IssueDate = new DateOnly(2026, 11, 23),
                Instructions = "Use prescribed glaucoma drops twice daily and return for a pressure check in two weeks."
            },
            new Prescription
            {
                PrescriptionId = 3,
                PatientId = 3,
                DoctorId = 3,
                AppointmentId = 3,
                IssueDate = new DateOnly(2026, 11, 30),
                Instructions = "Apply anti-inflammatory eye drops twice daily for seven days."
            },
            new Prescription
            {
                PrescriptionId = 4,
                PatientId = 4,
                DoctorId = 9,
                AppointmentId = 9,
                IssueDate = new DateOnly(2026, 12, 2),
                Instructions = "Use lubricating drops as needed before cataract surgery."
            });
    }
}
