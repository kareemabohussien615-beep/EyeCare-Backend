using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedPharmacists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "IsActive", "PasswordHash", "Phone", "Role" },
                values: new object[] { 17, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "pharmacist@eyecare.test", true, "test-hash", "01000000017", "Pharmacist" });

            migrationBuilder.InsertData(
                table: "Pharmacists",
                columns: new[] { "PharmacistId", "HireDate", "LicenseNo", "PharmacyId", "UserId" },
                values: new object[] { 1, new DateOnly(2025, 3, 1), "PH-1001", 1, 17 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Pharmacists",
                keyColumn: "PharmacistId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 17);
        }
    }
}
