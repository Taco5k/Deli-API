using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class Abdullahdsfds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "DeliveryPrice",
                table: "Orders",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherGovernorateDeliveryPrice",
                table: "Appsettingss",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SameGovernorateDeliveryPrice",
                table: "Appsettingss",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OtherGovernorateDeliveryPrice",
                table: "Appsettingss");

            migrationBuilder.DropColumn(
                name: "SameGovernorateDeliveryPrice",
                table: "Appsettingss");

            migrationBuilder.AlterColumn<int>(
                name: "DeliveryPrice",
                table: "Orders",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);
        }
    }
}
