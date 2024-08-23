using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class GovDpriceremovedd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WelcomeEmailSubject",
                table: "Appsettingss",
                newName: "EnWelcomeEmailSubject");

            migrationBuilder.RenameColumn(
                name: "WelcomeEmailBody",
                table: "Appsettingss",
                newName: "EnWelcomeEmailBody");

            migrationBuilder.AddColumn<string>(
                name: "ArWelcomeEmailBody",
                table: "Appsettingss",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArWelcomeEmailSubject",
                table: "Appsettingss",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArWelcomeEmailBody",
                table: "Appsettingss");

            migrationBuilder.DropColumn(
                name: "ArWelcomeEmailSubject",
                table: "Appsettingss");

            migrationBuilder.RenameColumn(
                name: "EnWelcomeEmailSubject",
                table: "Appsettingss",
                newName: "WelcomeEmailSubject");

            migrationBuilder.RenameColumn(
                name: "EnWelcomeEmailBody",
                table: "Appsettingss",
                newName: "WelcomeEmailBody");
        }
    }
}
