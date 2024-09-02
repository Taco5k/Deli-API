using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class ssaazzzzzsss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DateOfShipped",
                table: "Orders",
                newName: "DateOfPreparingToDeliver");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfDelivering",
                table: "Orders",
                type: "timestamp without time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfDelivering",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "DateOfPreparingToDeliver",
                table: "Orders",
                newName: "DateOfShipped");
        }
    }
}
