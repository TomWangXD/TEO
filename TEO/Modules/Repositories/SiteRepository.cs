using Indium.Common.Modules.Repositories;
using System.Linq.Expressions;

namespace TEO.Modules.Repositories;

public class SiteRepository : IReadOnlyRepository<CmSiteMaster, int>
{
    private readonly IDbContextFactory<CommonContext> contextFactory;

    public SiteRepository(IDbContextFactory<CommonContext> _contextFactory)
    {
        contextFactory = _contextFactory;
    }

    public async Task<CmSiteMaster?> Get(int key)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        CmSiteMaster? value = await context.CmSiteMasters.Where(x => x.Id == key).FirstOrDefaultAsync();
        return value;
    }
    public CmSiteMaster? GetNA(int key)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        CmSiteMaster? value = context.CmSiteMasters.Where(x => x.Id == key).FirstOrDefault();
        return value;
    }

    public async Task<List<CmSiteMaster>> GetAll()
    {
        using CommonContext context = contextFactory.CreateDbContext();
        List<CmSiteMaster> result = await context.CmSiteMasters.OrderBy(x => x.SiteCode).ToListAsync();
        return result;
    }

    public async Task<CmSiteMaster?> GetBy(Expression<Func<CmSiteMaster, bool>> selector)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        CmSiteMaster? result = await context.CmSiteMasters.Where(selector).OrderBy(x => x.SiteCode).FirstOrDefaultAsync();
        return result;
    }

    public async Task<List<CmSiteMaster>> GetLimitedListBy(Expression<Func<CmSiteMaster, bool>> selector, int take)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        List<CmSiteMaster> result = await context.CmSiteMasters.Where(selector).OrderBy(x => x.SiteCode).Take(take).ToListAsync();
        return result;
    }

    public async Task<List<CmSiteMaster>> GetListBy(Expression<Func<CmSiteMaster, bool>> selector)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        List<CmSiteMaster> result = await context.CmSiteMasters.Where(selector).OrderBy(x => x.SiteCode).ToListAsync();
        return result;
    }
}
