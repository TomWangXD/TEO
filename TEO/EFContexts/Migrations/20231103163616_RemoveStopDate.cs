using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class RemoveStopDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StopDate",
                table: "TEOs");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "StopDate",
                table: "TEOs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
