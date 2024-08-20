using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class zzzzddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfApproval",
                table: "Transfers",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfCancellation",
                table: "Transfers",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfCompletion",
                table: "Transfers",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfDelivering",
                table: "Transfers",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfRejection",
                table: "Transfers",
                type: "timestamp without time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfApproval",
                table: "Transfers");

            migrationBuilder.DropColumn(
                name: "DateOfCancellation",
                table: "Transfers");

            migrationBuilder.DropColumn(
                name: "DateOfCompletion",
                table: "Transfers");

            migrationBuilder.DropColumn(
                name: "DateOfDelivering",
                table: "Transfers");

            migrationBuilder.DropColumn(
                name: "DateOfRejection",
                table: "Transfers");
        }
    }
}
