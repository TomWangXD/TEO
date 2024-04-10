using Indium.Common.Modules.Repositories;
using System.Data;
using System.Linq.Expressions;

namespace TEO.Modules.Repositories;

public class TEORepository : IRepository<TEOForm, Guid>
{
    private readonly IDbContextFactory<TEOContext> contextFactory;
    private readonly IConfiguration config;
    private readonly ExpireTeo expireTeo;

    public TEORepository(IDbContextFactory<TEOContext> _contextFactory, IConfiguration _config, ExpireTeo _expireTeo)
    {
        contextFactory = _contextFactory;
        config = _config;
        expireTeo = _expireTeo;
    }

    public async Task<TEOForm> Create(TEOForm document)
    {

        using TEOContext context = await contextFactory.CreateDbContextAsync();
        context.TEOs.Add(document);
        await context.SaveChangesAsync();

        return document;
    }

    public async Task Delete(Guid key)
    {
        using TEOContext context = await contextFactory.CreateDbContextAsync();
        TEOForm? result = await context.TEOs.FirstOrDefaultAsync(x => x.Gkey == key);
        if (result != null)
        {
            context.TEOs.Remove(result);
            await context.SaveChangesAsync();
        }
    }

    public async Task<TEOForm> Get(Guid key)
    {
        await expireTeo.CheckForClosed();
        using TEOContext context = await contextFactory.CreateDbContextAsync();
        TEOForm value = await context.TEOs.Where(x => x.Gkey == key)
            .Include(x => x.Attachments)
            .Include(x => x.Approvals)
            .FirstAsync();

        value.EngineeringApprover = value.Approvals.Where(x => x.Step == ApprovalSteps.ENGINEERING).Select(x => x.Approver).FirstOrDefault();
        value.ProductionApprover = value.Approvals.Where(x => x.Step == ApprovalSteps.PRODUCTION).Select(x => x.Approver).FirstOrDefault();
        value.QualityApprover = value.Approvals.Where(x => x.Step == ApprovalSteps.QUALITY).Select(x => x.Approver).FirstOrDefault();
        value.RAndDApprover = value.Approvals.Where(x => x.Step == ApprovalSteps.R_AND_D).Select(x => x.Approver).FirstOrDefault();

        return value;
    }

    public async Task<List<TEOForm>> GetAll()
    {
        await expireTeo.CheckForClosed();
        using TEOContext context = await contextFactory.CreateDbContextAsync();
        List<TEOForm> result = await context.TEOs.OrderBy(x => x.Id).ToListAsync();
        return result;
    }

    public async Task<TEOForm> GetBy(Expression<Func<TEOForm, bool>> selector)
    {
        await expireTeo.CheckForClosed();
        using TEOContext context = await contextFactory.CreateDbContextAsync();
        TEOForm result = await context.TEOs.Where(selector)
            .Include(x => x.Attachments)
            .Include(x => x.Approvals)
            .OrderBy(x => x.Id).FirstAsync();
        return result;
    }

    public async Task<List<TEOForm>> GetLimitedListBy(Expression<Func<TEOForm, bool>> selector, int take)
    {
        await expireTeo.CheckForClosed();
        using TEOContext context = await contextFactory.CreateDbContextAsync();
        List<TEOForm> result = await context.TEOs.Where(selector)
            .Include(x => x.Attachments)
            .Include(x => x.Approvals)
            .OrderBy(x => x.Id).Take(take).ToListAsync();
        return result;
    }

    public async Task<List<TEOForm>> GetListBy(Expression<Func<TEOForm, bool>> selector)
    {
        await expireTeo.CheckForClosed();
        using TEOContext context = await contextFactory.CreateDbContextAsync();
        List<TEOForm> result = await context.TEOs.Where(selector)
            .Include(x => x.Attachments)
            .Include(x => x.Approvals)
            .OrderBy(x => x.Id).ToListAsync();
        return result;
    }

    public async Task<TEOForm> Update(TEOForm document)
    {
        if (document.Id == 0)
        {
            return await Create(document);
        }
        else
        {
            using TEOContext context = await contextFactory.CreateDbContextAsync();
            //context.Entry(document).State = EntityState.Modified;
            context.Update(document);
            await context.SaveChangesAsync();

            return document;
        }
    }
    public async Task<List<TEOFormExtended>> GetAllTEOSExtended()
    {
        await expireTeo.CheckForClosed();
        using TEOContext context = await contextFactory.CreateDbContextAsync();
        List<TEOFormExtended> result = await context.TEOExtendeds.OrderByDescending(x => x.Id).ToListAsync();
        return result;
    }
    public async Task<int> GetNextTeoNum()
    {
        using TEOContext context = await contextFactory.CreateDbContextAsync();
        int nextNum = await context.TEOs.OrderByDescending(x => x.TeoNumber).Select(x => x.TeoNumber).FirstOrDefaultAsync() + 1;
        if (nextNum == 0) nextNum = int.Parse(config["TeoNumStart"] ?? "1126");
        return nextNum;
    }

    public async Task UpdateAttachments(Attachment attachment)
    {
        using TEOContext context = await contextFactory.CreateDbContextAsync();
        Attachment? record = await context.Attachments.FirstOrDefaultAsync(x => x.GKey == attachment.GKey);
        if (record is null)
        {
            context.Attachments.Add(attachment);
        }
        else
        {
            context.Entry(record).CurrentValues.SetValues(attachment);
        }
        await context.SaveChangesAsync();
    }
}
