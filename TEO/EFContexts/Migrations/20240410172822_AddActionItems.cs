using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class AddActionItems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ActionItemId",
                table: "TEO_Approvals",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActionItemId",
                table: "TEO_Approvals");
        }
    }
}
