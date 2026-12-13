using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class M3DataLayerReadiness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "VerificationStatus",
                table: "Doctors",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Pending");

            // Map the old boolean before dropping it: true -> Verified, false -> Pending.
            migrationBuilder.Sql(
                """
                UPDATE [Doctors]
                SET [VerificationStatus] = CASE
                    WHEN [IsVerified] = 1 THEN 'Verified'
                    ELSE 'Pending'
                END;
                """);

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "Doctors");

            migrationBuilder.CreateTable(
                name: "EmailVerificationTokens",
                columns: table => new
                {
                    TokenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailVerificationTokens", x => x.TokenId);
                    table.ForeignKey(
                        name: "FK_EmailVerificationTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    RefreshTokenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplacedByTokenHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.RefreshTokenId);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 1,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 2,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 3,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 4,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 5,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 6,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 7,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 8,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 9,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 10,
                column: "VerificationStatus",
                value: "Verified");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 16,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 17,
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { true, "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG" });

            // Every account that existed before this migration is treated as verified.
            // This runs after the generated seed updates so they cannot reset the value.
            migrationBuilder.Sql("UPDATE [Users] SET [IsEmailVerified] = 1;");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Doctors_VerificationStatus",
                table: "Doctors",
                sql: "[VerificationStatus] IN ('Pending', 'Verified', 'Rejected')");

            migrationBuilder.CreateIndex(
                name: "IX_EmailVerificationTokens_TokenHash",
                table: "EmailVerificationTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmailVerificationTokens_UserId",
                table: "EmailVerificationTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailVerificationTokens");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Doctors_VerificationStatus",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "IsEmailVerified",
                table: "Users");

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "Doctors",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // Rollback is lossy for Rejected, which maps to false.
            migrationBuilder.Sql(
                """
                UPDATE [Doctors]
                SET [IsVerified] = CASE
                    WHEN [VerificationStatus] = 'Verified' THEN 1
                    ELSE 0
                END;
                """);

            migrationBuilder.DropColumn(
                name: "VerificationStatus",
                table: "Doctors");

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 1,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 2,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 3,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 4,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 5,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 6,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 7,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 8,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 9,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 10,
                column: "IsVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "demo-hash-001");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "PasswordHash",
                value: "demo-hash-002");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "PasswordHash",
                value: "demo-hash-003");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                column: "PasswordHash",
                value: "demo-hash-004");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                column: "PasswordHash",
                value: "demo-hash-005");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                column: "PasswordHash",
                value: "demo-hash-006");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                column: "PasswordHash",
                value: "demo-hash-007");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                column: "PasswordHash",
                value: "demo-hash-008");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                column: "PasswordHash",
                value: "demo-hash-009");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                column: "PasswordHash",
                value: "demo-hash-010");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                column: "PasswordHash",
                value: "demo-hash-011");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                column: "PasswordHash",
                value: "demo-hash-012");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                column: "PasswordHash",
                value: "demo-hash-013");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                column: "PasswordHash",
                value: "demo-hash-014");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                column: "PasswordHash",
                value: "demo-hash-015");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 16,
                column: "PasswordHash",
                value: "test-hash");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 17,
                column: "PasswordHash",
                value: "test-hash");
        }
    }
}
