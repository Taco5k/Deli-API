using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class zmzzssd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DeliveryGuyId",
                table: "Vehicles",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VehicleId",
                table: "DeliveryGuys",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_DeliveryGuyId",
                table: "Vehicles",
                column: "DeliveryGuyId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_DeliveryGuys_DeliveryGuyId",
                table: "Vehicles",
                column: "DeliveryGuyId",
                principalTable: "DeliveryGuys",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_DeliveryGuys_DeliveryGuyId",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_DeliveryGuyId",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "DeliveryGuyId",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "VehicleId",
                table: "DeliveryGuys");
        }
    }
}
