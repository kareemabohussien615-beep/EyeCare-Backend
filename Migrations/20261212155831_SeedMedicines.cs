using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedMedicines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Medicines",
                columns: new[] { "MedicineId", "Description", "DosageForm", "Name", "RequiresPrescription" },
                values: new object[,]
                {
                    { 1, "Lubricant for dry eyes", "Eye Drops", "Artificial Tears", false },
                    { 2, "Antibiotic for eye infections", "Eye Drops", "Tobramycin", true },
                    { 3, "Relief for eye allergy", "Eye Drops", "Olopatadine", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "MedicineId",
                keyValue: 3);
        }
    }
}
