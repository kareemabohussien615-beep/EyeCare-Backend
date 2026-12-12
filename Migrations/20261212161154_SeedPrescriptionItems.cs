using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedPrescriptionItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PrescriptionItems",
                columns: new[] { "ItemNo", "PrescriptionId", "Dosage", "Duration", "Frequency", "MedicineName" },
                values: new object[,]
                {
                    { 1, 1, "1 drop", "2 weeks", "4 times daily", "Artificial Tears" },
                    { 1, 2, "1 drop", "1 month", "Twice daily", "Timolol" },
                    { 1, 3, "1 drop", "1 week", "Twice daily", "Prednisolone" },
                    { 1, 4, "1 drop", "Until surgery", "As needed", "Artificial Tears" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PrescriptionItems",
                keyColumns: new[] { "ItemNo", "PrescriptionId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "PrescriptionItems",
                keyColumns: new[] { "ItemNo", "PrescriptionId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "PrescriptionItems",
                keyColumns: new[] { "ItemNo", "PrescriptionId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "PrescriptionItems",
                keyColumns: new[] { "ItemNo", "PrescriptionId" },
                keyValues: new object[] { 1, 4 });
        }
    }
}
