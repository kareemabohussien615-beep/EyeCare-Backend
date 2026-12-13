using EyeCare.Api.Common.Constants;
using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.HasKey(a => a.AdminId);
        builder.HasOne(a => a.User).WithOne().HasForeignKey<Admin>(a => a.UserId);

        builder.HasData(
            new Admin { AdminId = 1, UserId = 16, CanManageUsers = true, CanManageDoctors = true, CanManagePharmacies = true, CanMonitorActivity = true }
        );
    }
}

public class AdminUserSeed : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasData(
            new User { UserId = 16, Email = "admin@eyecare.test", PasswordHash = SeedPassword.Default, Role = Roles.Admin, Phone = "01000000016", IsActive = true, IsEmailVerified = true, CreatedAt = new DateTime(2026, 11, 1) }
        );
    }
}