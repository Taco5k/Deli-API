using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class zzzznndd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_AddressDto_AddressId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "AddressDto");

            migrationBuilder.DropIndex(
                name: "IX_Orders_AddressId",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "AddressId",
                table: "Orders",
                newName: "AddStateId");

            migrationBuilder.AddColumn<string>(
                name: "AddFullAddress",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AddGovernorateId",
                table: "Orders",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AddLatitude",
                table: "Orders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AddLongitude",
                table: "Orders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AddName",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AddPhoneNumber",
                table: "Orders",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddFullAddress",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AddGovernorateId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AddLatitude",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AddLongitude",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AddName",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AddPhoneNumber",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "AddStateId",
                table: "Orders",
                newName: "AddressId");

            migrationBuilder.CreateTable(
                name: "AddressDto",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    FullAddress = table.Column<string>(type: "text", nullable: true),
                    GovernorateId = table.Column<Guid>(type: "uuid", nullable: true),
                    GovernorateName = table.Column<string>(type: "text", nullable: true),
                    Latitude = table.Column<double>(type: "double precision", nullable: true),
                    Longitude = table.Column<double>(type: "double precision", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    StateId = table.Column<Guid>(type: "uuid", nullable: true),
                    StateName = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddressDto", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AddressId",
                table: "Orders",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_AddressDto_AddressId",
                table: "Orders",
                column: "AddressId",
                principalTable: "AddressDto",
                principalColumn: "Id");
        }
    }
}
