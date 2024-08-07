using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class ppdddddddgg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventorys_Orders_OrderId",
                table: "Inventorys");

            migrationBuilder.DropIndex(
                name: "IX_Inventorys_OrderId",
                table: "Inventorys");

            migrationBuilder.DropColumn(
                name: "InventoryIds",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Inventorys");

            migrationBuilder.AddColumn<Guid>(
                name: "InventoryId",
                table: "Orders",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_InventoryId",
                table: "Orders",
                column: "InventoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Inventorys_InventoryId",
                table: "Orders",
                column: "InventoryId",
                principalTable: "Inventorys",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Inventorys_InventoryId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_InventoryId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "InventoryId",
                table: "Orders");

            migrationBuilder.AddColumn<List<Guid>>(
                name: "InventoryIds",
                table: "Orders",
                type: "uuid[]",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrderId",
                table: "Inventorys",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Inventorys_OrderId",
                table: "Inventorys",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventorys_Orders_OrderId",
                table: "Inventorys",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");
        }
    }
}
