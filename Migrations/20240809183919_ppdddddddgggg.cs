using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class ppdddddddgggg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Statisticss",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StatName1 = table.Column<string>(type: "text", nullable: true),
                    StatArName1 = table.Column<string>(type: "text", nullable: true),
                    StatCount1 = table.Column<int>(type: "integer", nullable: true),
                    StatName2 = table.Column<string>(type: "text", nullable: true),
                    StatArName2 = table.Column<string>(type: "text", nullable: true),
                    StatCount2 = table.Column<int>(type: "integer", nullable: true),
                    StatName3 = table.Column<string>(type: "text", nullable: true),
                    StatArName3 = table.Column<string>(type: "text", nullable: true),
                    StatCount3 = table.Column<int>(type: "integer", nullable: true),
                    StatName4 = table.Column<string>(type: "text", nullable: true),
                    StatArName4 = table.Column<string>(type: "text", nullable: true),
                    StatCount4 = table.Column<int>(type: "integer", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statisticss", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Statisticss");
        }
    }
}
