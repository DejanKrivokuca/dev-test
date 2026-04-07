using Csla.Configuration;

using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.Blazor.Server;
using Ignyte.MOTB.Blazor.Server.Components;
using Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users;
using Ignyte.MOTB.Blazor.Server.Configuration;
using Ignyte.MOTB.Blazor.Server.Hubs;
using Ignyte.MOTB.Blazor.Server.Middleware;
using Ignyte.MOTB.Blazor.Server.RenderModeElements;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.Blazor.Server.Services.Caching;
using Ignyte.MOTB.Blazor.Server.Services.ContactUs;
using Ignyte.MOTB.DataAccess.Caching;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataLayer.DataSync;
using Ignyte.MOTB.DataLayer.LogViewer;
using Ignyte.MOTB.DataLayer.Authentication.Extensions;
using Ignyte.MOTB.DataLayer.Extensions;
using Ignyte.MOTB.DataLayer.Scripts;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.SharedServices;
using Ignyte.Testplanr.Blazor;
using Ignyte.TournamentBracket.Blazor;

using iSolutions.TournamentBracket.Services;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;


using Stripe;


const string BlazorClientPolicy = "AllowAllOrigins";

var enableDatabaseSeeding = false;

var builder = WebApplication.CreateBuilder(args);

StripeConfiguration.ApiKey = builder.Configuration["Payment:Stripe:SecretKey"];

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddMemoryCache();

// HybridCache: L1 in-memory with future L2 Redis support, stampede protection built-in
builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new Microsoft.Extensions.Caching.Hybrid.HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(2)
    };
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

//Configure Authentication

builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();

builder.Services.AddTransient<RenderModeProvider>();
builder.Services.AddScoped<ActiveCircuitState>();
builder.Services.AddScoped(typeof(CircuitHandler), typeof(ActiveCircuitHandler));
builder.Services.AddScoped<TelerikNotificationService>();
builder.Services.AddScoped<SignupUrlService>();
builder.Services.AddScoped<BracketStateService>();
builder.Services.AddScoped<ISubscriptionOptionService, SubscriptionOptionService>();

builder.Services.TryAddScoped<IWebAssemblyHostEnvironment, ServerHostEnvironment>();

// CSLA requires AddHttpContextAccessor
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<OpenAiSettings>(builder.Configuration.GetSection(OpenAiSettings.SectionName));

// Register English/US fake data generator full service
builder.Services.AddHttpClient<OpenAIFakeDataGeneratorFullService>()
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        return new SocketsHttpHandler
        {
            // Allow multiple concurrent connections to OpenAI API to enable parallel Fantasy/Traditional execution
            // Without this, Task.WhenAll would be serialized by connection pool limits (default ~2 connections)
            MaxConnectionsPerServer = 10,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        };
    });


// Register English/US fake data generator lite service
builder.Services.AddHttpClient<OpenAIFakeDataGeneratorLiteService>()
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        return new SocketsHttpHandler
        {
            // Allow multiple concurrent connections to OpenAI API to enable parallel Fantasy/Traditional execution
            // Without this, Task.WhenAll would be serialized by connection pool limits (default ~2 connections)
            MaxConnectionsPerServer = 10,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        };
    });

// Register Serbian (latinica) fake data generator full service
builder.Services.AddHttpClient<OpenAISerbianFakeDataGeneratorFullService>()
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        return new SocketsHttpHandler
        {
            // Allow multiple concurrent connections to OpenAI API to enable parallel Fantasy/Traditional execution
            MaxConnectionsPerServer = 10,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        };
    });

// Register Serbian (latinica) fake data generator lite service
builder.Services.AddHttpClient<OpenAISerbianFakeDataGeneratorLiteService>()
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        return new SocketsHttpHandler
        {
            // Allow multiple concurrent connections to OpenAI API to enable parallel Fantasy/Traditional execution
            MaxConnectionsPerServer = 10,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        };
    });

