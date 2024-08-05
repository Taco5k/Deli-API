using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class szs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DeliveryGuyId",
                table: "Transfers",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DeliveryGuys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    Image = table.Column<string>(type: "text", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryGuys", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transfers_DeliveryGuyId",
                table: "Transfers",
                column: "DeliveryGuyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_DeliveryGuys_DeliveryGuyId",
                table: "Transfers",
                column: "DeliveryGuyId",
                principalTable: "DeliveryGuys",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_DeliveryGuys_DeliveryGuyId",
                table: "Transfers");

            migrationBuilder.DropTable(
                name: "DeliveryGuys");

            migrationBuilder.DropIndex(
                name: "IX_Transfers_DeliveryGuyId",
                table: "Transfers");

            migrationBuilder.DropColumn(
                name: "DeliveryGuyId",
                table: "Transfers");
        }
    }
}
