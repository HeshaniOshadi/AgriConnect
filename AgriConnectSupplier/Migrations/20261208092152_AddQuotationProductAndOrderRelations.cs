using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnectSupplier.Migrations
{
    /// <inheritdoc />
    public partial class AddQuotationProductAndOrderRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SupplyProductId",
                table: "SupplierQuotations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierQuotations_SupplyProductId",
                table: "SupplierQuotations",
                column: "SupplyProductId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierOrders_QuotationId",
                table: "SupplierOrders",
                column: "QuotationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierOrders_SupplierQuotations_QuotationId",
                table: "SupplierOrders",
                column: "QuotationId",
                principalTable: "SupplierQuotations",
                principalColumn: "QuotationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierQuotations_SupplyProducts_SupplyProductId",
                table: "SupplierQuotations",
                column: "SupplyProductId",
                principalTable: "SupplyProducts",
                principalColumn: "SupplyProductId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupplierOrders_SupplierQuotations_QuotationId",
                table: "SupplierOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplierQuotations_SupplyProducts_SupplyProductId",
                table: "SupplierQuotations");

            migrationBuilder.DropIndex(
                name: "IX_SupplierQuotations_SupplyProductId",
                table: "SupplierQuotations");

            migrationBuilder.DropIndex(
                name: "IX_SupplierOrders_QuotationId",
                table: "SupplierOrders");

            migrationBuilder.DropColumn(
                name: "SupplyProductId",
                table: "SupplierQuotations");
        }
    }
}
