namespace TEO.Modules
{
    public class CloseTeo
    {
        private readonly IDbContextFactory<TEOContext> contextFactory;
        public CloseTeo(IDbContextFactory<TEOContext> _contextFactory)
        {
            contextFactory = _contextFactory;
        }
        /// <summary>
        /// This is a really dirty method of checking if any TEOs need to be closed. We attemtped through elsa but for one small roadblock we were unable to obtain closing records through a controller and http method
        /// </summary>
        /// <returns></returns>
        public async Task CheckForClosed()
        {
            DateTime now = DateTime.UtcNow;
            using TEOContext context = contextFactory.CreateDbContext();
            List<TEOForm> FormsToClose = context.TEOs.Where(x => x.Status == Statuses.ACTIVE && x.StartDate.AddDays(90) <= now).ToList();
            foreach (TEOForm form in FormsToClose)
            {
                form.Status = Statuses.CLOSED;
            }
            await context.SaveChangesAsync();
        }
    }
}
