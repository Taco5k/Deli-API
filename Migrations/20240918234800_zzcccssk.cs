using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class zzcccssk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WalletOwner_Wallets_AppUser_WalletId",
                table: "WalletOwner");

            migrationBuilder.DropForeignKey(
                name: "FK_WalletOwner_Wallets_Inventory_WalletId",
                table: "WalletOwner");

            migrationBuilder.DropForeignKey(
                name: "FK_WalletOwner_Wallets_WalletId",
                table: "WalletOwner");

            migrationBuilder.DropIndex(
                name: "IX_Wallets_WalletOwnerId",
                table: "Wallets");

            migrationBuilder.DropIndex(
                name: "IX_WalletOwner_AppUser_WalletId",
                table: "WalletOwner");

            migrationBuilder.DropIndex(
                name: "IX_WalletOwner_Inventory_WalletId",
                table: "WalletOwner");

            migrationBuilder.DropIndex(
                name: "IX_WalletOwner_WalletId",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "AppUser_WalletId",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "Inventory_WalletId",
                table: "WalletOwner");

            migrationBuilder.CreateIndex(
                name: "IX_Wallets_WalletOwnerId",
                table: "Wallets",
                column: "WalletOwnerId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Wallets_WalletOwnerId",
                table: "Wallets");

            migrationBuilder.AddColumn<Guid>(
                name: "AppUser_WalletId",
                table: "WalletOwner",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Inventory_WalletId",
                table: "WalletOwner",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wallets_WalletOwnerId",
                table: "Wallets",
                column: "WalletOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletOwner_AppUser_WalletId",
                table: "WalletOwner",
                column: "AppUser_WalletId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletOwner_Inventory_WalletId",
                table: "WalletOwner",
                column: "Inventory_WalletId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletOwner_WalletId",
                table: "WalletOwner",
                column: "WalletId");

            migrationBuilder.AddForeignKey(
                name: "FK_WalletOwner_Wallets_AppUser_WalletId",
                table: "WalletOwner",
                column: "AppUser_WalletId",
                principalTable: "Wallets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WalletOwner_Wallets_Inventory_WalletId",
                table: "WalletOwner",
                column: "Inventory_WalletId",
                principalTable: "Wallets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WalletOwner_Wallets_WalletId",
                table: "WalletOwner",
                column: "WalletId",
                principalTable: "Wallets",
                principalColumn: "Id");
        }
    }
}
