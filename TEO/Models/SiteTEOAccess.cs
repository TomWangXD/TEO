namespace TEO.Models;

public static class SiteTEOAccess
{
    public const string APO = "APO";
    public const string BPD = "BPD";
    public const string RMD = "RMD";
    public const string ICS = "ICS";
    public const string ICD = "ICD";
    public const string ECD = "ECD";
    public const string MYP = "MYP";

    public static List<string> GetAllAvailableSites()
    {
        return new List<string>()
        {
            APO,
            BPD,
            RMD,
            ICS,
            ICD,
            ECD,
            MYP
        };
    }

    public static IQueryable<TEOFormExtended> FilterUserSiteData(this IQueryable<TEOFormExtended> source, CmEmployeeMaster user, string siteCode, IConfiguration config, bool isTEOUserVisibilityExceptionUsers)
    {
        //if (IsUserSpecial(user, config))      // To check if current user is a special user in the appsettings    
        if (isTEOUserVisibilityExceptionUsers)  // To check if current user is a special user in the table TEOUserVisibilityExceptions   
        {
            List<string> sites = new() { BPD, RMD, ECD, ICD };
            return source.Where(x => x.CreatedById == user.Id || sites.Contains(x.Site));
        }

        switch (siteCode)
        {
            case BPD:
            case RMD:
            case ICD:
                // If user is part of BPD, RMD, or ICD, allow them to view all three
                List<string> sites = new() { BPD, RMD, ICD };
                return source.Where(x => x.CreatedById == user.Id || sites.Contains(x.Site));
            default:
                // By default only let them see their own site
                return source.Where(x => x.CreatedById == user.Id || x.Site == siteCode);
        }
    }

    public static IQueryable<TEOFormExtended> FilterUserSiteDataByADGroup(this IQueryable<TEOFormExtended> source, int? userId, List<string> siteCodeList)
    {
        if (!siteCodeList.Contains("TEOAdmin"))
        {
            return source.Where(x => x.CreatedById == userId || siteCodeList.Contains(x.Site));
        }
        return source;
    }

    public static bool IsUserSpecial(CmEmployeeMaster user, IConfiguration config)
    {
        string specialUsers = config["SpecialUsers"] ?? string.Empty;
        if (!string.IsNullOrEmpty(specialUsers) && !string.IsNullOrEmpty(user.SamaccountName))
        {
            List<string> specialUserNames = specialUsers.Split(',').Select(userName => userName.Trim()).ToList();
            if (specialUserNames.Contains(user.SamaccountName))
            {
                return true;
            }
        }
        return false;
    }
}
