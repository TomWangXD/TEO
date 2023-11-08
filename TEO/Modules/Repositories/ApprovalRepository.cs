using System.Linq.Expressions;
using Indium.Common.Modules.Repositories;

namespace TEO.Modules.Repositories;

public class ApprovalRepository : IRepository<Approval, int>
{
    private readonly IDbContextFactory<TEOContext> contextFactory;

    public ApprovalRepository(IDbContextFactory<TEOContext> _contextFactory)
    {
        contextFactory = _contextFactory;
    }

    public async Task<Approval> Create(Approval document)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        context.Approvals.Add(document);
        await context.SaveChangesAsync();

        return document;
    }

    public async Task Delete(int key)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        Approval? result = await context.Approvals.FirstOrDefaultAsync(x => x.Id == key);
        if (result != null)
        {
            context.Approvals.Remove(result);
            await context.SaveChangesAsync();
        }
    }

    public async Task<Approval> Get(int key)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        Approval value = await context.Approvals.Where(x => x.Id == key).FirstAsync();
        return value;
    }

    public async Task<List<Approval>> GetAll()
    {
        using TEOContext context = contextFactory.CreateDbContext();
        List<Approval> result = await context.Approvals
            .OrderBy(x => x.Step)
            .ToListAsync();
        return result;
    }

    public async Task<Approval> GetBy(Expression<Func<Approval, bool>> selector)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        Approval result = await context.Approvals
            .Where(selector)
            .OrderBy(x => x.Step)
            .FirstAsync();
        return result;
    }

    public async Task<List<Approval>> GetLimitedListBy(Expression<Func<Approval, bool>> selector, int take)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        List<Approval> result = await context.Approvals
            .Where(selector)
            .OrderBy(x => x.Step)
            .Take(take)
            .ToListAsync();
        return result;
    }

    public async Task<List<Approval>> GetListBy(Expression<Func<Approval, bool>> selector)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        List<Approval> result = await context.Approvals
            .Where(selector)
            .OrderBy(x => x.Step)
            .ToListAsync();
        return result;
    }

    public async Task<Approval> Update(Approval document)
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
    

    public async Task<List<Approval>> SaveNewApprovals(List<Approval> approvals)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        try
        {
            context.AddRange(approvals);
            await context.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            Console.Write(ex.ToString());
        }

        return approvals;
    }

    public async Task<List<Approval>>UpdateExistingApprovals(List<Approval> approvals)
    {
        using TEOContext context = contextFactory.CreateDbContext();
        context.UpdateRange(approvals);
        await context.SaveChangesAsync();

        return approvals;
    }
}
