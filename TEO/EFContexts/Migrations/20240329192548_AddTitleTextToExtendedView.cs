using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class AddTitleTextToExtendedView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW [dbo].[TEOFormExtended]");

            migrationBuilder.Sql(@"CREATE VIEW[dbo].[TEOFormExtended] AS (
          SELECT
	          [TEOS].[Id]
              ,[TEOS].[Gkey]
              ,cb_emp.[FullName] as [CreatedBy]
              ,[TEOS].[CreatedBy] as [CreatedById]
              ,[CreatedDate]
              ,mb_emp.[FullName] as [ModifiedBy]
              ,[ModifiedDate]
              ,pb_emp.[FullName] as [PreparedBy]
              ,[TEOS].[PreparedBy] as [PreparedById]
              ,s.[SiteCode] as [Site]
              ,[TEOS].[SiteId]
              ,s.[SiteCode] + '-' + FORMAT([TEOS].[TeoNumber], '0000') as [TeoNumber]
              ,[StartDate]
              ,[ExpirationDate]
              ,[MachineId]
              ,[PassFailCriteria]
              ,[ResultantMaterialHandlingInstructions]
              ,[IPNRef]
              ,[JobRef]
              ,[MRBNumber]
              ,[Comments]
              ,[RAndDSignatureNeeded]
              ,[FinalDispositionNotes]
              ,[Status]
              ,[VirtualCells]
              ,[TitleText]
          FROM [TEO].[dbo].[TEOs]
          LEFT JOIN [Common].[dbo].[CmEmployeeMaster] as pb_emp
          ON pb_emp.Id = PreparedBy
            LEFT JOIN [Common].[dbo].[CmEmployeeMaster] as cb_emp
          ON cb_emp.Id = CreatedBy
            LEFT JOIN [Common].[dbo].[CmEmployeeMaster] as mb_emp
          ON mb_emp.Id = ModifiedBy
          LEFT JOIN [Common].[dbo].[CmSiteMaster] as s
          ON s.Id = [TEOS].SiteId
          )");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VirtualCells",
                table: "TEOs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
            migrationBuilder.Sql("DROP VIEW [dbo].[TEOFormExtended]");

            migrationBuilder.Sql(@"CREATE VIEW[dbo].[TEOFormExtended] AS (
              SELECT
	              [TEOS].[Id]
                  ,[TEOS].[Gkey]
                  ,cb_emp.[FullName] as [CreatedBy]
                  ,[TEOS].[CreatedBy] as [CreatedById]
                  ,[CreatedDate]
                  ,mb_emp.[FullName] as [ModifiedBy]
                  ,[ModifiedDate]
                  ,pb_emp.[FullName] as [PreparedBy]
                  ,[TEOS].[PreparedBy] as [PreparedById]
                  ,s.[SiteCode] as [Site]
                  ,[TEOS].[SiteId]
                  ,s.[SiteCode] + '-' + FORMAT([TEOS].[TeoNumber], '0000') as [TeoNumber]
                  ,[StartDate]
                  ,[ExpirationDate]
                  ,[MachineId]
                  ,[PassFailCriteria]
                  ,[ResultantMaterialHandlingInstructions]
                  ,[IPNRef]
                  ,[JobRef]
                  ,[MRBNumber]
                  ,[Comments]
                  ,[RAndDSignatureNeeded]
                  ,[FinalDispositionNotes]
                  ,[Status]
                  ,[VirtualCells]
              FROM [TEO].[dbo].[TEOs]
              LEFT JOIN [Common].[dbo].[CmEmployeeMaster] as pb_emp
              ON pb_emp.Id = PreparedBy
                LEFT JOIN [Common].[dbo].[CmEmployeeMaster] as cb_emp
              ON cb_emp.Id = CreatedBy
                LEFT JOIN [Common].[dbo].[CmEmployeeMaster] as mb_emp
              ON mb_emp.Id = ModifiedBy
              LEFT JOIN [Common].[dbo].[CmSiteMaster] as s
              ON s.Id = [TEOS].SiteId
          )");

        }
    }
}
