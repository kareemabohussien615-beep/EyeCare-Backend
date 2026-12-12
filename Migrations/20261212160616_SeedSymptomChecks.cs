using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedSymptomChecks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "SymptomChecks",
                columns: new[] { "CheckId", "Advice", "AffectedEye", "CheckDate", "Discharge", "Itching", "Pain", "PatientId", "RecommendDoctor", "Redness", "Summary" },
                values: new object[,]
                {
                    { 1, "Avoid rubbing your eyes", "Both", new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), false, true, false, 1, false, true, "Redness and itching" },
                    { 2, "See an eye doctor soon", "Left", new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), false, false, true, 2, true, true, "Painful red eye" },
                    { 3, "Keep the eye clean and see a doctor", "Right", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, false, false, 3, true, true, "Redness with discharge" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SymptomChecks",
                keyColumn: "CheckId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SymptomChecks",
                keyColumn: "CheckId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SymptomChecks",
                keyColumn: "CheckId",
                keyValue: 3);
        }
    }
}
