using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class ssdddddddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "InventoryId",
                table: "Users",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DeliveryPrices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InnerDeliveryPrice = table.Column<int>(type: "integer", nullable: false),
                    OuterDeliveryPrice = table.Column<int>(type: "integer", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryPrices", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_InventoryId",
                table: "Users",
                column: "InventoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Inventorys_InventoryId",
                table: "Users",
                column: "InventoryId",
                principalTable: "Inventorys",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Inventorys_InventoryId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "DeliveryPrices");

            migrationBuilder.DropIndex(
                name: "IX_Users_InventoryId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "InventoryId",
                table: "Users");
        }
    }
}
