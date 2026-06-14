using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HTQL_DU_LICH.Migrations
{
    /// <inheritdoc />
    public partial class AddUserprofile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cccd", table: "Users", type: "nvarchar(max)", nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "CccdBackImage", table: "Users", type: "nvarchar(max)", nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "CccdFrontImage", table: "Users", type: "nvarchar(max)", nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "Phone", table: "Users", type: "nvarchar(max)", nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "Cccd", table: "Users");
            migrationBuilder.DropColumn(name: "CccdBackImage", table: "Users");
            migrationBuilder.DropColumn(name: "CccdFrontImage", table: "Users");
            migrationBuilder.DropColumn(name: "Phone", table: "Users");
        }
    }
}