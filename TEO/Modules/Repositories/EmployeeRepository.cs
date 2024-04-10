using Indium.Common.Modules.Repositories;
using System.Linq.Expressions;

namespace TEO.Modules.Repositories;

public class EmployeeRepository : IReadOnlyRepository<CmEmployeeMaster, int>
{
    private readonly IDbContextFactory<CommonContext> contextFactory;

    public EmployeeRepository(IDbContextFactory<CommonContext> _contextFactory)
    {
        contextFactory = _contextFactory;
    }

    public async Task<CmEmployeeMaster?> Get(int key)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        CmEmployeeMaster? value = await context.CmEmployeeMasters
            .Where(x => x.Id == key)
            .Include(x => x.Dept)
            .AsNoTracking()
            .FirstOrDefaultAsync();
        return value;
    }

    public CmEmployeeMaster? GetNA(int key)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        CmEmployeeMaster? value = context.CmEmployeeMasters
            .Where(x => x.Id == key)
            .Include(x => x.Dept)
            .AsNoTracking()
            .FirstOrDefault();
        return value;
    }

    public async Task<List<CmEmployeeMaster>> GetAll()
    {
        using CommonContext context = contextFactory.CreateDbContext();
        List<CmEmployeeMaster> result = await context.CmEmployeeMasters.OrderBy(x => x.FullName).ToListAsync();
        return result;
    }

    public async Task<CmEmployeeMaster?> GetBy(Expression<Func<CmEmployeeMaster, bool>> selector)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        CmEmployeeMaster? result = await context.CmEmployeeMasters.Where(selector).OrderBy(x => x.FullName).FirstOrDefaultAsync();
        return result;
    }
    public CmEmployeeMaster? GetByNA(Expression<Func<CmEmployeeMaster, bool>> selector)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        CmEmployeeMaster? result = context.CmEmployeeMasters.Where(selector).OrderBy(x => x.FullName).FirstOrDefault();
        return result;
    }

    public async Task<List<CmEmployeeMaster>> GetLimitedListBy(Expression<Func<CmEmployeeMaster, bool>> selector, int take)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        List<CmEmployeeMaster> result = await context.CmEmployeeMasters.Where(selector).OrderBy(x => x.FullName).Take(take).ToListAsync();
        return result;
    }

    public async Task<List<CmEmployeeMaster>> GetListBy(Expression<Func<CmEmployeeMaster, bool>> selector)
    {
        using CommonContext context = contextFactory.CreateDbContext();
        List<CmEmployeeMaster> result = await context.CmEmployeeMasters.Where(selector).OrderBy(x => x.FullName).ToListAsync();
        return result;
    }
}
