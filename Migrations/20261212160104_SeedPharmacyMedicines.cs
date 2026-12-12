using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedPharmacyMedicines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PharmacyMedicines",
                columns: new[] { "MedicineId", "PharmacyId", "Availability", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 1, 1, true, 45m, 50 },
                    { 2, 1, true, 30m, 20 },
                    { 3, 2, true, 75m, 15 },
                    { 1, 3, false, 40m, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PharmacyMedicines",
                keyColumns: new[] { "MedicineId", "PharmacyId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "PharmacyMedicines",
                keyColumns: new[] { "MedicineId", "PharmacyId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "PharmacyMedicines",
                keyColumns: new[] { "MedicineId", "PharmacyId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "PharmacyMedicines",
                keyColumns: new[] { "MedicineId", "PharmacyId" },
                keyValues: new object[] { 1, 3 });
        }
    }
}
