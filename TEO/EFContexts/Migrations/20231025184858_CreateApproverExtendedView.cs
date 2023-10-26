using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class CreateApproverExtendedView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE VIEW [dbo].[ApproverExtended] AS (
                SELECT TOP (1000)
	            [TEO].[Id]
                ,emp.[FullName] AS [Employee]
	            ,[TEO].[EmployeeId]
                ,s.[SiteCode] AS [Site]
	            ,[TEO].[SiteId] 
                ,[TEO].[ApprovalStep]
                ,[TEO].[IsDeleted]
            FROM [TEO].[dbo].[Approvers] as TEO
            LEFT JOIN [Common].[dbo].[CmEmployeeMaster] AS emp
            ON emp.Id = [TEO].[EmployeeId]
            LEFT JOIN [Common].[dbo].[CmSiteMaster] AS s
            ON s.Id = [TEO].[SiteId]
            ORDER BY s.[SiteCode] ASC
            )");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW [dbo].[ApproverExtended]");
        }
    }
}
