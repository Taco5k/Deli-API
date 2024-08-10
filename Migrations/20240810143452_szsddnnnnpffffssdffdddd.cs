using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class szsddnnnnpffffssdffdddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CashierTotalPaidPrice",
                table: "Orders",
                newName: "RemainingPrice");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfCashierOrderCompleted",
                table: "Orders",
                type: "timestamp without time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfCashierOrderCompleted",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "RemainingPrice",
                table: "Orders",
                newName: "CashierTotalPaidPrice");
        }
    }
}
