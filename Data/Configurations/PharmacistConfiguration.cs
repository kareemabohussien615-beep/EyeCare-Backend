using EyeCare.Api.Common.Constants;
using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class PharmacistConfiguration : IEntityTypeConfiguration<Pharmacist>
{
    public void Configure(EntityTypeBuilder<Pharmacist> builder)
    {
        builder.HasKey(p => p.PharmacistId);
        builder.HasOne(p => p.User).WithOne().HasForeignKey<Pharmacist>(p => p.UserId);
        builder.HasOne(p => p.Pharmacy).WithMany().HasForeignKey(p => p.PharmacyId);

        builder.HasData(
            new Pharmacist { PharmacistId = 1, UserId = 17, PharmacyId = 1, LicenseNo = "PH-1001", HireDate = new DateOnly(2025, 3, 1) }
        );
    }
}

public class PharmacistUserSeed : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasData(
            new User { UserId = 17, Email = "pharmacist@eyecare.test", PasswordHash = SeedPassword.Default, Role = Roles.Pharmacist, Phone = "01000000017", IsActive = true, IsEmailVerified = true, CreatedAt = new DateTime(2026, 11, 1) }
        );
    }
}