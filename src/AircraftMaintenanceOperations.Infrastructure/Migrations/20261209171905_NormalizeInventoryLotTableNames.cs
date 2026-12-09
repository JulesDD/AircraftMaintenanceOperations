using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AircraftMaintenanceOperations.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeInventoryLotTableNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryLot_InventoryParts_InventoryPartId",
                table: "InventoryLot");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryLotStock_InventoryLocations_InventoryLocationId",
                table: "InventoryLotStock");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryLotStock_InventoryLot_InventoryLotId",
                table: "InventoryLotStock");

            migrationBuilder.DropForeignKey(
                name: "FK_InventorySerialNumbers_InventoryLot_InventoryLotId",
                table: "InventorySerialNumbers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InventoryLotStock",
                table: "InventoryLotStock");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InventoryLot",
                table: "InventoryLot");

            migrationBuilder.RenameTable(
                name: "InventoryLotStock",
                newName: "InventoryLotStocks");

            migrationBuilder.RenameTable(
                name: "InventoryLot",
                newName: "InventoryLots");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryLotStock_InventoryLotId_InventoryLocationId_Condition",
                table: "InventoryLotStocks",
                newName: "IX_InventoryLotStocks_InventoryLotId_InventoryLocationId_Condition");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryLotStock_InventoryLocationId",
                table: "InventoryLotStocks",
                newName: "IX_InventoryLotStocks_InventoryLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryLot_InventoryPartId_Manufacturer_LotNumber",
                table: "InventoryLots",
                newName: "IX_InventoryLots_InventoryPartId_Manufacturer_LotNumber");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InventoryLotStocks",
                table: "InventoryLotStocks",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InventoryLots",
                table: "InventoryLots",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryLots_InventoryParts_InventoryPartId",
                table: "InventoryLots",
                column: "InventoryPartId",
                principalTable: "InventoryParts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryLotStocks_InventoryLocations_InventoryLocationId",
                table: "InventoryLotStocks",
                column: "InventoryLocationId",
                principalTable: "InventoryLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryLotStocks_InventoryLots_InventoryLotId",
                table: "InventoryLotStocks",
                column: "InventoryLotId",
                principalTable: "InventoryLots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventorySerialNumbers_InventoryLots_InventoryLotId",
                table: "InventorySerialNumbers",
                column: "InventoryLotId",
                principalTable: "InventoryLots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryLots_InventoryParts_InventoryPartId",
                table: "InventoryLots");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryLotStocks_InventoryLocations_InventoryLocationId",
                table: "InventoryLotStocks");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryLotStocks_InventoryLots_InventoryLotId",
                table: "InventoryLotStocks");

            migrationBuilder.DropForeignKey(
                name: "FK_InventorySerialNumbers_InventoryLots_InventoryLotId",
                table: "InventorySerialNumbers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InventoryLotStocks",
                table: "InventoryLotStocks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InventoryLots",
                table: "InventoryLots");

            migrationBuilder.RenameTable(
                name: "InventoryLotStocks",
                newName: "InventoryLotStock");

            migrationBuilder.RenameTable(
                name: "InventoryLots",
                newName: "InventoryLot");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryLotStocks_InventoryLotId_InventoryLocationId_Condition",
                table: "InventoryLotStock",
                newName: "IX_InventoryLotStock_InventoryLotId_InventoryLocationId_Condition");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryLotStocks_InventoryLocationId",
                table: "InventoryLotStock",
                newName: "IX_InventoryLotStock_InventoryLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryLots_InventoryPartId_Manufacturer_LotNumber",
                table: "InventoryLot",
                newName: "IX_InventoryLot_InventoryPartId_Manufacturer_LotNumber");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InventoryLotStock",
                table: "InventoryLotStock",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InventoryLot",
                table: "InventoryLot",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryLot_InventoryParts_InventoryPartId",
                table: "InventoryLot",
                column: "InventoryPartId",
                principalTable: "InventoryParts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryLotStock_InventoryLocations_InventoryLocationId",
                table: "InventoryLotStock",
                column: "InventoryLocationId",
                principalTable: "InventoryLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryLotStock_InventoryLot_InventoryLotId",
                table: "InventoryLotStock",
                column: "InventoryLotId",
                principalTable: "InventoryLot",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventorySerialNumbers_InventoryLot_InventoryLotId",
                table: "InventorySerialNumbers",
                column: "InventoryLotId",
                principalTable: "InventoryLot",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
