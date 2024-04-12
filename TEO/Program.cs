
using Indium.Common.Extensions;
using Indium.Common.Modules.ActionItems;
using Indium.Common.Modules.Auth;
using Indium.Infor.EFContexts;
using Microsoft.AspNetCore.Authorization;
using MudBlazor.Services;
using TEO.Modules;
using TEO.Workflow;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers(); //this may need to be changed back to AddControllersWithViews
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMudServices();
builder.Services.AddDevExpressBlazor();
builder.Services.AddScoped<TimeZoneService>();
builder.Services.AddScoped<IAuthorizationHandler, ActiveDirectoryAuthorizationHandler>();
builder.Services.AddScoped<IPermissionService, ActiveDirectoryPermissionService>();
builder.Services.AddScoped<User>();
builder.Services.AddScoped<SiteRepository>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<TEORepository>();
builder.Services.AddScoped<ApproverRepository>();
builder.Services.AddScoped<TEO.Models.Extensions.User>();
builder.Services.AddScoped<SiteRepository>();
builder.Services.AddScoped<ApproverRepository>();
builder.Services.AddScoped<ApprovalRepository>();
builder.Services.AddScoped<IPNRepository>();
builder.Services.AddScoped<JobRepository>();
builder.Services.AddScoped<TEORepository>();
builder.Services.AddScoped<TEOFormElsaLong>();
builder.Services.AddScoped<ExpireTeo>();
builder.Services.AddScoped<VirtualFactoryRepository>();
builder.Services.AddScoped<TEOStateMachine>();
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