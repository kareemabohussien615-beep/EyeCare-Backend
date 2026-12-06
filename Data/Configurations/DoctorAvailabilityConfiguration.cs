using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class DoctorAvailabilityConfiguration : IEntityTypeConfiguration<DoctorAvailability>
{
    public void Configure(EntityTypeBuilder<DoctorAvailability> builder)
    {
        builder.ToTable("DoctorAvailabilities", table =>
            table.HasCheckConstraint(
                "CK_DoctorAvailabilities_TimeRange",
                "[EndTime] > [StartTime]"));

        builder.HasKey(a => a.SlotId);

        builder.Property(a => a.SlotId).ValueGeneratedOnAdd();

        builder.Property(a => a.SlotDate)
            .HasColumnType("date");

        builder.Property(a => a.StartTime)
            .HasColumnType("time");

        builder.Property(a => a.EndTime)
            .HasColumnType("time");

        builder.HasIndex(a => new { a.DoctorId, a.SlotDate, a.StartTime })
            .IsUnique();

        builder.HasOne(a => a.Doctor)
            .WithMany(d => d.Availabilities)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new DoctorAvailability
            {
                SlotId = 1,
                DoctorId = 1,
                SlotDate = new DateOnly(2026, 12, 7),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(9, 30),
                IsBooked = true
            },
            new DoctorAvailability
            {
                SlotId = 2,
                DoctorId = 2,
                SlotDate = new DateOnly(2026, 12, 7),
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(10, 30),
                IsBooked = true
            },
            new DoctorAvailability
            {
                SlotId = 3,
                DoctorId = 3,
                SlotDate = new DateOnly(2026, 11, 30),
                StartTime = new TimeOnly(11, 0),
                EndTime = new TimeOnly(11, 30),
                IsBooked = true
            },
            new DoctorAvailability
            {
                SlotId = 4,
                DoctorId = 4,
                SlotDate = new DateOnly(2026, 11, 30),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(9, 30),
                IsBooked = false
            },
            new DoctorAvailability
            {
                SlotId = 5,
                DoctorId = 5,
                SlotDate = new DateOnly(2026, 12, 1),
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(10, 30),
                IsBooked = true
            },
            new DoctorAvailability
            {
                SlotId = 6,
                DoctorId = 6,
                SlotDate = new DateOnly(2026, 12, 8),
                StartTime = new TimeOnly(11, 0),
                EndTime = new TimeOnly(11, 30),
                IsBooked = true
            },
            new DoctorAvailability
            {
                SlotId = 7,
                DoctorId = 7,
                SlotDate = new DateOnly(2026, 12, 1),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(9, 30),
                IsBooked = false
            },
            new DoctorAvailability
            {
                SlotId = 8,
                DoctorId = 8,
                SlotDate = new DateOnly(2026, 12, 9),
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(10, 30),
                IsBooked = true
            },
            new DoctorAvailability
            {
                SlotId = 9,
                DoctorId = 9,
                SlotDate = new DateOnly(2026, 12, 2),
                StartTime = new TimeOnly(11, 0),
                EndTime = new TimeOnly(11, 30),
                IsBooked = true
            },
            new DoctorAvailability
            {
                SlotId = 10,
                DoctorId = 10,
                SlotDate = new DateOnly(2026, 12, 3),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(9, 30),
                IsBooked = true
            },
            new DoctorAvailability
            {
                SlotId = 11,
                DoctorId = 1,
                SlotDate = new DateOnly(2026, 12, 10),
                StartTime = new TimeOnly(10, 0),
                EndTime = new TimeOnly(10, 30),
                IsBooked = false
            },
            new DoctorAvailability
            {
                SlotId = 12,
                DoctorId = 2,
                SlotDate = new DateOnly(2026, 12, 11),
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(9, 30),
                IsBooked = false
            });
    }
}