// Register factory for service selection based on MOTBEnvironment
builder.Services.AddScoped<IFakeDataGeneratorServiceFactory, FakeDataGeneratorServiceFactory>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(BlazorClientPolicy,
        builder =>
        {
            builder
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// Add Localization services
builder.Services.AddLocalization();
builder.Services.AddScoped<LocalizationService>();

// Required by CSLA data portal controller. If using Kestrel:
builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.AllowSynchronousIO = true;
});

// Required by CSLA data portal controller. If using IIS:
builder.Services.Configure<IISServerOptions>(options =>
{
    options.AllowSynchronousIO = true;
});

// Add CSLA
builder.Services.AddCsla(o => o
    .AddAspNetCore()
    .AddServerSideBlazor(o => o.UseInMemoryApplicationContextManager = false)
    .Security(so => so.FlowSecurityPrincipalFromClient = false)
    .DataPortal(dpo => dpo
        .AddServerSideDataPortal()
        .ClientSideDataPortal(co => co
            .UseLocalProxy())));

//// Add CSLA
//builder.Services.AddCsla(o => o
//    .AddAspNetCore()
//    .AddServerSideBlazor(ssb => ssb.UseInMemoryApplicationContextManager = false));

// configure DAL
// for DLG
builder.Services.AddDLGDal();

// TournamentCollector EF Core DbContext (read-only, for data sync)
builder.Services.AddDbContext<TournamentCollectorDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TournamentCollector"))
           .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

// MOTBLog EF Core DbContext (read-only, for log viewer)
builder.Services.AddDbContext<MotbLogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LogConnection"))
           .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
});

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
}).AddDlgIdentityStores()
    .AddSignInManager()
    .AddDefaultTokenProviders();

//This must be called AFTER .AddIdentity so that the identity extensions don't overwrite the configuration of the cookie
var authCookieConfig = builder.Configuration.GetSection("AuthCookie");
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/accessdenied";
    options.ReturnUrlParameter = "ReturnUrl";
    // 30-min sliding inactivity timeout; CookieEvents.ValidatePrincipal enforces a 3-day absolute cap
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.EventsType = typeof(CookieEvents);

    // Cookie persistence: SessionOnly=true → browser deletes on close; false → persists for MaxAgeMinutes
    var sessionOnly = authCookieConfig.GetValue("SessionOnly", false);
    if (!sessionOnly)
    {
        var maxAgeMinutes = authCookieConfig.GetValue("MaxAgeMinutes", 1440);
        options.Cookie.MaxAge = TimeSpan.FromMinutes(maxAgeMinutes);
    }
});
builder.Services.AddTransient<CookieEvents>();

// Security stamp validation interval — checks DB only once per interval, not on every request
var stampIntervalMinutes = authCookieConfig.GetValue("SecurityStampIntervalMinutes", 15);
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(stampIntervalMinutes);
});

//builder.Services.AddSingleton<IEmailSender<ApplicationUser>, DlgNoOpEmailSender<ApplicationUser>>();
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<IContactUsService, ContactUsService>();
builder.Services.AddScoped<IMapService, MapService>();
builder.Services.AddScoped<IStripeService, StripeService>();
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// Cache services — backed by HybridCache for stampede protection
builder.Services.AddSingleton<ISettingsCacheService, SettingsCacheService>();
builder.Services.AddSingleton<ReferenceDataCacheService>();
builder.Services.AddSingleton<ICacheInvalidator, CacheInvalidator>();
builder.Services.AddSingleton<IReferenceDataCache, ReferenceDataCache>();


builder.Services.Configure<PasswordHasherOptions>(options =>
{
    options.IterationCount = 250_000;
});

builder.ConfigureSerilogLogging();

Csla.Configuration.ConfigurationManager.AppSettings["CslaLoggingEnabled"] = "true";

// Register the Telerik services.
builder.Services.AddTelerikBlazor();

// Add necessary services forSignalR
builder.Services.AddSignalR();

