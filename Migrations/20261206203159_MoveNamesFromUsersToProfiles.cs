using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeCare.Api.Migrations
{
    /// <inheritdoc />
    public partial class MoveNamesFromUsersToProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Patients",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Doctors",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            // Copy the existing names from the authentication table into the
            // doctor and patient profiles before removing them from Users.
            migrationBuilder.Sql(
                """
                UPDATE [Doctors]
                SET [FullName] = [Users].[FullName]
                FROM [Doctors]
                INNER JOIN [Users] ON [Users].[UserId] = [Doctors].[UserId];

                UPDATE [Patients]
                SET [FullName] = [Users].[FullName]
                FROM [Patients]
                INNER JOIN [Users] ON [Users].[UserId] = [Patients].[UserId];
                """);

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Users",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            // Restore the names to Users before the profile columns are removed.
            migrationBuilder.Sql(
                """
                UPDATE [Users]
                SET [FullName] = [Doctors].[FullName]
                FROM [Users]
                INNER JOIN [Doctors] ON [Doctors].[UserId] = [Users].[UserId];

                UPDATE [Users]
                SET [FullName] = [Patients].[FullName]
                FROM [Users]
                INNER JOIN [Patients] ON [Patients].[UserId] = [Users].[UserId];
                """);

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Doctors");
        }
    }
}
