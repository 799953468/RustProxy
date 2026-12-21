using MudBlazor;
using MudBlazor.Services;
using RustProxy.Server.Components;
using RustProxy.Server.Services;
using SqlSugar;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using RustProxy.Server.Security;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = true;
    config.SnackbarConfiguration.VisibleStateDuration = 2800;
});
var packageLimits = builder.Configuration.GetSection("PackageLimits").Get<RustProxy.Core.Package.PackageLimits>() ?? new();
packageLimits.Validate();
builder.Services.AddSingleton(packageLimits);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<AdministratorAccess>();
builder.Services.AddMemoryCache();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});
builder.Services.AddAuthentication(AdministratorAccess.SchemeName)
    .AddCookie(AdministratorAccess.SchemeName, options =>
    {
        options.LoginPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Events.OnValidatePrincipal = context =>
        {
            var access = context.HttpContext.RequestServices.GetRequiredService<AdministratorAccess>();
            if (context.Principal is null || !access.IsAuthorized(context.Principal))
            {
                context.RejectPrincipal();
            }

            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization(options => options.AddPolicy("Administrator", policy => policy.RequireAuthenticatedUser().RequireRole("Administrator")));
builder.Services.AddCascadingAuthenticationState();
using var storageLease = new PackageStorageLease(builder.Environment.ContentRootPath);
var databasePath = DatabaseStorage.Prepare(builder.Environment.ContentRootPath);
builder.Services.AddSingleton<ISqlSugarClient>(_ => new SqlSugarScope(new ConnectionConfig
{
    ConnectionString = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = databasePath }.ToString(),
    DbType = DbType.Sqlite,
    IsAutoCloseConnection = true
}));
builder.Services.AddHostedService<PackageMetadataInitializer>();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<AuthenticationStateProvider, AdministratorAuthenticationStateProvider>();
builder.Services.AddSingleton<PackageCatalog>();

var app = builder.Build();
app.Services.GetRequiredService<AdministratorAccess>().Initialize();
app.UseForwardedHeaders();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapControllers();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();

/// <summary>Application entry point exposed for integration testing.</summary>
public partial class Program
{
}
