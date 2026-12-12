using EyeCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCare.Api.Data.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(n => n.NotificationId);
        builder.Property(n => n.Title).HasMaxLength(200);
        builder.Property(n => n.Message).HasMaxLength(1000);
        builder.HasOne(n => n.User).WithMany().HasForeignKey(n => n.UserId);

        builder.HasData(
            new Notification { NotificationId = 1, UserId = 11, Title = "Order Delivered", Message = "Your medicine order has been delivered.", IsRead = true, CreatedAt = new DateTime(2026, 11, 24) },
            new Notification { NotificationId = 2, UserId = 14, Title = "Order Received", Message = "Your order is being prepared.", IsRead = false, CreatedAt = new DateTime(2026, 12, 3) },
            new Notification { NotificationId = 3, UserId = 1, Title = "New Appointment", Message = "A patient booked an appointment with you.", IsRead = false, CreatedAt = new DateTime(2026, 12, 5) }
        );
    }
}