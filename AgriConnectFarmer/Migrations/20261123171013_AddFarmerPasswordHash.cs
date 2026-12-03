using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnectFarmer.Migrations
{
    /// <inheritdoc />
    public partial class AddFarmerPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Farmers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Farmers");
        }
    }
}
