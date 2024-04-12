using Indium.Common.Modules.Repositories;
using Indium.Infor.EFContexts;
using Indium.Infor.EFModels;
using System.Linq.Expressions;

namespace TEO.Modules.Repositories;

public class IPNRepository : IReadOnlyRepository<ItemGlbl, string>
{
    private readonly IDbContextFactory<IND_APPContext> contextFactory;

    public IPNRepository(IDbContextFactory<IND_APPContext> _contextFactory)
    {
        contextFactory = _contextFactory;
    }

    public async Task<ItemGlbl?> Get(string item)
    {
        using IND_APPContext context = contextFactory.CreateDbContext();
        ItemGlbl? value = await context.ItemGlbls.Where(x => x.Item == item).FirstOrDefaultAsync();
        return value;
    }

    public Task<List<ItemGlbl>> GetAll()
    {
        // There are too many records to be retrieving the entire list
        throw new NotImplementedException();
    }

    public async Task<ItemGlbl?> GetBy(Expression<Func<ItemGlbl, bool>> selector)
    {
        using IND_APPContext context = contextFactory.CreateDbContext();
        ItemGlbl? result = await context.ItemGlbls.Where(selector).OrderBy(x => x.Item).FirstOrDefaultAsync();
        return result;
    }

    public async Task<List<ItemGlbl>> GetLimitedListBy(Expression<Func<ItemGlbl, bool>> selector, int take)
    {
        using IND_APPContext context = contextFactory.CreateDbContext();
        List<ItemGlbl> result = await context.ItemGlbls.Where(selector).OrderBy(x => x.Item).Take(take).ToListAsync();
        return result;
    }

    public async Task<List<ItemGlbl>> GetListBy(Expression<Func<ItemGlbl, bool>> selector)
    {
        using IND_APPContext context = contextFactory.CreateDbContext();
        List<ItemGlbl> result = await context.ItemGlbls.Where(selector).OrderBy(x => x.Item).ToListAsync();
        return result;
    }
}
