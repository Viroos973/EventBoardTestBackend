using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventBoardTestBackend.Migrations
{
    /// <inheritdoc />
    public partial class Fix_Company_Manager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAproved",
                table: "CompanyManagers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAproved",
                table: "CompanyManagers");
        }
    }
}
