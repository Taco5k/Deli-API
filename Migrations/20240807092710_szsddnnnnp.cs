using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class szsddnnnnp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresss_Users_AppUserId",
                table: "Addresss");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Addresss_AddressId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_AddressId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "AddressId",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "Latidute",
                table: "Addresss",
                newName: "Latitude");

            migrationBuilder.RenameColumn(
                name: "AppUserId",
                table: "Addresss",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Addresss_AppUserId",
                table: "Addresss",
                newName: "IX_Addresss_UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresss_Users_UserId",
                table: "Addresss",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresss_Users_UserId",
                table: "Addresss");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Addresss",
                newName: "AppUserId");

            migrationBuilder.RenameColumn(
                name: "Latitude",
                table: "Addresss",
                newName: "Latidute");

            migrationBuilder.RenameIndex(
                name: "IX_Addresss_UserId",
                table: "Addresss",
                newName: "IX_Addresss_AppUserId");

            migrationBuilder.AddColumn<Guid>(
                name: "AddressId",
                table: "Users",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_AddressId",
                table: "Users",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresss_Users_AppUserId",
                table: "Addresss",
                column: "AppUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Addresss_AddressId",
                table: "Users",
                column: "AddressId",
                principalTable: "Addresss",
                principalColumn: "Id");
        }
    }
}
