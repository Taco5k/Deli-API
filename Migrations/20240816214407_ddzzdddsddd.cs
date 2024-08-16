using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class ddzzdddsddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArRedirectButton",
                table: "WhoAreWes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArRedirectButton",
                table: "QualityToolss",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArRedirectButton",
                table: "DiscoverDelis",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArRedirectButton",
                table: "WhoAreWes");

            migrationBuilder.DropColumn(
                name: "ArRedirectButton",
                table: "QualityToolss");

            migrationBuilder.DropColumn(
                name: "ArRedirectButton",
                table: "DiscoverDelis");
        }
    }
}
