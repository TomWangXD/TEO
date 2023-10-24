using Indium.Common.DataTransferObjects;
using Indium.Form.Models;
using Indium.Form.Modules;
using Microsoft.JSInterop;
using TEO.DataTransferObjects;
using TEO.Models;

namespace TEO.Modules
{
    public class CreateData
    {
        // Create methods in this class to return data (sample data, default data, static data, etc..) for usage around the application
        public async Task<List<NavItem>> GetMenu(string groups, IConfiguration _config)
        {
            List<NavItem> Menu = new List<NavItem>();


            NavItem Home = new NavItem();
            Home.NavigateUrl = _config["Menus:Home:NavigationURL"];
            Home.Text = _config["Menus:Home:Text"];
            Home.AccessGroups = _config["Menus:Home:AccessGroups"];
            //  Home.Text = _config.GetSection("Home")["Text"];
            //  Home.AccessGroups = _config.GetSection("Home")["AccessGroups"];
            Menu.Add(Home);

            NavItem Form = new NavItem();
            Form.NavigateUrl = _config["Menus:Form:NavigationURL"];
            Form.Text = _config["Menus:Form:Text"];
            Form.AccessGroups = _config["Menus:Form:AccessGroups"];
            //Form.NavigateUrl = _config.GetSection("Form")["NavigationURL"];
            //Form.Text = _config.GetSection("Form")["Text"];
            //Form.AccessGroups = _config.GetSection("Form")["AccessGroups"];
            Menu.Add(Form);


            return Menu;
        }




        public async Task<List<string>> GetMenuPermissions(string groups, FormState formstate, IConfiguration _config)
        {

            List<string> MenuPermissions = new List<string>();
            List<NavItem> Menu = await GetMenu(groups, _config);
            foreach (NavItem i in Menu)
            {
                if (i.NavigateUrl != null)
                {
                    string NavURL = (i.NavigateUrl.Contains('/') ? i.NavigateUrl : '/' + i.NavigateUrl);
                    string configsection = "MenuPermissions:" + i.NavigateUrl;
                    var section = _config[configsection];
                    string impersonationPermissions = section.ToString();
                    MenuPermissions.Add(NavURL + "<" + impersonationPermissions);
                }
            }


            return MenuPermissions;
        }

    }
}
