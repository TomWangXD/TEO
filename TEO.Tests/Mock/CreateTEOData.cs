using Indium.Common.EFModels;
using System;
using System.Collections.Generic;

using TEO.EFModels;

namespace TEO.Tests.Mock;

internal static class CreateTEOData
{
    public static List<TEOForm> PopulateTEOs()
    {
        return new()
        {
            CreateTEO(1, new("12345678-abcd-1234-abcd-012345678910"), "TestComment"),
            CreateTEO(2),
            CreateTEO(3),
            CreateTEO(4),
            CreateTEO(5),
            CreateTEO(6),
            CreateTEO(7),
            CreateTEO(8),
            CreateTEO(9),
            CreateTEO(10)
        };
    }

    public static List<Approver> PopulateApprovers()
    {
        return new()
        {
            CreateApprover(1),
            CreateApprover(2),
            CreateApprover(3),
            CreateApprover(4),
            CreateApprover(5),
            CreateApprover(6),
            CreateApprover(7),
            CreateApprover(8),
            CreateApprover(9),
            CreateApprover(10)
        };
    }

    public static List<TEOUserVisibilityException > PopulateTEOUserVisibilityException()
    {
        return new()
        {
            CreateTEOUserVisibilityException(1),
            CreateTEOUserVisibilityException(2)
        };
    }


    public static TEOForm CreateTEO(int id, Guid? gkey = null, string? comments = null)
    {
        return new()
        {
            Id = id,
            Gkey = gkey ?? Guid.NewGuid(),
            TeoNumber = id,
            Comments = comments ?? "I am a comment",
            StartDate = DateTime.UtcNow,
        };
    }

    public static TEOForm CreateDuplicateUserTEO(int id, Guid? gkey = null, string? comments = null)
    {
        return new()
        {
            Id = id,
            Gkey = gkey ?? Guid.NewGuid(),
            TeoNumber = id,
            Comments = comments ?? "I am a comment",
            StartDate = DateTime.UtcNow,
            EngineeringApprover = 9,
            ProductionApprover = 10,
            QualityApprover = 9,
            RAndDApprover = 12,
        };
    }

    public static Approver CreateApprover(int id)
    {
        return new()
        {
            Id = id,
            EmployeeId = id,
            SiteId = id,
            ApprovalStep = $"Step#{id}",
            IsDeleted = false
        };
    }

    public static TEOUserVisibilityException CreateTEOUserVisibilityException(int id)
    {
            return new()
            {
                Id = id,
                UserAccount = $"User#1",
                SiteCode = $"Site#{id}"
            };     
    }


    public static CmEmployeeMaster CreateUserObject()
    {
        return new()
        {
            FullName = "Fake Fakerson",
            SamaccountName = "FFakerson",
            Id = 9,
            SiteId = 42,
            Email = "ffakerson@fakemail.com"
        };
    }

    public static CmEmployeeMaster CreateUserObject2()
    {
        return new()
        {
            FullName = "Not Realerson",
            SamaccountName = "NRealerson",
            Id = 10,
            SiteId = 42,
            Email = "nrealerson@fakemail.com"
        };
    }
    public static CmEmployeeMaster CreateUserObject3()
    {
        return new()
        {
            FullName = "Jimmy Nonames",
            SamaccountName = "JNonames",
            Id = 11,
            SiteId = 42,
            Email = "jnonames@fakemail.com"
        };
    }

    public static TEOForm CreateRejectedTEOWithApprovals(int id, List<Approval> approvals, Guid? gkey = null, string? comments = null)
    {
        return new()
        {
            Id = id,
            Gkey = gkey ?? Guid.NewGuid(),
            TeoNumber = id,
            Comments = comments ?? "I am a comment",
            StartDate = DateTime.UtcNow,
            EngineeringApprover = 9,
            ProductionApprover = 10,
            QualityApprover = 11,
            RAndDApprover = 12,
            Approvals = approvals,
            Status = "Rejected"


        };
    }
}
