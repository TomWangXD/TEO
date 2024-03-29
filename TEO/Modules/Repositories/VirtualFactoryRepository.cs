using Indium.Common.Modules.Repositories;
using Indium.Infor.EFContexts;
using Indium.Infor.EFModels;

namespace TEO.Modules.Repositories
{
    public class VirtualFactoryRepository
    {
        private readonly IDbContextFactory<IND_APPContext> inforContextFactory;

        public VirtualFactoryRepository(IDbContextFactory<IND_APPContext> _inforContextFactory)
        {
            inforContextFactory = _inforContextFactory;
        }


        //public async Task<List<string>> GetVirutalFactoriesFromSite(string siteCode)
        //{
        //    IND_APPContext context = inforContextFactory.CreateDbContext();

        //    //List<string> vfs = await context.IndVirtualFactoryMsts.Where(x => x.SiteRef.Equals(siteCode))
        //    //                                                      .Select(x => x.IndVirtualFactory)
        //    //                                                      .AsNoTracking()
        //    //                                                      .ToListAsync() ?? new();

        //    return vfs;
        //}
    }
}
