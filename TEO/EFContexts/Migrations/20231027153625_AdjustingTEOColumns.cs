using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class AddingExpirationDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.RenameColumn(
                name: "EvalutationProtocol",
                table: "TEOs",
                newName: "EvaluationProtocol");

            migrationBuilder.AlterColumn<string>(
                name: "TeoNumber",
                table: "TEOs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<byte[]>(
                name: "NewResultantMaterialHandlingInstructions",
                table: "TEOs",
                type: "varbinary(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("UPDATE TEOs SET NewResultantMaterialHandlingInstructions = CAST(ResultantMaterialHandlingInstructions AS varbinary(1000))");

            migrationBuilder.DropColumn(
                name: "ResultantMaterialHandlingInstructions",
                table: "TEOs");

            migrationBuilder.RenameColumn(
                name: "NewResultantMaterialHandlingInstructions",
                table: "TEOs",
                newName: "ResultantMaterialHandlingInstructions");


            migrationBuilder.AddColumn<byte[]>(
                name: "NewPassFailCriteria",
                table: "TEOs",
                type: "varbinary(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");


            migrationBuilder.Sql("UPDATE TEOs SET NewPassFailCriteria = CAST(PassFailCriteria AS varbinary(1000))");
            
            
            migrationBuilder.DropColumn(
                name: "PassFailCriteria",
                table: "TEOs");

            migrationBuilder.RenameColumn(
                name: "NewPassFailCriteria",
                table: "TEOs",
                newName: "PassFailCriteria");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EvaluationProtocol",
                table: "TEOs",
                newName: "EvalutationProtocol");

            migrationBuilder.AlterColumn<int>(
                name: "TeoNumber",
                table: "TEOs",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");


            migrationBuilder.AddColumn<string>(
                name: "NewResultantMaterialHandlingInstructions",
                table: "TEOs",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("UPDATE TEOs SET NewResultantMaterialHandlingInstructions = CAST(ResultantMaterialHandlingInstructions AS nvarchar(1000))");

            migrationBuilder.DropColumn(
                name: "ResultantMaterialHandlingInstructions",
                table: "TEOs");

            migrationBuilder.RenameColumn(
                name: "NewResultantMaterialHandlingInstructions",
                table: "TEOs",
                newName: "ResultantMaterialHandlingInstructions");

            migrationBuilder.AddColumn<string>(
                       name: "NewPassFailCriteria",
                       table: "TEOs",
                       type: "nvarchar(1000)",
                       maxLength: 1000,
                       nullable: false,
                       defaultValue: "");

            migrationBuilder.Sql("UPDATE TEOs SET NewPassFailCriteria = CAST(PassFailCriteria AS nvarchar(1000))");

            migrationBuilder.DropColumn(
                name: "PassFailCriteria",
                table: "TEOs");

            migrationBuilder.RenameColumn(
                name: "NewPassFailCriteria",
                table: "TEOs",
                newName: "PassFailCriteria");

        }
    }
}
