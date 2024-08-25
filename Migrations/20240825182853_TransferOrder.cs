using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class TransferOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OrderId",
                table: "Transfers",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transfers_OrderId",
                table: "Transfers",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Orders_OrderId",
                table: "Transfers",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Orders_OrderId",
                table: "Transfers");

            migrationBuilder.DropIndex(
                name: "IX_Transfers_OrderId",
                table: "Transfers");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Transfers");
        }
    }
}
