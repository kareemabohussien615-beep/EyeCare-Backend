using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdmins : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "IsActive", "PasswordHash", "Phone", "Role" },
                values: new object[] { 16, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@eyecare.test", true, "test-hash", "01000000016", "Admin" });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "AdminId", "CanManageDoctors", "CanManagePharmacies", "CanManageUsers", "CanMonitorActivity", "UserId" },
                values: new object[] { 1, true, true, true, true, 16 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "AdminId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 16);
        }
    }
}
