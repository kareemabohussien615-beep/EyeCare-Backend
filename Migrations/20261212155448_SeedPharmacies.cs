using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedPharmacies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Pharmacies",
                columns: new[] { "PharmacyId", "DeliveryService", "Location", "Name", "Phone", "VerificationStatus", "WorkingHours" },
                values: new object[,]
                {
                    { 1, true, "Shibin El Kom", "El Ezaby Pharmacy", "01000000001", "Verified", "24 Hours" },
                    { 2, true, "Cairo", "Seif Pharmacy", "01000000002", "Verified", "9 AM - 12 AM" },
                    { 3, false, "Tanta", "El Shifa Pharmacy", "01000000003", "Pending", "10 AM - 10 PM" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Pharmacies",
                keyColumn: "PharmacyId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pharmacies",
                keyColumn: "PharmacyId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pharmacies",
                keyColumn: "PharmacyId",
                keyValue: 3);
        }
    }
}
