using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class zzccc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wallets_WalletOwner_WalletOwnerId",
                table: "Wallets");

            migrationBuilder.AlterColumn<Guid>(
                name: "WalletOwnerId",
                table: "Wallets",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "AppUser_PhoneNumber",
                table: "WalletOwner",
                type: "text",
                nullable: true);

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

            migrationBuilder.AddColumn<Guid>(
                name: "WalletId",
                table: "WalletOwner",
                type: "uuid",
                nullable: true);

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

            migrationBuilder.AddForeignKey(
                name: "FK_Wallets_WalletOwner_WalletOwnerId",
                table: "Wallets",
                column: "WalletOwnerId",
                principalTable: "WalletOwner",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropForeignKey(
                name: "FK_Wallets_WalletOwner_WalletOwnerId",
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
                name: "AppUser_PhoneNumber",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "AppUser_WalletId",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "Inventory_WalletId",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "WalletId",
                table: "WalletOwner");

            migrationBuilder.AlterColumn<Guid>(
                name: "WalletOwnerId",
                table: "Wallets",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Wallets_WalletOwner_WalletOwnerId",
                table: "Wallets",
                column: "WalletOwnerId",
                principalTable: "WalletOwner",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
