using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class pp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "InventoryItems",
                newName: "TotalQuantity");

            migrationBuilder.AddColumn<int>(
                name: "ReservedQuantity",
                table: "Items",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalQuantity",
                table: "Items",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AvailableQuantity",
                table: "InventoryItems",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReservedQuantity",
                table: "InventoryItems",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReservedQuantity",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "TotalQuantity",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "AvailableQuantity",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ReservedQuantity",
                table: "InventoryItems");

            migrationBuilder.RenameColumn(
                name: "TotalQuantity",
                table: "InventoryItems",
                newName: "Quantity");
        }
    }
}
