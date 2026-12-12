using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedMedicineOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MedicineOrders",
                columns: new[] { "OrderId", "DeliveryOption", "OrderDate", "PatientId", "PharmacyId", "PrescriptionId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, "Delivery", new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 1, "Delivered", 90m },
                    { 2, "Pickup", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, null, "Pending", 45m },
                    { 3, "Delivery", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, 4, "Pending", 45m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MedicineOrders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MedicineOrders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MedicineOrders",
                keyColumn: "OrderId",
                keyValue: 3);
        }
    }
}
