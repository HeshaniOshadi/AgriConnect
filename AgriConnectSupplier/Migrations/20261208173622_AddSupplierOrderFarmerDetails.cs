using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnectSupplier.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierOrderFarmerDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "DeliveryStatus",
                table: "SupplierOrders",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "FarmerId",
                table: "SupplierOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupplyRequestId",
                table: "SupplierOrders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierOrders_FarmerId",
                table: "SupplierOrders",
                column: "FarmerId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierOrders_SupplyRequestId",
                table: "SupplierOrders",
                column: "SupplyRequestId",
                unique: true,
                filter: "[SupplyRequestId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SupplierOrders_FarmerId",
                table: "SupplierOrders");

            migrationBuilder.DropIndex(
                name: "IX_SupplierOrders_SupplyRequestId",
                table: "SupplierOrders");

            migrationBuilder.DropColumn(
                name: "FarmerId",
                table: "SupplierOrders");

            migrationBuilder.DropColumn(
                name: "SupplyRequestId",
                table: "SupplierOrders");

            migrationBuilder.AlterColumn<string>(
                name: "DeliveryStatus",
                table: "SupplierOrders",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);
        }
    }
}
