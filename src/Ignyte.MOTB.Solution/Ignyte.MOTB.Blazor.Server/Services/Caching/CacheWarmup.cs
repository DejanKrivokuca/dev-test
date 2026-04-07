using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Services.Caching;

/// <summary>
/// Pre-loads all caches on application startup to eliminate cold-start latency.
/// </summary>
public static class CacheWarmup
{
    public static async Task RunAsync(IServiceProvider services, ILogger logger)
    {
        try
        {
            var settings = services.GetRequiredService<ISettingsCacheService>();
            var refData = services.GetRequiredService<ReferenceDataCacheService>();

            await settings.GetSettingsAsync();
            await refData.GetGameTypeNameLookupAsync();
            await refData.GetOfficialTournamentToGameTypeLookupAsync();

            logger.LogInformation("Cache warmup complete: Settings, GameTypeNameLookup, OfficialTournamentToGameTypeLookup");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cache warmup failed — app will start with cold cache");
        }
    }
}
