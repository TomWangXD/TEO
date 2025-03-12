using Indium.Common.EFModels;
using System;
using System.Collections.Generic;
using TEO.IndiumFormSubs.Models;
namespace TEO.Tests.Mock;

internal static class CreateCommonData
{
    public static List<CmSiteDepartmentMaster> PopulateDepartments()
    {
        return new()
        {
            CreateSiteDept(1, 1, 1),
            CreateSiteDept(2, 1, 2),
            CreateSiteDept(3, 1, 3),
            CreateSiteDept(4, 2, 4),
            CreateSiteDept(5, 2, 5),
            CreateSiteDept(6, 3, 1),
            CreateSiteDept(7, 3, 4),
            CreateSiteDept(8, 3, 6),
            CreateSiteDept(9, 4, 1),
            CreateSiteDept(10, 4, 1)
        };
    }
    public static List<CmDepartmentMaster> PopulateRealDepartments()
    {
        return new()
        {
            CreateDept(1, 1, 1),
            CreateDept(2, 1, 2),
            CreateDept(3, 1, 3),
            CreateDept(4, 2, 4),
            CreateDept(5, 2, 5),
            CreateDept(6, 3, 1),
            CreateDept(7, 3, 4),
            CreateDept(8, 3, 6),
            CreateDept(9, 4, 1),
            CreateDept(10, 4, 1)
        };
    }

    public static List<CmSiteMaster> PopulateSites()
    {
        return new()
        {
            CreateSite(1),
            CreateSite(2),
            CreateSite(3),
            CreateSite(4),
            CreateSite(5),
            CreateSite(6)
        };
    }

    public static CmEmployeeMaster PopulateEmployeeObject()
    {
        return new()
        {
            FullName = "Employee Name",
            SamaccountName = "approver",
        };
    }

    public static FileAttachment PopulateAttachmentObject(int id)
    {
        return new()
        {
            Id = id,
            Gkey = Guid.NewGuid(),
            FileName = $"File #{id}",
            Path = "C:\\",
            FileType = "application/pdf",
            FileExtension = ".pdf",
            DocumentId = 1,
        };
    }

    private static CmSiteMaster CreateSite(int id)
    {
        return new()
        {
            Id = id,
            Gkey = Guid.NewGuid(),
            SiteCode = $"SITE{id}",
            SiteName = $"Site #{id}",
            TimeZone = "UTC",
            UtcOffsetMinutes = 0,
            IsActive = true
        };
    }

    private static CmDepartmentMaster CreateDept(int recordId, int siteId, int deptId)
    {
        return new()
        {
            Id = recordId,
            Gkey = Guid.NewGuid(),
            DeptCode = deptId.ToString(),
            DisplayName = $"SITE{siteId} - {deptId}00",
            ActiveForDisplay = true
        };
    }

    private static CmSiteDepartmentMaster CreateSiteDept(int recordId, int siteId, int deptId)
    {
        return new()
        {
            Id = recordId,
            Gkey = Guid.NewGuid(),
            SiteId = siteId,
            DepartmentId = deptId,
            DisplayName = $"SITE{siteId} - {deptId}00",
            ActiveForDisplay = true
        };
    }
}
