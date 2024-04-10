using Indium.Common.Modules.Repositories;
using System.Linq.Expressions;

namespace TEO.Modules.Repositories;

public class ApproverRepository : IRepository<Approver, int>
{
    private readonly IDbContextFactory<TEOContext> contextFactory;

    public ApproverRepository(IDbContextFactory<TEOContext> _contextFactory)
    {
        contextFactory = _contextFactory;
    }

    public async Task<Approver> Create(Approver document)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        context.Approvers.Add(document);
        await context.SaveChangesAsync();

        return document;
    }

    public async Task Delete(int key)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        Approver? result = await context.Approvers.FirstOrDefaultAsync(x => x.Id == key);
        if (result != null)
        {
            context.Approvers.Remove(result);
            await context.SaveChangesAsync();
        }
    }

    public async Task<Approver> Get(int key)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        Approver value = await context.Approvers.Where(x => x.Id == key).FirstAsync();
        return value;
    }

    public async Task<List<Approver>> GetAll()
    {
        using TEOContext context = contextFactory.CreateDbContext();
        List<Approver> result = await context.Approvers
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.ApprovalStep)
            .ToListAsync();
        return result;
    }

    public async Task<Approver> GetBy(Expression<Func<Approver, bool>> selector)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        Approver result = await context.Approvers
            .Where(x => !x.IsDeleted)
            .Where(selector)
            .OrderBy(x => x.ApprovalStep)
            .FirstAsync();
        return result;
    }

    public async Task<List<Approver>> GetLimitedListBy(Expression<Func<Approver, bool>> selector, int take)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        List<Approver> result = await context.Approvers
            .Where(x => !x.IsDeleted)
            .Where(selector)
            .OrderBy(x => x.ApprovalStep)
            .Take(take)
            .ToListAsync();
        return result;
    }

    public async Task<List<Approver>> GetListBy(Expression<Func<Approver, bool>> selector)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        List<Approver> result = await context.Approvers
            .Where(x => !x.IsDeleted)
            .Where(selector)
            .OrderBy(x => x.ApprovalStep)
            .ToListAsync();
        return result;
    }

    public List<Approver> GetListByNA(Expression<Func<Approver, bool>> selector)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        List<Approver> result = context.Approvers
            .Where(x => !x.IsDeleted)
            .Where(selector)
            .OrderBy(x => x.ApprovalStep)
            .ToList();
        return result;
    }

    public async Task<Approver> Update(Approver document)
    {
        if (document.Id == 0)
        {
            return await Create(document);
        }
        else
        {
            using TEOContext context = contextFactory.CreateDbContext();
            context.Entry(document).State = EntityState.Modified;
            await context.SaveChangesAsync();

            return document;
        }
    }

    public async Task<List<ApproverExtended>> GetAllExtended()
    {
        using TEOContext context = contextFactory.CreateDbContext();
        List<ApproverExtended> result = await context.ApproverExtendeds
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Site)
            .ThenBy(x => x.ApprovalStep)
            .ToListAsync();
        return result;
    }
}