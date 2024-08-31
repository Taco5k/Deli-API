using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class ssaa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Addresss_AddressId",
                table: "Orders");

            migrationBuilder.CreateTable(
                name: "AddressDto",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    FullAddress = table.Column<string>(type: "text", nullable: true),
                    Latitude = table.Column<double>(type: "double precision", nullable: true),
                    Longitude = table.Column<double>(type: "double precision", nullable: true),
                    GovernorateId = table.Column<Guid>(type: "uuid", nullable: true),
                    GovernorateName = table.Column<string>(type: "text", nullable: true),
                    StateId = table.Column<Guid>(type: "uuid", nullable: true),
                    StateName = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddressDto", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_AddressDto_AddressId",
                table: "Orders",
                column: "AddressId",
                principalTable: "AddressDto",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_AddressDto_AddressId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "AddressDto");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Addresss_AddressId",
                table: "Orders",
                column: "AddressId",
                principalTable: "Addresss",
                principalColumn: "Id");
        }
    }
}