// Concurrency rate limiter for POST /login — protects against CPU saturation from PBKDF2 hashing
// Queued requests wait for a slot instead of getting an error (better UX)
var loginLimiterConfig = builder.Configuration.GetSection("LoginRateLimiter");
builder.Services.AddSingleton<System.Threading.RateLimiting.ConcurrencyLimiter>(_ =>
    new System.Threading.RateLimiting.ConcurrencyLimiter(
        new System.Threading.RateLimiting.ConcurrencyLimiterOptions
        {
            PermitLimit = loginLimiterConfig.GetValue("PermitLimit", 10),
            QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst,
            QueueLimit = loginLimiterConfig.GetValue("QueueLimit", 200)
        }));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.MapStaticAssets();

// Configure Request Localization
var supportedCultures = new[] { "en-US", "sr-Latn", "es-MX", "fr-CA" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

// Configure cookie provider to read cookie with name defined in Constants.Localization.CookieName
var cookieProvider = localizationOptions.RequestCultureProviders
    .OfType<CookieRequestCultureProvider>()
    .FirstOrDefault();

if (cookieProvider != null)
{
    cookieProvider.CookieName = Constants.Localization.CookieName; ;
}

app.UseRequestLocalization(localizationOptions);

// Rate limiter for POST /login — placed before auth/antiforgery to reject early
app.Use(async (context, next) =>
{
    if (context.Request.Method == HttpMethods.Post &&
        context.Request.Path.StartsWithSegments("/login", StringComparison.OrdinalIgnoreCase))
    {
        var limiter = context.RequestServices
            .GetRequiredService<System.Threading.RateLimiting.ConcurrencyLimiter>();

        try
        {
            using var lease = await limiter.AcquireAsync(permitCount: 1, context.RequestAborted);
            if (!lease.IsAcquired)
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.WriteAsync("""
                    <!DOCTYPE html>
                    <html><head>
                        <title>Please wait</title>
                        <meta http-equiv="refresh" content="3;url=/login" />
                        <style>body{font-family:sans-serif;display:flex;align-items:center;justify-content:center;height:100vh;margin:0;background:#f5f5f5}
                        .box{text-align:center;padding:2rem;background:#fff;border-radius:8px;box-shadow:0 2px 8px rgba(0,0,0,.1)}
                        h2{margin:0 0 .5rem;color:#333}p{color:#666;margin:0}</style>
                    </head><body><div class="box">
                        <h2>The server is busy</h2>
                        <p>Please wait, you will be redirected to the login page shortly...</p>
                    </div></body></html>
                    """);
                return;
            }

            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // Client disconnected while waiting in queue — nothing to do
        }
        return;
    }

    await next(context);
});

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.UseEmailConfirmation();

app.UseCsla();

app.UseCors(BlazorClientPolicy); // This must be used or failed to Fetch will be thrown

app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Ignyte.MOTB.Blazor.Client._Imports).Assembly);


if (enableDatabaseSeeding)
{
    //  Adding and verification user roles to database
    DatabaseUserRolesController.ForcePushRolesToDataBase(app.Logger);
    DatabaseTIdentityUsersController.ForcePushUsersToDataBase(app.Logger);
    DatabaseTGroupsController.ForcePushGroupsToDataBase(app.Logger);

    // Adding system tables seed data
    DatabaseTGameTypesController.ForcePushTGameTypesToDataBase(app.Logger);
    DatabaseTSportsController.ForcePushTSportsToDataBase(app.Logger);
    DatabaseTBracketSizesController.ForcePushTBracketSizesToDataBase(app.Logger);
    DatabaseTStripePlansController.ForcePushTStripePlansToDataBase(app.Logger);
    DatabaseTSettingsController.ForcePushTSettingsToDataBase(app.Logger);
}

app.MapHub<SocialGroupChatHub>(SocialGroupChatClient.HubURL);
app.MapHub<SocialGroupToTournamentChatHub>(SocialGroupToTournamentChatClient.HubURL);

// Warm up caches on startup — eliminates cold-start latency for first requests
await CacheWarmup.RunAsync(app.Services, app.Logger);

app.Run();
