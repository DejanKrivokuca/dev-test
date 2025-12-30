using Csla.Configuration;

using Ignyte.MOTB.Blazor.Client;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedServices;

using iSolutions.TournamentBracket.Services;

using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddTransient<RenderModeProvider>();
builder.Services.AddScoped<ActiveCircuitState>();

builder.Services.AddScoped<TelerikNotificationService>();
builder.Services.AddScoped<BracketStateService>();

builder.Services.AddScoped<ISubscriptionOptionService, SubscriptionOptionService>();

builder.Services.AddMemoryCache();

var basUrl = builder.Configuration.Get<ClientAppSettings>()?.BaseURL;
var dataPortalUrl = builder.Configuration.Get<ClientAppSettings>()?.DataPortalURL;

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(basUrl ?? string.Empty) });

builder.Services.AddCsla(o => o
    .AddBlazorWebAssembly(o => o.SyncContextWithServer = true)
    .Security(o => o.FlowSecurityPrincipalFromClient = false)
    .DataPortal(o =>
    {
        o.ClientSideDataPortal(o =>
        {
            o.UseHttpProxy(o =>
            {
                o.DataPortalUrl = dataPortalUrl;
                o.UseTextSerialization = false;
            });
        });
    }));

//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

//builder.Services.AddCsla(o => o
//    .AddBlazorWebAssembly(o => o.SyncContextWithServer = true)
//    .Security(o => o.FlowSecurityPrincipalFromClient = false)
//    .DataPortal(o => o.ClientSideDataPortal(o => o
//        .UseHttpProxy(o => o.DataPortalUrl = "/api/DataPortal"))));

var host = builder.Build();

var logger = host.Services.GetRequiredService<ILoggerFactory>()
    .CreateLogger<Program>();

logger.LogInformation("------------------------ Logged after the app is built in the Program file.");

await host.RunAsync();


