using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedActivityLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ActivityLogs",
                columns: new[] { "LogId", "Action", "CreatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, "Admin verified a pharmacy", new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 16 },
                    { 2, "Patient placed a medicine order", new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 3, "Pharmacist updated order status", new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ActivityLogs",
                keyColumn: "LogId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ActivityLogs",
                keyColumn: "LogId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ActivityLogs",
                keyColumn: "LogId",
                keyValue: 3);
        }
    }
}
