using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class zzzznndddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "AddressName",
                table: "Orders");

            migrationBuilder.AddColumn<List<Guid>>(
                name: "OrderIds",
                table: "Transfers",
                type: "uuid[]",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderIds",
                table: "Transfers");

            migrationBuilder.AddColumn<Guid>(
                name: "OrderId",
                table: "Transfers",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AddressName",
                table: "Orders",
                type: "text",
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
    }
}
