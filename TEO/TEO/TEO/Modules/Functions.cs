using Indium.Common.DataTransferObjects;
using Indium.Common.EFContexts;
using Indium.Common.Modules;
using Indium.Form;
using Indium.Form.Models;
using Indium.Form.Modules;
using Indium.Infor.EFContexts;
using Indium.Infor.Modules;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;
using TEO.DataTransferObjects;
using TEO.EFContexts;
using TEO.EFModels;
using TEO.Models;


namespace TEO.Modules
{
    public class Functions
    {
        //[Inject]
        protected FormState _formstate { get; set; }
        //[Inject]
        protected IJSRuntime _jsRuntime { get; set; }
        [Inject]
        private NavigationManager _navigationManager { get; set; }
        [Inject]
        private IConfiguration _config { get; set; }
        private readonly ILogger _logger;
        [Inject]
        private IHttpContextAccessor httpContextAccessor { get; set; }
        private IDbContextFactory<DocumentContext> DocumentDBFactory { get; set; }
        private IDbContextFactory<CommonContext> CommonDBFactory { get; set; }
        private IDbContextFactory<IND_APPContext>? InforDBFactory { get; set; }
        private MudBlazor.ISnackbar _snackbar { get; set; }


        public Functions(FormState formstate, IJSRuntime jsRuntime, NavigationManager navigationManager, IConfiguration config, ILogger logger, IDbContextFactory<DocumentContext> documentDBFactory, IDbContextFactory<CommonContext> commonDBFactory, IDbContextFactory<IND_APPContext> inforDBFactory, MudBlazor.ISnackbar snackbar)
        {
            _formstate = formstate;
            _jsRuntime = jsRuntime;
            _navigationManager = navigationManager;
            _logger = logger;
            DocumentDBFactory = documentDBFactory;
            CommonDBFactory = commonDBFactory;
            InforDBFactory = inforDBFactory;
            _config = config;
            _snackbar = snackbar;
        }


    }
}
