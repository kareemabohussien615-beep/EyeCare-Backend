using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> builder)
    {
        builder.HasKey(l => l.LogId);
        builder.Property(l => l.Action).HasMaxLength(500);
        builder.HasOne(l => l.User).WithMany().HasForeignKey(l => l.UserId);

        builder.HasData(
            new ActivityLog { LogId = 1, UserId = 16, Action = "Admin verified a pharmacy", CreatedAt = new DateTime(2026, 11, 2) },
            new ActivityLog { LogId = 2, UserId = 11, Action = "Patient placed a medicine order", CreatedAt = new DateTime(2026, 11, 23) },
            new ActivityLog { LogId = 3, UserId = 17, Action = "Pharmacist updated order status", CreatedAt = new DateTime(2026, 11, 24) }
        );
    }
}