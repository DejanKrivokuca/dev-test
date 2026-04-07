using Csla;
using Ignyte.MOTB.BusinessLayer.Settings;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.Extensions.Caching.Hybrid;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Ignyte.MOTB.Blazor.Server.Services.Caching;

/// <summary>
/// Caches application settings using HybridCache with stampede protection.
/// Eliminates repeated TSettings DB queries on every component render.
/// </summary>
public class SettingsCacheService : ISettingsCacheService
{
    private static readonly HybridCacheEntryOptions CacheOptions = new()
    {
        Expiration = CacheTTL.SettingsExpiration,
        LocalCacheExpiration = CacheTTL.SettingsLocalExpiration
    };

    private readonly HybridCache _cache;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SettingsCacheService> _logger;

    public SettingsCacheService(
        HybridCache cache,
        IServiceScopeFactory scopeFactory,
        ILogger<SettingsCacheService> logger)
    {
        _cache = cache;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CachedSetting>> GetSettingsAsync()
    {
        return await _cache.GetOrCreateAsync(
            CacheKeys.Settings,
            async ct =>
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var portal = scope.ServiceProvider.GetRequiredService<IDataPortal<SettingList>>();

                var queryObject = new SettingListQueryPageObject { Take = int.MaxValue };
                string jsonData = JsonConvert.SerializeObject(queryObject);
                var settingList = await portal.FetchAsync(jsonData, "");

                var result = settingList
                    .Select(s => new CachedSetting(s.Key, s.Value))
                    .ToArray();
                CacheTimestamps.Set(CacheKeys.Settings);
                CacheMetrics.Set(CacheKeys.Settings, result.Length,
                    JsonSerializer.SerializeToUtf8Bytes(result).Length);
                return result;
            },
            CacheOptions) ?? [];
    }

    public async Task InvalidateAsync(CancellationToken ct = default)
    {
        await _cache.RemoveAsync(CacheKeys.Settings, ct);
        CacheTimestamps.Clear(CacheKeys.Settings);
        CacheMetrics.Clear(CacheKeys.Settings);
        _logger.LogInformation("Settings cache invalidated");
    }
}
