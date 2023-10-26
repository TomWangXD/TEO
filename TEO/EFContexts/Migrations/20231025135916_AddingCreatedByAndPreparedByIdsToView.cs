using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TEO.EFContexts.Migrations
{
    public partial class AddingCreatedByAndPreparedByIdsToView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER VIEW[dbo].[TEOFormExtended] AS (
                SELECT TOP (1000) 
	                  [TEOS].[Id]
                      ,[TEOS].[Gkey]
                      ,cb_emp.[FullName] as [CreatedBy]
                      ,[CreatedDate]
                      ,mb_emp.[FullName] as [ModifiedBy]
                      ,[ModifiedDate]
                      ,pb_emp.[FullName] as [PreparedBy]
                      ,s.[SiteCode] as [Site]
                      ,[TEOS].[SiteId]
                      ,[TeoNumber]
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
