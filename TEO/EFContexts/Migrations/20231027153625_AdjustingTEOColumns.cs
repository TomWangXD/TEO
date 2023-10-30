using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class AddingExpirationDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "TEOs");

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

            migrationBuilder.AlterColumn<byte[]>(
                name: "ResultantMaterialHandlingInstructions",
                table: "TEOs",
                type: "varbinary(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<byte[]>(
                name: "PassFailCriteria",
                table: "TEOs",
                type: "varbinary(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);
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

            migrationBuilder.AlterColumn<string>(
                name: "ResultantMaterialHandlingInstructions",
                table: "TEOs",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<string>(
                name: "PassFailCriteria",
                table: "TEOs",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "TEOs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
