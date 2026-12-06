using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Name", "Specialty" },
                values: new object[,]
                {
                    { 1, "Dr. Ahmed Ali", "Retina" },
                    { 2, "Dr. Mona Hassan", "Cornea" },
                    { 3, "Dr. Omar Samir", "Glaucoma" },
                    { 4, "Dr. Sara Adel", "Cataract" },
                    { 5, "Dr. Khaled Nabil", "Pediatric Ophthalmology" },
                    { 6, "Dr. Heba Mostafa", "Retina" },
                    { 7, "Dr. Youssef Tarek", "Cornea" },
                    { 8, "Dr. Nada Ibrahim", "Glaucoma" },
                    { 9, "Dr. Mahmoud Fathy", "Cataract" },
                    { 10, "Dr. Rania Said", "General Ophthalmology" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Doctors");
        }
    }
}
