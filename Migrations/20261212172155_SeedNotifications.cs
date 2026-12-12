using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "NotificationId", "CreatedAt", "IsRead", "Message", "Title", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Your medicine order has been delivered.", "Order Delivered", 11 },
                    { 2, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Your order is being prepared.", "Order Received", 14 },
                    { 3, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "A patient booked an appointment with you.", "New Appointment", 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "NotificationId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "NotificationId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "NotificationId",
                keyValue: 3);
        }
    }
}
