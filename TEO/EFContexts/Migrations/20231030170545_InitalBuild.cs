using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class InitalBuild : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Approvers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    ApprovalStep = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approvers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TEOs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Gkey = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PreparedBy = table.Column<int>(type: "int", nullable: false),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    TeoNumber = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StopDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MachineId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Title = table.Column<byte[]>(type: "varbinary(1000)", maxLength: 1000, nullable: false),
                    OrderDescription = table.Column<byte[]>(type: "varbinary(1000)", maxLength: 1000, nullable: false),
                    EvaluationProtocol = table.Column<byte[]>(type: "varbinary(1000)", maxLength: 1000, nullable: false),
                    PassFailCriteria = table.Column<byte[]>(type: "varbinary(1000)", maxLength: 1000, nullable: false),
                    ResultantMaterialHandlingInstructions = table.Column<byte[]>(type: "varbinary(1000)", maxLength: 1000, nullable: false),
                    IPNRef = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    JobRef = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MRBNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RAndDSignatureNeeded = table.Column<bool>(type: "bit", nullable: false),
                    FinalDispositionNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TEOs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TEO_Approvals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TEOId = table.Column<int>(type: "int", nullable: false),
                    Approver = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Reaction = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReactionDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TEO_Approvals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TEO_Approvals_TEOs_TEOId",
                        column: x => x.TEOId,
                        principalTable: "TEOs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TEO_Attachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    FileExtension = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FileSizeLimit = table.Column<long>(type: "bigint", nullable: false),
                    TEOId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TEO_Attachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TEO_Attachments_TEOs_TEOId",
                        column: x => x.TEOId,
                        principalTable: "TEOs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TEO_Approvals_TEOId",
                table: "TEO_Approvals",
                column: "TEOId");

            migrationBuilder.CreateIndex(
                name: "IX_TEO_Attachments_TEOId",
                table: "TEO_Attachments",
                column: "TEOId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Approvers");

            migrationBuilder.DropTable(
                name: "TEO_Approvals");

            migrationBuilder.DropTable(
                name: "TEO_Attachments");

            migrationBuilder.DropTable(
                name: "TEOs");
        }
    }
}
