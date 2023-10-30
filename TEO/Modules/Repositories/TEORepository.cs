using System.Linq.Expressions;
using Indium.Common.Modules.Repositories;

namespace TEO.Modules.Repositories;

public class TEORepository : IRepository<TEOForm, Guid>
{
	private readonly IDbContextFactory<TEOContext> contextFactory;

	public TEORepository(IDbContextFactory<TEOContext> _contextFactory)
	{
		contextFactory = _contextFactory;
	}

	public async Task<TEOForm> Create(TEOForm document)
	{
		using TEOContext context = contextFactory.CreateDbContext();
		context.TEOs.Add(document);
		await context.SaveChangesAsync();

		return document;
	}

	public async Task Delete(Guid key)
	{
		using TEOContext context = contextFactory.CreateDbContext();
		TEOForm? result = await context.TEOs.FirstOrDefaultAsync(x => x.Gkey == key);
		if (result != null)
		{
			context.TEOs.Remove(result);
			await context.SaveChangesAsync();
		}
	}

	public async Task<TEOForm> Get(Guid key)
	{
		using TEOContext context = contextFactory.CreateDbContext();
		TEOForm value = await context.TEOs.Where(x => x.Gkey == key)
			.Include(x => x.Attachments)
			.Include(x => x.Approvals)
			.FirstAsync();
		return value;
	}

	public async Task<List<TEOForm>> GetAll()
	{
		using TEOContext context = contextFactory.CreateDbContext();
		List<TEOForm> result = await context.TEOs.OrderBy(x => x.Id).ToListAsync();
		return result;
	}

	public async Task<TEOForm> GetBy(Expression<Func<TEOForm, bool>> selector)
	{
		using TEOContext context = contextFactory.CreateDbContext();
		TEOForm result = await context.TEOs.Where(selector)
			.Include(x => x.Attachments)
			.Include(x => x.Approvals)
			.OrderBy(x => x.Id).FirstAsync();
		return result;
	}

	public async Task<List<TEOForm>> GetLimitedListBy(Expression<Func<TEOForm, bool>> selector, int take)
	{
		using TEOContext context = contextFactory.CreateDbContext();
		List<TEOForm> result = await context.TEOs.Where(selector)
			.Include(x => x.Attachments)
			.Include(x => x.Approvals)
			.OrderBy(x => x.Id).Take(take).ToListAsync();
		return result;
	}

	public async Task<List<TEOForm>> GetListBy(Expression<Func<TEOForm, bool>> selector)
	{
		using TEOContext context = contextFactory.CreateDbContext();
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
			using TEOContext context = contextFactory.CreateDbContext();
			//context.Entry(document).State = EntityState.Modified;
		    context.Update(document);
			await context.SaveChangesAsync();

			return document;
		}
	}
	public async Task<List<TEOFormExtended>> GetAllTEOSExtended()
	{
        using TEOContext context = contextFactory.CreateDbContext();
        List<TEOFormExtended> result = await context.TEOExtendeds.OrderBy(x => x.Id).ToListAsync();
        return result;
    }

}
