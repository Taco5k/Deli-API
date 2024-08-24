using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class GovDpriceremovedddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CashierCustomerId",
                table: "Orders",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CashierCustomers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: true),
                    phoneNumber = table.Column<string>(type: "text", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashierCustomers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CashierCustomerId",
                table: "Orders",
                column: "CashierCustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_CashierCustomers_CashierCustomerId",
                table: "Orders",
                column: "CashierCustomerId",
                principalTable: "CashierCustomers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_CashierCustomers_CashierCustomerId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "CashierCustomers");

            migrationBuilder.DropIndex(
                name: "IX_Orders_CashierCustomerId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CashierCustomerId",
                table: "Orders");
        }
    }
}
