using Indium.Common.DataTransferObjects;
using Indium.Common.EFContexts;
using Indium.Common.Modules;
using Indium.Form.Models;
using Indium.Form.Modules;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.JSInterop;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TEO.DataTransferObjects;

namespace TEO.Modules
{
    public class Startup
    {
        private readonly IJSRuntime _jsRuntime;
        private readonly FormState _formstate;
        private readonly CommonContext _commonContext;
        private readonly IConfiguration _config;
        public readonly ILogger _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public Startup(IJSRuntime jsRuntime, FormState formstate, IConfiguration config, IHttpContextAccessor httpContextAccessor, CommonContext commonContext, ILogger<Startup> logger)
        {
            _jsRuntime = jsRuntime;
            _formstate = formstate;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _commonContext = commonContext;
        }

        public async Task<LoginModel> SetAdInfo(Task<AuthenticationState> authenticationState)
        {
            CommonDataLayer cl = new(_commonContext, _httpContextAccessor, _config, _logger);

            List<string> applicationGroups = await cl.getApplicationGroups();

            await authenticationState;

            string ADUser = authenticationState?.Result?.User?.Identity?.Name ?? string.Empty;
            string[] parts = ADUser.Split("\\");

            LoginModel lm = new();
            lm.AccountName = parts[1];

            try
            {
                Dictionary<string, string> userInfo = await cl.GetUserInfoFromAccountName(lm.AccountName);
                lm.DisplayName = userInfo["fullname"];
                lm.Email = userInfo["email"];
                //AppplicationGroups here can be re added to limit the number of groups pulled into LoginModel here. It limits it to 
                lm.Groups = ActiveDirectoryFunctions.GetGroups(lm.AccountName, "", _logger /*, applicationGroups*/);
                _formstate.Save("ADInfo", lm);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " " + ex.StackTrace);
            }

            return lm;
        }

        public async Task<string> PreLoad()
        {
            //Any data you need to preload can go here
            LoginModel? logindata = new LoginModel();
            logindata = (LoginModel)await _formstate.SelectAsync("ADInfo");


            return "Success";





        }


    }
}
