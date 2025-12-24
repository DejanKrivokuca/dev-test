using Ignyte.MOTB.Blazor.Server.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Serilog;

namespace Ignyte.MOTB.Blazor.Server.Configuration;

internal static class SerilogConfiguration
{
    public static void ConfigureSerilogLogging(this WebApplicationBuilder builder)
    {
        var loggerConfiguration = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .Enrich.With(new UserIdEnricher(new HttpContextAccessor()));

        Log.Logger = loggerConfiguration.CreateLogger();

        builder.Host.UseSerilog(Log.Logger, dispose: true);
    }
}
