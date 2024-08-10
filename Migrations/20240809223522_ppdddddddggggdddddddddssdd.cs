using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class ppdddddddggggdddddddddssdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeliAddress",
                table: "Appsettingss",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DeliArAddress",
                table: "Appsettingss",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Latitude",
                table: "Appsettingss",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Longitude",
                table: "Appsettingss",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Questionss",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Question = table.Column<string>(type: "text", nullable: true),
                    ArQuestion = table.Column<string>(type: "text", nullable: true),
                    Answer = table.Column<string>(type: "text", nullable: true),
                    ArAnswer = table.Column<string>(type: "text", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questionss", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Questionss");

            migrationBuilder.DropColumn(
                name: "DeliAddress",
                table: "Appsettingss");

            migrationBuilder.DropColumn(
                name: "DeliArAddress",
                table: "Appsettingss");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Appsettingss");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Appsettingss");
        }
    }
}
