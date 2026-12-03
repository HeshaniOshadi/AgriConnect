using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnectOfficer.Migrations
{
    /// <inheritdoc />
    public partial class AddOfficerPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Officers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Officers");
        }
    }
}
