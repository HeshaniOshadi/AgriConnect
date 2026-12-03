using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnectSupplier.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Suppliers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Suppliers");
        }
    }
}
