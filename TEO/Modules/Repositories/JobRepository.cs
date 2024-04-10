using Indium.Common.Modules.Repositories;
using Indium.Infor.EFContexts;
using Indium.Infor.EFModels;
using System.Linq.Expressions;

namespace TEO.Modules.Repositories;

public class JobRepository : IReadOnlyRepository<JobMst, string>
{
    private readonly IDbContextFactory<IND_APPContext> contextFactory;

    public JobRepository(IDbContextFactory<IND_APPContext> _contextFactory)
    {
        contextFactory = _contextFactory;
    }

    public async Task<JobMst?> Get(string job)
    {
        using IND_APPContext context = contextFactory.CreateDbContext();
        JobMst? value = await context.JobMsts.Where(x => x.Job == job).FirstOrDefaultAsync();
        return value;
    }

    public Task<List<JobMst>> GetAll()
    {
        // There are too many records to be retrieving the entire list
        throw new NotImplementedException();
    }

    public async Task<JobMst?> GetBy(Expression<Func<JobMst, bool>> selector)
    {
        using IND_APPContext context = contextFactory.CreateDbContext();
        JobMst? result = await context.JobMsts.Where(selector).OrderBy(x => x.Job).FirstOrDefaultAsync();
        return result;
    }

    public async Task<List<JobMst>> GetLimitedListBy(Expression<Func<JobMst, bool>> selector, int take)
    {
        using IND_APPContext context = contextFactory.CreateDbContext();
        List<JobMst> result = await context.JobMsts.Where(selector).OrderBy(x => x.Job).Take(take).ToListAsync();
        return result;
    }

    public async Task<List<JobMst>> GetListBy(Expression<Func<JobMst, bool>> selector)
    {
        using IND_APPContext context = contextFactory.CreateDbContext();
        List<JobMst> result = await context.JobMsts.Where(selector).OrderBy(x => x.Job).ToListAsync();
        return result;
    }
}
