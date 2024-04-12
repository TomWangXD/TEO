using Indium.Infor.EFModels;
using System;
using System.Collections.Generic;

namespace TEO.Tests.Mock;

internal static class CreateInforData
{
    public static List<JobMst> PopulateJobs()
    {
        return new()
        {
            CreateJob(1, true),
            CreateJob(2, true),
            CreateJob(3, true),
            CreateJob(4, true),
            CreateJob(5, true),
            CreateJob(6, false),
            CreateJob(7, false),
            CreateJob(8, false),
            CreateJob(9, false),
            CreateJob(10, false)
        };
    }

    public static List<ItemGlbl> PopulateItems()
    {
        return new()
        {
            CreateItem(1, true),
            CreateItem(2, true),
            CreateItem(3, true),
            CreateItem(4, true),
            CreateItem(5, true),
            CreateItem(6, false),
            CreateItem(7, false),
            CreateItem(8, false),
            CreateItem(9, false),
            CreateItem(10, false)
        };
    }

    private static JobMst CreateJob(int id, bool siteToggle)
    {
        return new()
        {
            Job = $"J{id}",
            SiteRef = siteToggle ? "BPD" : "ECD",
            Type = "J",
            Suffix = 0,
            JobDate = DateTime.UtcNow
        };
    }

    private static ItemGlbl CreateItem(int id, bool unitsToggle)
    {
        return new()
        {
            Item = $"PASTE-{id}",
            Description = "This is a description",
            UM = unitsToggle ? "GM" : "K"
        };
    }
}
