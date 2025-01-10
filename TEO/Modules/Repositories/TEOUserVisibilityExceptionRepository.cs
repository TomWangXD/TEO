using Indium.Common.Modules.Repositories;
using Indium.Infor.EFContexts;
using System.Linq.Expressions;

namespace TEO.Modules.Repositories
{
    public class TEOUserVisibilityExceptionRepository 
    {
        private readonly IDbContextFactory<TEOContext> contextFactory;

        public TEOUserVisibilityExceptionRepository(IDbContextFactory<TEOContext> _contextFactory)
        {
            contextFactory = _contextFactory;
        }

       
        public async Task<List<TEOUserVisibilityException>> GetSitesIdFromUserId(Expression<Func<TEOUserVisibilityException, bool>> selector)
        {
            TEOContext context = contextFactory.CreateDbContext();

            List<TEOUserVisibilityException> result = await context.TEOUserVisibilityExceptions
                    .Where(selector)
                    .ToListAsync();
            return result;
        }
        public async Task<List<TEOUserVisibilityException>> GetSitesCodeFromUserAccount(Expression<Func<TEOUserVisibilityException, bool>> selector)
        {
            TEOContext context = contextFactory.CreateDbContext();

            List<TEOUserVisibilityException> result = await context.TEOUserVisibilityExceptions
                    .Where(selector)
                    .ToListAsync();
            return result;
        }


    }
}



////