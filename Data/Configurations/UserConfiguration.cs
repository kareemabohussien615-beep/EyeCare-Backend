using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", table =>
            table.HasCheckConstraint(
                "CK_Users_Role",
                "[Role] IN ('Admin', 'Doctor', 'Patient', 'Pharmacist')"));

        builder.HasKey(u => u.UserId);

        builder.Property(u => u.UserId).ValueGeneratedOnAdd();

        builder.Property(u => u.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(u => u.Role)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(u => u.Phone)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(u => u.IsActive)
            .HasDefaultValue(true);

        builder.Property(u => u.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasData(
            new User
            {
                UserId = 1,
                FullName = "Dr. Ahmed Ali",
                Email = "ahmed.ali@eyecare.test",
                PasswordHash = "demo-hash-001",
                Role = "Doctor",
                Phone = "+20-100-000-0001",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 10, 8, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 2,
                FullName = "Dr. Mona Hassan",
                Email = "mona.hassan@eyecare.test",
                PasswordHash = "demo-hash-002",
                Role = "Doctor",
                Phone = "+20-100-000-0002",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 11, 9, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 3,
                FullName = "Dr. Omar Samir",
                Email = "omar.samir@eyecare.test",
                PasswordHash = "demo-hash-003",
                Role = "Doctor",
                Phone = "+20-100-000-0003",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 12, 10, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 4,
                FullName = "Dr. Sara Adel",
                Email = "sara.adel@eyecare.test",
                PasswordHash = "demo-hash-004",
                Role = "Doctor",
                Phone = "+20-100-000-0004",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 13, 8, 30, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 5,
                FullName = "Dr. Khaled Nabil",
                Email = "khaled.nabil@eyecare.test",
                PasswordHash = "demo-hash-005",
                Role = "Doctor",
                Phone = "+20-100-000-0005",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 14, 9, 30, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 6,
                FullName = "Dr. Heba Mostafa",
                Email = "heba.mostafa@eyecare.test",
                PasswordHash = "demo-hash-006",
                Role = "Doctor",
                Phone = "+20-100-000-0006",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 7,
                FullName = "Dr. Youssef Tarek",
                Email = "youssef.tarek@eyecare.test",
                PasswordHash = "demo-hash-007",
                Role = "Doctor",
                Phone = "+20-100-000-0007",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 16, 8, 15, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 8,
                FullName = "Dr. Nada Ibrahim",
                Email = "nada.ibrahim@eyecare.test",
                PasswordHash = "demo-hash-008",
                Role = "Doctor",
                Phone = "+20-100-000-0008",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 17, 9, 15, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 9,
                FullName = "Dr. Mahmoud Fathy",
                Email = "mahmoud.fathy@eyecare.test",
                PasswordHash = "demo-hash-009",
                Role = "Doctor",
                Phone = "+20-100-000-0009",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 18, 10, 15, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 10,
                FullName = "Dr. Rania Said",
                Email = "rania.said@eyecare.test",
                PasswordHash = "demo-hash-010",
                Role = "Doctor",
                Phone = "+20-100-000-0010",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 19, 8, 45, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 11,
                FullName = "Omar Khaled",
                Email = "omar.khaled@eyecare.test",
                PasswordHash = "demo-hash-011",
                Role = "Patient",
                Phone = "+20-101-000-0011",
                IsActive = true,
                CreatedAt = new DateTime(2025, 2, 1, 11, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 12,
                FullName = "Salma Mostafa",
                Email = "salma.mostafa@eyecare.test",
                PasswordHash = "demo-hash-012",
                Role = "Patient",
                Phone = "+20-101-000-0012",
                IsActive = true,
                CreatedAt = new DateTime(2025, 2, 2, 12, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 13,
                FullName = "Yousef Adel",
                Email = "yousef.adel@eyecare.test",
                PasswordHash = "demo-hash-013",
                Role = "Patient",
                Phone = "+20-101-000-0013",
                IsActive = true,
                CreatedAt = new DateTime(2025, 2, 3, 13, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 14,
                FullName = "Nour Hassan",
                Email = "nour.hassan@eyecare.test",
                PasswordHash = "demo-hash-014",
                Role = "Patient",
                Phone = "+20-101-000-0014",
                IsActive = true,
                CreatedAt = new DateTime(2025, 2, 4, 14, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 15,
                FullName = "Karim Tarek",
                Email = "karim.tarek@eyecare.test",
                PasswordHash = "demo-hash-015",
                Role = "Patient",
                Phone = "+20-101-000-0015",
                IsActive = true,
                CreatedAt = new DateTime(2025, 2, 5, 15, 0, 0, DateTimeKind.Utc)
            });
    }
}
