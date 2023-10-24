
namespace TEO.Models.Extensions
{
    public partial class User
    {
        public User(IDbContextFactory<CommonContext> CommonDBFactory)
        {
            _CommonDBFactory = CommonDBFactory;
        }

        public IDbContextFactory<CommonContext> _CommonDBFactory;
        public int UserSite { get; set; }


        public async Task<int?> GetUserSite(Indium.Common.Models.User user)
        {
            CommonContext commonContext = _CommonDBFactory.CreateDbContext();
            //Is user is developer or admin, bypass site check and allow navigation
            if (await user.HasPermissions("IsAdmin"))
            {
                return 0;
            }
            if (user.Employee is not null)
            {
                return await commonContext.CmEmployeeMasters.Where(x => x.SamaccountName == user.Employee.SamaccountName && x.ActiveForDisplay == true).Select(x => x.SiteId).FirstOrDefaultAsync();
            }
            return null;
        }
    }
}
