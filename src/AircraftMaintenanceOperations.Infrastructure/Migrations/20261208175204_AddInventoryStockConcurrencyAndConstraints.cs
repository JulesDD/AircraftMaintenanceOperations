using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AircraftMaintenanceOperations.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryStockConcurrencyAndConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "InventoryStocks",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "InventoryLotStock",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddCheckConstraint(
                name: "CK_InventoryStocks_Quantity_NonNegative",
                table: "InventoryStocks",
                sql: "[Quantity] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_InventoryLotStock_Quantity_NonNegative",
                table: "InventoryLotStock",
                sql: "[Quantity] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_InventoryStocks_Quantity_NonNegative",
                table: "InventoryStocks");

            migrationBuilder.DropCheckConstraint(
                name: "CK_InventoryLotStock_Quantity_NonNegative",
                table: "InventoryLotStock");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "InventoryStocks");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "InventoryLotStock");
        }
    }
}
