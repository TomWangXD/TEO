using Indium.Common.Modules.Repositories;
using NPOI.OpenXmlFormats.Dml;
using TEO.Modules.Repositories;

namespace TEO.Models
{
    public static class SiteTEOAccess
    {
        public const string BPD = "BPD";
        public const string RMD = "RMD";
        public const string ICD = "ICD";
        public const string ECD = "ECD";
        public const string MYP = "MYP";

        public static async Task<List<CmSiteMaster>> Get_BPD_RMD_ICD_SiteIds(SiteRepository siteRepository )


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

        public static async Task<List<CmSiteMaster>> Get_BPD_RMD_ICD_SiteIds(SiteRepository siteRepository)
        {
            return await siteRepository.GetListBy(x => x.SiteCode == BPD || x.SiteCode == RMD || x.SiteCode == ICD);
        }

        /// <summary>
        /// Determines TEO visibility on dashboard table.
        /// If the user is an Admin, allow them to view ALL the TEOS and return.
        /// Always display TEOs that the user created.
        /// If user is part of BPD, RMD, or ICD, allow them to view those TEOS.
        /// If the user is part of ECD, allow them to view those TEOS.
        /// If the user is part of MYP, allow them to view those TEOS.
        /// </summary>
        /// <param name="TEOS"></param>
        /// <param name="siteRepository"></param>
        /// <param name="user"></param>
        /// <param name="userSiteId"></param>
        /// <returns></returns>
        public static async Task<List<TEOFormExtended>> FilterSearchResultsBasedOnSite(List<TEOFormExtended>TEOS, SiteRepository siteRepository, TEO.Models.Extensions.User user, Indium.Common.Models.User commonUser) 
        {
            if (user.IsAdmin)
        {
                return TEOS;
            }

            List<int> BPD_RMD_ICD_Sites = (await Get_BPD_RMD_ICD_SiteIds(siteRepository)).Select(x => x.Id).ToList(); // Gets BPD, RMD, ICD Site Ids
            int ECD_SiteId = (await siteRepository.GetBy(x => x.SiteCode == ECD)?? new()).Id; // Gets ECD Site Id
            int MYP_SiteId = (await siteRepository.GetBy(x => x.SiteCode == MYP) ?? new()).Id; // Gets MYP Site Id

            //Get all forms submitted by user
            List<TEOFormExtended> AllowedTEOS = new();
            AllowedTEOS = TEOS.Where(x => x.CreatedById == commonUser.Employee?.Id).ToList();

            //If user is part of BPD, RMD, or ICD, allow them to view TEOS affiliated with these sites as well
            if(BPD_RMD_ICD_Sites.Any(x => x == user.UserSite))
            {
                List<TEOFormExtended> AllowedTEOSForSite = TEOS.Where(x => BPD_RMD_ICD_Sites.Contains(x.SiteId)).ToList();
                AllowedTEOS.AddRange(AllowedTEOSForSite);
            }
            //If user is part of ECD, allow them to view TEOS affiliated with this site as well
            if (ECD_SiteId == user.UserSite)
            {
                List<TEOFormExtended> AllowedTEOSForSite = TEOS.Where(x => x.SiteId.Equals(ECD_SiteId)).DistinctBy(x => x).ToList();
                AllowedTEOS.AddRange(AllowedTEOSForSite);
            }
            //If user is part of MYP, allow them to view TEOS affiliated with this site as well
            if (MYP_SiteId == user.UserSite)
            {
                List<TEOFormExtended> AllowedTEOSForSite = TEOS.Where(x => x.SiteId.Equals(MYP_SiteId)).DistinctBy(x => x).ToList();
                AllowedTEOS.AddRange(AllowedTEOSForSite);
            }
            return AllowedTEOS.Distinct().ToList();
        }
    }
}
