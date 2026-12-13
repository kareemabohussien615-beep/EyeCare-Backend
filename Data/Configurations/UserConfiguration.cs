using EyeCare.Api.Common.Constants;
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
                $"[Role] IN ('{Roles.Admin}', '{Roles.Doctor}', '{Roles.Patient}', '{Roles.Pharmacist}')"));

        builder.HasKey(u => u.UserId);

        builder.Property(u => u.UserId).ValueGeneratedOnAdd();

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

        builder.Property(u => u.IsEmailVerified)
            .HasDefaultValue(false);

        builder.Property(u => u.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasData(
            new User
            {
                UserId = 1,
                Email = "ahmed.ali@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0001",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 10, 8, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 2,
                Email = "mona.hassan@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0002",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 11, 9, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 3,
                Email = "omar.samir@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0003",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 12, 10, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 4,
                Email = "sara.adel@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0004",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 13, 8, 30, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 5,
                Email = "khaled.nabil@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0005",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 14, 9, 30, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 6,
                Email = "heba.mostafa@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0006",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 7,
                Email = "youssef.tarek@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0007",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 16, 8, 15, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 8,
                Email = "nada.ibrahim@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0008",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 17, 9, 15, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 9,
                Email = "mahmoud.fathy@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0009",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 18, 10, 15, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 10,
                Email = "rania.said@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Doctor,
                Phone = "+20-100-000-0010",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 1, 19, 8, 45, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 11,
                Email = "omar.khaled@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Patient,
                Phone = "+20-101-000-0011",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 2, 1, 11, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 12,
                Email = "salma.mostafa@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Patient,
                Phone = "+20-101-000-0012",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 2, 2, 12, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 13,
                Email = "yousef.adel@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Patient,
                Phone = "+20-101-000-0013",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 2, 3, 13, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 14,
                Email = "nour.hassan@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Patient,
                Phone = "+20-101-000-0014",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 2, 4, 14, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                UserId = 15,
                Email = "karim.tarek@eyecare.test",
                PasswordHash = SeedPassword.Default,
                Role = Roles.Patient,
                Phone = "+20-101-000-0015",
                IsActive = true,
                IsEmailVerified = true,
                CreatedAt = new DateTime(2025, 2, 5, 15, 0, 0, DateTimeKind.Utc)
            });
    }
}
