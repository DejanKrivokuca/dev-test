using Ignyte.MOTB.Blazor.Server;
using Ignyte.MOTB.Blazor.Server.Components;
using Ignyte.MOTB.DataLayer.Authentication.Extensions;
using Ignyte.MOTB.DataLayer.Authentication.Services;
using Ignyte.Testplanr.Blazor;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

//Configure Authentication
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
});

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
    options.SignIn.RequireConfirmedAccount = true;
    options.User.RequireUniqueEmail = true;
}).AddDlgIdentityStores()
    .AddSignInManager()
    .AddDefaultTokenProviders();

//This must be called AFTER .AddIdentity so that the identity extensions don't overwrite the configuration of the cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/signout";
    options.AccessDeniedPath = "/accessdenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.Cookie.MaxAge = options.ExpireTimeSpan;
    options.SlidingExpiration = true;
    options.EventsType = typeof(CookieEvents);
});
builder.Services.AddTransient<CookieEvents>();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, DlgNoOpEmailSender<ApplicationUser>>();

builder.Services.Configure<PasswordHasherOptions>(options =>
{
    options.IterationCount = 250_000;
});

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
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Ignyte.MOTB.Blazor.Client._Imports).Assembly);

app.Run();
