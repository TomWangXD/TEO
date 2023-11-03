namespace TEO.Modules
{
    /// <summary>
    /// This class handles the Close and Expiration of TEOs
    /// </summary>
    public class ExpireTeo
    {
        private readonly IDbContextFactory<TEOContext> contextFactory;
        public ExpireTeo(IDbContextFactory<TEOContext> _contextFactory)
        {
            contextFactory = _contextFactory;
        }
        /// <summary>
        /// This is a really dirty method of checking if any TEOs need to be marked as expired. 
        /// </summary>
        /// <returns></returns>
        //We attempted through Elsa but for one small roadblock we were unable to obtain closing records through a controller and HTTP method. This method essentially is a a smoke and mirror method of making it look like it works.
        public async Task CheckForClosed()
        {
            DateTime now = DateTime.UtcNow;
            using TEOContext context = contextFactory.CreateDbContext();
            List<TEOForm> FormsToClose = context.TEOs.Where(x => x.Status == Statuses.ACTIVE && x.StartDate.AddDays(90) <= now).ToList();
            foreach (TEOForm form in FormsToClose)
            {
                form.Status = Statuses.EXPIRED;
            }
            await context.SaveChangesAsync();
        }
    }
}
