using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class AddRichTextConversionFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EvaluationProtocolText",
                table: "TEOs",
                type: "nvarchar(max)",
                maxLength: 8000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderDescriptionText",
                table: "TEOs",
                type: "nvarchar(max)",
                maxLength: 8000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PassFailCriteriaText",
                table: "TEOs",
                type: "nvarchar(max)",
                maxLength: 8000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultantMaterialHandlingInstructionsText",
                table: "TEOs",
                type: "nvarchar(max)",
                maxLength: 8000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TitleText",
                table: "TEOs",
                type: "nvarchar(max)",
                maxLength: 8000,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EvaluationProtocolText",
                table: "TEOs");

            migrationBuilder.DropColumn(
                name: "OrderDescriptionText",
                table: "TEOs");

            migrationBuilder.DropColumn(
                name: "PassFailCriteriaText",
                table: "TEOs");

            migrationBuilder.DropColumn(
                name: "ResultantMaterialHandlingInstructionsText",
                table: "TEOs");

            migrationBuilder.DropColumn(
                name: "TitleText",
                table: "TEOs");
        }
    }
}
