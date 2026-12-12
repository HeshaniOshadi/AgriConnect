using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnectSupplier.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueSupplierQuotation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SupplierQuotations_SupplierId",
                table: "SupplierQuotations");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierQuotations_SupplierId_SupplyRequestId",
                table: "SupplierQuotations",
                columns: new[] { "SupplierId", "SupplyRequestId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SupplierQuotations_SupplierId_SupplyRequestId",
                table: "SupplierQuotations");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierQuotations_SupplierId",
                table: "SupplierQuotations",
                column: "SupplierId");
        }
    }
}
