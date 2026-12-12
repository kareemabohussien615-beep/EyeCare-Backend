using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedPasswordResetTokens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PasswordResetTokens",
                columns: new[] { "TokenId", "ExpiresAt", "TokenHash", "UsedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "test-token-hash-1", new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "test-token-hash-2", null, 12 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PasswordResetTokens",
                keyColumn: "TokenId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PasswordResetTokens",
                keyColumn: "TokenId",
                keyValue: 2);
        }
    }
}
