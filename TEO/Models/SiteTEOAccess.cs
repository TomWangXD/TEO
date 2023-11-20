namespace TEO.Models;

public static class SiteTEOAccess
{
    public const string BPD = "BPD";
    public const string RMD = "RMD";
    public const string ICD = "ICD";
    public const string ECD = "ECD";
    public const string MYP = "MYP";

    public static List<string> GetAllAvailableSites()
    {
        return new List<string>()
        {
            BPD,
            RMD,
            ICD,
            ECD,
            MYP
        };
    }

    public static IQueryable<TEOFormExtended> FilterUserSiteData(this IQueryable<TEOFormExtended> source, int userId, string siteCode)
    {
        switch (siteCode)
        {
            case "BPD":
            case "RMD":
            case "ICD":
                // If user is part of BPD, RMD, or ICD, allow them to view all three
                List<string> sites = new() { "BPD", "RMD", "ICD" };
                return source.Where(x => x.CreatedById == userId || sites.Contains(x.Site));
            default:
                // By default only let them see their own site
                return source.Where(x => x.CreatedById == userId || x.Site == siteCode);
        }
    }
}
