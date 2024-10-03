using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class zxzddbbbff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wallets_WalletOwner_OwnerId",
                table: "Wallets");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "Wallets",
                newName: "WalletOwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_Wallets_OwnerId",
                table: "Wallets",
                newName: "IX_Wallets_WalletOwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Wallets_WalletOwner_WalletOwnerId",
                table: "Wallets",
                column: "WalletOwnerId",
                principalTable: "WalletOwner",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wallets_WalletOwner_WalletOwnerId",
                table: "Wallets");

            migrationBuilder.RenameColumn(
                name: "WalletOwnerId",
                table: "Wallets",
                newName: "OwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_Wallets_WalletOwnerId",
                table: "Wallets",
                newName: "IX_Wallets_OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Wallets_WalletOwner_OwnerId",
                table: "Wallets",
                column: "OwnerId",
                principalTable: "WalletOwner",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
