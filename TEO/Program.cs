using Indium.Common.Modules.Auth;
using Indium.Infor.EFContexts;
using Microsoft.AspNetCore.Authorization;
using MudBlazor.Services;
using TEO.Modules;
using TEO.Workflow;
using TEO.Extensions;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers(); //this may need to be changed back to AddControllersWithViews
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMudServices();
builder.Services.AddDevExpressBlazor();

builder.Services.AddScoped<IAuthorizationHandler, ActiveDirectoryAuthorizationHandler>();
builder.Services.AddScoped<IPermissionService, ActiveDirectoryPermissionService>();

builder.Services.AddScoped<ApprovalRepository>();
builder.Services.AddScoped<ApproverRepository>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<ExpireTeo>();
builder.Services.AddScoped<IPNRepository>();
builder.Services.AddScoped<JobRepository>();
builder.Services.AddScoped<SiteRepository>();
builder.Services.AddScoped<TEOFormElsaLong>();
builder.Services.AddScoped<TEORepository>();
builder.Services.AddScoped<TEOStateMachine>();
builder.Services.AddScoped<TimeZoneService>();
builder.Services.AddScoped<User>();
builder.Services.AddScoped<TEO.Models.Extensions.User>();
builder.Services.AddScoped<VirtualFactoryRepository>();
builder.Services.AddScoped<TEOUserVisibilityExceptionRepository>();


builder.Services.UseActionItems(builder.Configuration["APIs:ActionItems"]);
builder.Services.UseDraftManager(builder.Configuration["APIs:DraftManager"]);


builder.Services.AddAuthorization(options =>
{
    // Turn the menu permissions into authorzation policies.
    var menuPermissions = builder.Configuration.GetSection("MenuPermissions").GetChildren();

    foreach (var menuPermission in menuPermissions)
    {
        options.AddPolicy(menuPermission.Key, policy => policy.RequireAuthenticatedUser().Requirements.Add(new ActiveDirectoryUserOrGroupRequirement(menuPermission.Key)));
    }
    string[] TEOUserRole = builder.Configuration["MenuPermissions:User"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("IsUser", policy => policy.RequireAuthenticatedUser().RequireRole(TEOUserRole));
    string[] TEOAdminRole = builder.Configuration["MenuPermissions:Admin"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("IsAdmin", policy => policy.RequireAuthenticatedUser().RequireRole(TEOAdminRole));

    // Turn the TEO Users in Sites into authorzation users in sites policies.
    var TEOSitesUsers = builder.Configuration.GetSection("TEOSitesUsers").GetChildren();

    foreach (var TEOSitesUser in TEOSitesUsers)
    {
        options.AddPolicy(TEOSitesUser.Key, policy => policy.RequireAuthenticatedUser().Requirements.Add(new ActiveDirectoryUserOrGroupRequirement(TEOSitesUser.Key)));
    }
    string[] TEO_APO_Users = builder.Configuration["TEOSitesUsers:APO_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_APO_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_APO_Users));
    string[] TEO_MYP_Users = builder.Configuration["TEOSitesUsers:MYP_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_MYP_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_MYP_Users));
    string[] TEO_ECD_Users = builder.Configuration["TEOSitesUsers:ECD_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_ECD_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_ECD_Users));
    string[] TEO_RMD_Users = builder.Configuration["TEOSitesUsers:RMD_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_RMD_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_RMD_Users));
    string[] TEO_BPD_Users = builder.Configuration["TEOSitesUsers:BPD_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_BPD_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_BPD_Users));
    string[] TEO_ICS_Users = builder.Configuration["TEOSitesUsers:ICS_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_ICS_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_ICS_Users));
    string[] TEO_UKO_Users = builder.Configuration["TEOSitesUsers:UKO_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_UKO_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_UKO_Users));
    string[] TEO_CCK_Users = builder.Configuration["TEOSitesUsers:CCK_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_CCK_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_CCK_Users));
    string[] TEO_TTC_Users = builder.Configuration["TEOSitesUsers:TTC_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_TTC_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_TTC_Users));
    string[] TEO_SMD_Users = builder.Configuration["TEOSitesUsers:SMD_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_SMD_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_SMD_Users));
    string[] TEO_HQ_Users = builder.Configuration["TEOSitesUsers:HQ_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_HQ_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_HQ_Users));
    string[] TEO_CMD_Users = builder.Configuration["TEOSitesUsers:CMD_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_CMD_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_CMD_Users));
    string[] TEO_INDIA_Users = builder.Configuration["TEOSitesUsers:INDIA_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_INDIA_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_INDIA_Users));
    string[] TEO_ICD_Users = builder.Configuration["TEOSitesUsers:ICD_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_ICD_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_ICD_Users));
    string[] TEO_Admin_Users = builder.Configuration["TEOSitesUsers:Admin_USERS"].Split(",").Select(x => x.Trim()).ToArray();
    options.AddPolicy("TEO_Admin_POLICY", policy => policy.RequireAuthenticatedUser().RequireRole(TEO_Admin_Users));

});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddEventLog();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

builder.Services.Configure<DevExpress.Blazor.Configuration.GlobalOptions>(options =>
{
    options.BootstrapVersion = DevExpress.Blazor.BootstrapVersion.v5;
});



builder.Services.AddDbContextFactory<CommonContext>(options =>
{
    string? _connectionstring = builder.Configuration.GetConnectionString("common");
    if (_connectionstring is not null)
    {
        options.UseSqlServer(_connectionstring);
    }

    options.EnableSensitiveDataLogging(false);
}, ServiceLifetime.Transient);


builder.Services.AddDbContextFactory<TEOContext>(options =>
{
    string? _connectionstring = builder.Configuration.GetConnectionString("app");
    if (_connectionstring is not null)
    {
        options.UseSqlServer(_connectionstring);
    }

    options.EnableSensitiveDataLogging(false);
}, ServiceLifetime.Transient);

builder.Services.AddDbContextFactory<IND_APPContext>(options =>
{
    string? _connectionstring = builder.Configuration.GetConnectionString("syteline");
    if (_connectionstring is not null)
    {
        options.UseSqlServer(_connectionstring);
    };

    options.EnableSensitiveDataLogging(false);
}, ServiceLifetime.Transient);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Local"))
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
builder.WebHost.UseWebRoot("wwwroot");
builder.WebHost.UseStaticWebAssets();
app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();
//app.MapControllers();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();