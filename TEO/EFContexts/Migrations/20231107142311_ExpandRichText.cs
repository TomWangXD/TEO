using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class ExpandRichText : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<byte[]>(
                name: "Title",
                table: "TEOs",
                type: "varbinary(8000)",
                maxLength: 8000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ResultantMaterialHandlingInstructions",
                table: "TEOs",
                type: "varbinary(8000)",
                maxLength: 8000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<byte[]>(
                name: "PassFailCriteria",
                table: "TEOs",
                type: "varbinary(8000)",
                maxLength: 8000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<byte[]>(
                name: "OrderDescription",
                table: "TEOs",
                type: "varbinary(8000)",
                maxLength: 8000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<byte[]>(
                name: "EvaluationProtocol",
                table: "TEOs",
                type: "varbinary(8000)",
                maxLength: 8000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(1000)",
                oldMaxLength: 1000);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<byte[]>(
                name: "Title",
                table: "TEOs",
                type: "varbinary(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(8000)",
                oldMaxLength: 8000);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ResultantMaterialHandlingInstructions",
                table: "TEOs",
                type: "varbinary(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(8000)",
                oldMaxLength: 8000);

            migrationBuilder.AlterColumn<byte[]>(
                name: "PassFailCriteria",
                table: "TEOs",
                type: "varbinary(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(8000)",
                oldMaxLength: 8000);

            migrationBuilder.AlterColumn<byte[]>(
                name: "OrderDescription",
                table: "TEOs",
                type: "varbinary(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(8000)",
                oldMaxLength: 8000);

            migrationBuilder.AlterColumn<byte[]>(
                name: "EvaluationProtocol",
                table: "TEOs",
                type: "varbinary(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(8000)",
                oldMaxLength: 8000);
        }
    }
}
