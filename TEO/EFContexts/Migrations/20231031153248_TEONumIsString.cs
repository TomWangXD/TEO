using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class TEONumIsString : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TeoNumber",
                table: "TEOs",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.Sql(@"ALTER VIEW[dbo].[TEOFormExtended] AS (
SELECT TOP (1000) 
	  [TEOS].[Id]
      ,[TEOS].[Gkey]
      ,cb_emp.[FullName] AS [CreatedBy]
      ,[TEOS].[CreatedBy] AS [CreatedById]
      ,[CreatedDate]
      ,mb_emp.[FullName] AS [ModifiedBy]
      ,[ModifiedDate]
      ,pb_emp.[FullName] AS [PreparedBy]
      ,[TEOS].[PreparedBy] AS [PreparedById]
      ,s.[SiteCode] AS [Site]
      ,[TEOS].[SiteId]
      ,[TeoNumber]
      ,DATEADD(DAY, 90, [StartDate]) AS [ExperationDate]
      ,[StartDate]
      ,[StopDate]
      ,[MachineId]
      ,[PassFailCriteria]
      ,[ResultantMaterialHandlingInstructions]
      ,[IPNRef]
      ,[JobRef]
      ,[MRBNumber]
      ,[Comments]
      ,[RAndDSignatureNeeded]
      ,[FinalDispositionNotes]
  FROM [TEO].[dbo].[TEOs]
  LEFT JOIN [Common].[dbo].[CmEmployeeMaster] AS pb_emp
  ON pb_emp.Id = PreparedBy
    LEFT JOIN [Common].[dbo].[CmEmployeeMaster] AS cb_emp
  ON cb_emp.Id = CreatedBy
    LEFT JOIN [Common].[dbo].[CmEmployeeMaster] AS mb_emp
  ON mb_emp.Id = ModifiedBy
  LEFT JOIN [Common].[dbo].[CmSiteMaster] AS s
  ON s.Id = [TEOS].SiteId

  )");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TeoNumber",
                table: "TEOs",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.Sql(@"ALTER VIEW[dbo].[TEOFormExtended] AS (
SELECT TOP (1000) 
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
      ,[TeoNumber]
      ,DATEADD(day, 90, [StartDate]) AS [ExperationDate]
      ,[StartDate]
      ,[StopDate]
      ,[MachineId]
      ,[PassFailCriteria]
      ,[ResultantMaterialHandlingInstructions]
      ,[IPNRef]
      ,[JobRef]
      ,[MRBNumber]
      ,[Comments]
      ,[RAndDSignatureNeeded]
      ,[FinalDispositionNotes]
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
