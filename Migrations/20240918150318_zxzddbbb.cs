using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Deli.Migrations
{
    /// <inheritdoc />
    public partial class zxzddbbb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresss_Users_UserId",
                table: "Addresss");

            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Users_UserId",
                table: "Carts");

            migrationBuilder.DropForeignKey(
                name: "FK_DeliveryOrders_Users_DeliveryId",
                table: "DeliveryOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Emails_Users_SenderId",
                table: "Emails");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_Inventorys_InventoryId",
                table: "InventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Inventorys_InventoryId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_CashierId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_DeliveryId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_UserId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Users_UserId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Inventorys_FromInventoryId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Inventorys_ToInventoryId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Users_UserId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_UsedCoupons_Users_UserId",
                table: "UsedCoupons");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Inventorys_InventoryId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_Users_UserId",
                table: "Vehicles");

            migrationBuilder.DropTable(
                name: "Inventorys");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "WalletOwner");

            migrationBuilder.RenameIndex(
                name: "IX_Users_RoleId",
                table: "WalletOwner",
                newName: "IX_WalletOwner_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_Users_InventoryId",
                table: "WalletOwner",
                newName: "IX_WalletOwner_InventoryId");

            migrationBuilder.AlterColumn<int>(
                name: "UserType",
                table: "WalletOwner",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<bool>(
                name: "OTPrequired",
                table: "WalletOwner",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<bool>(
                name: "IsSubbedToNews",
                table: "WalletOwner",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<bool>(
                name: "IsLocked",
                table: "WalletOwner",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "WalletOwner",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<string>(
                name: "ArName",
                table: "WalletOwner",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GovernorateId",
                table: "WalletOwner",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "WalletOwner",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "WalletOwner",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "WalletOwner",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OwnerType",
                table: "WalletOwner",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "WalletOwnerType",
                table: "WalletOwner",
                type: "character varying(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WalletOwner",
                table: "WalletOwner",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Wallets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Balance = table.Column<decimal>(type: "numeric", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    WalletName = table.Column<string>(type: "text", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wallets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wallets_WalletOwner_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "WalletOwner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FromWalletId = table.Column<Guid>(type: "uuid", nullable: true),
                    ToWalletId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_Wallets_FromWalletId",
                        column: x => x.FromWalletId,
                        principalTable: "Wallets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Transactions_Wallets_ToWalletId",
                        column: x => x.ToWalletId,
                        principalTable: "Wallets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WalletOwner_GovernorateId",
                table: "WalletOwner",
                column: "GovernorateId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_FromWalletId",
                table: "Transactions",
                column: "FromWalletId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ToWalletId",
                table: "Transactions",
                column: "ToWalletId");

            migrationBuilder.CreateIndex(
                name: "IX_Wallets_OwnerId",
                table: "Wallets",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresss_WalletOwner_UserId",
                table: "Addresss",
                column: "UserId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_WalletOwner_UserId",
                table: "Carts",
                column: "UserId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DeliveryOrders_WalletOwner_DeliveryId",
                table: "DeliveryOrders",
                column: "DeliveryId",
                principalTable: "WalletOwner",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Emails_WalletOwner_SenderId",
                table: "Emails",
                column: "SenderId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_WalletOwner_InventoryId",
                table: "InventoryItems",
                column: "InventoryId",
                principalTable: "WalletOwner",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_WalletOwner_CashierId",
                table: "Orders",
                column: "CashierId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_WalletOwner_DeliveryId",
                table: "Orders",
                column: "DeliveryId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_WalletOwner_InventoryId",
                table: "Orders",
                column: "InventoryId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_WalletOwner_UserId",
                table: "Orders",
                column: "UserId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_WalletOwner_UserId",
                table: "Reviews",
                column: "UserId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_WalletOwner_FromInventoryId",
                table: "Transfers",
                column: "FromInventoryId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_WalletOwner_ToInventoryId",
                table: "Transfers",
                column: "ToInventoryId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_WalletOwner_UserId",
                table: "Transfers",
                column: "UserId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsedCoupons_WalletOwner_UserId",
                table: "UsedCoupons",
                column: "UserId",
                principalTable: "WalletOwner",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_WalletOwner_UserId",
                table: "Vehicles",
                column: "UserId",
                principalTable: "WalletOwner",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WalletOwner_Governorates_GovernorateId",
                table: "WalletOwner",
                column: "GovernorateId",
                principalTable: "Governorates",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WalletOwner_Roles_RoleId",
                table: "WalletOwner",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WalletOwner_WalletOwner_InventoryId",
                table: "WalletOwner",
                column: "InventoryId",
                principalTable: "WalletOwner",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresss_WalletOwner_UserId",
                table: "Addresss");

            migrationBuilder.DropForeignKey(
                name: "FK_Carts_WalletOwner_UserId",
                table: "Carts");

            migrationBuilder.DropForeignKey(
                name: "FK_DeliveryOrders_WalletOwner_DeliveryId",
                table: "DeliveryOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Emails_WalletOwner_SenderId",
                table: "Emails");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_WalletOwner_InventoryId",
                table: "InventoryItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_WalletOwner_CashierId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_WalletOwner_DeliveryId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_WalletOwner_InventoryId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_WalletOwner_UserId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_WalletOwner_UserId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_WalletOwner_FromInventoryId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_WalletOwner_ToInventoryId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_WalletOwner_UserId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_UsedCoupons_WalletOwner_UserId",
                table: "UsedCoupons");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_WalletOwner_UserId",
                table: "Vehicles");

            migrationBuilder.DropForeignKey(
                name: "FK_WalletOwner_Governorates_GovernorateId",
                table: "WalletOwner");

            migrationBuilder.DropForeignKey(
                name: "FK_WalletOwner_Roles_RoleId",
                table: "WalletOwner");

            migrationBuilder.DropForeignKey(
                name: "FK_WalletOwner_WalletOwner_InventoryId",
                table: "WalletOwner");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Wallets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WalletOwner",
                table: "WalletOwner");

            migrationBuilder.DropIndex(
                name: "IX_WalletOwner_GovernorateId",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "ArName",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "GovernorateId",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "OwnerType",
                table: "WalletOwner");

            migrationBuilder.DropColumn(
                name: "WalletOwnerType",
                table: "WalletOwner");

            migrationBuilder.RenameTable(
                name: "WalletOwner",
                newName: "Users");

            migrationBuilder.RenameIndex(
                name: "IX_WalletOwner_RoleId",
                table: "Users",
                newName: "IX_Users_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_WalletOwner_InventoryId",
                table: "Users",
                newName: "IX_Users_InventoryId");

            migrationBuilder.AlterColumn<int>(
                name: "UserType",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "OTPrequired",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsSubbedToNews",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsLocked",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Inventorys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GovernorateId = table.Column<Guid>(type: "uuid", nullable: true),
                    ArName = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventorys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inventorys_Governorates_GovernorateId",
                        column: x => x.GovernorateId,
                        principalTable: "Governorates",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inventorys_GovernorateId",
                table: "Inventorys",
                column: "GovernorateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresss_Users_UserId",
                table: "Addresss",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Users_UserId",
                table: "Carts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DeliveryOrders_Users_DeliveryId",
                table: "DeliveryOrders",
                column: "DeliveryId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Emails_Users_SenderId",
                table: "Emails",
                column: "SenderId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_Inventorys_InventoryId",
                table: "InventoryItems",
                column: "InventoryId",
                principalTable: "Inventorys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Inventorys_InventoryId",
                table: "Orders",
                column: "InventoryId",
                principalTable: "Inventorys",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_CashierId",
                table: "Orders",
                column: "CashierId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_DeliveryId",
                table: "Orders",
                column: "DeliveryId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_UserId",
                table: "Orders",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Users_UserId",
                table: "Reviews",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Inventorys_FromInventoryId",
                table: "Transfers",
                column: "FromInventoryId",
                principalTable: "Inventorys",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Inventorys_ToInventoryId",
                table: "Transfers",
                column: "ToInventoryId",
                principalTable: "Inventorys",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Users_UserId",
                table: "Transfers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsedCoupons_Users_UserId",
                table: "UsedCoupons",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Inventorys_InventoryId",
                table: "Users",
                column: "InventoryId",
                principalTable: "Inventorys",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Users_UserId",
                table: "Vehicles",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
