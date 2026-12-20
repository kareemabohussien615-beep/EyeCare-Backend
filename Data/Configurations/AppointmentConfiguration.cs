using EyeCare.Api.Common.Constants;
using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments", table =>
        {
            table.HasCheckConstraint(
                "CK_Appointments_Type",
                "[Type] IN ('InPerson', 'Video', 'FollowUp')");

            table.HasCheckConstraint(
                "CK_Appointments_Status",
                "[Status] IN ('Scheduled', 'Completed', 'Cancelled', 'NoShow')");
        });

        builder.HasKey(a => a.AppointmentId);

        builder.Property(a => a.AppointmentId).ValueGeneratedOnAdd();

        builder.Property(a => a.Type)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(a => a.Status)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(a => a.Notes)
            .HasMaxLength(1000);

        // One availability slot can be used by at most one appointment. Cancelled
        // appointments are ignored, so the slot can be booked again.
        builder.HasIndex(a => a.SlotId)
            .IsUnique()
            .HasFilter($"[Status] <> '{AppointmentStatuses.Cancelled}'");

        builder.HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Slot)
            .WithMany(s => s.Appointments)
            .HasForeignKey(a => a.SlotId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Appointment
            {
                AppointmentId = 1,
                PatientId = 1,
                DoctorId = 1,
                SlotId = 1,
                Type = "InPerson",
                Status = "Scheduled",
                Notes = "Routine retina follow-up."
            },
            new Appointment
            {
                AppointmentId = 2,
                PatientId = 2,
                DoctorId = 2,
                SlotId = 2,
                Type = "Video",
                Status = "Scheduled",
                Notes = "Cornea review."
            },
            new Appointment
            {
                AppointmentId = 3,
                PatientId = 3,
                DoctorId = 3,
                SlotId = 3,
                Type = "FollowUp",
                Status = "Completed",
                Notes = "Glaucoma pressure check completed."
            },
            new Appointment
            {
                AppointmentId = 4,
                PatientId = 4,
                DoctorId = 4,
                SlotId = 4,
                Type = "InPerson",
                Status = "Cancelled",
                Notes = "Patient cancelled due to travel."
            },
            new Appointment
            {
                AppointmentId = 5,
                PatientId = 5,
                DoctorId = 5,
                SlotId = 5,
                Type = "InPerson",
                Status = "Completed",
                Notes = "Pediatric eye examination."
            },
            new Appointment
            {
                AppointmentId = 6,
                PatientId = 1,
                DoctorId = 6,
                SlotId = 6,
                Type = "Video",
                Status = "Scheduled",
                Notes = "Retina second opinion."
            },
            new Appointment
            {
                AppointmentId = 7,
                PatientId = 2,
                DoctorId = 7,
                SlotId = 7,
                Type = "InPerson",
                Status = "NoShow",
                Notes = "Patient did not attend."
            },
            new Appointment
            {
                AppointmentId = 8,
                PatientId = 3,
                DoctorId = 8,
                SlotId = 8,
                Type = "FollowUp",
                Status = "Scheduled",
                Notes = "Glaucoma follow-up."
            },
            new Appointment
            {
                AppointmentId = 9,
                PatientId = 4,
                DoctorId = 9,
                SlotId = 9,
                Type = "InPerson",
                Status = "Completed",
                Notes = "Cataract pre-operative assessment."
            },
            new Appointment
            {
                AppointmentId = 10,
                PatientId = 5,
                DoctorId = 10,
                SlotId = 10,
                Type = "Video",
                Status = "Completed",
                Notes = "General eye consultation."
            });
    }
}
