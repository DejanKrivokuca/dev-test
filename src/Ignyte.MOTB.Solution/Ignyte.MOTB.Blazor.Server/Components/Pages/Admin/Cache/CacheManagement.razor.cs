using Ignyte.MOTB.Blazor.Server.Services.Caching;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.SharedServices;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Ignyte.MOTB.Blazor.Server.Resources;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Cache;

public partial class CacheManagement : CustomComponentBase
{
    [Inject] private ISettingsCacheService SettingsCache { get; set; } = default!;
    [Inject] private ReferenceDataCacheService ReferenceDataCache { get; set; } = default!;
    [Inject] private ILogger<CacheManagement> Logger { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResources> L { get; set; } = default!;
    [Inject] private IOptions<HybridCacheOptions> HybridCacheConfig { get; set; } = default!;

    private bool _isLoading;
    private long _maxPayloadBytes;
    private int _maxKeyLength;

    protected override void OnInitialized()
    {
        var opts = HybridCacheConfig.Value;
        _maxPayloadBytes = opts.MaximumPayloadBytes;
        _maxKeyLength = opts.MaximumKeyLength;
    }

    private readonly List<CacheEntry> _cacheEntries =
    [
        new("Admin_CacheSettings", "Admin_CacheSettingsDesc",
            FormatTtl(CacheTTL.SettingsExpiration, CacheTTL.SettingsLocalExpiration),
            true, "settings", CacheKeys.Settings),

        new("Admin_CacheGameTypes", "Admin_CacheGameTypesDesc",
            FormatTtl(CacheTTL.GameTypesExpiration, CacheTTL.GameTypesLocalExpiration),
            false, "gameTypes", CacheKeys.GameTypeNameLookup),

        new("Admin_CacheOfficialTournament", "Admin_CacheOfficialTournamentDesc",
            FormatTtl(CacheTTL.OfficialTournamentExpiration, CacheTTL.OfficialTournamentLocalExpiration),
            true, "officialTournamentGameTypes", CacheKeys.OfficialTournamentToGameTypeLookup)
    ];

    private static string FormatTtl(TimeSpan expiration, TimeSpan localExpiration)
        => $"{(int)expiration.TotalMinutes} min (local {(int)localExpiration.TotalMinutes} min)";

    private async Task ResetCacheAsync(CacheEntry entry)
    {
        _isLoading = true;
        try
        {
            switch (entry.Key)
            {
                case "settings":
                    await SettingsCache.InvalidateAsync();
                    await SettingsCache.GetSettingsAsync();
                    break;
                case "gameTypes":
                    await ReferenceDataCache.InvalidateGameTypesAsync();
                    await ReferenceDataCache.GetGameTypeNameLookupAsync();
                    break;
                case "officialTournamentGameTypes":
                    await ReferenceDataCache.InvalidateOfficialTournamentGameTypesAsync();
                    await ReferenceDataCache.GetOfficialTournamentToGameTypeLookupAsync();
                    break;
            }

            Logger.LogInformation("Cache manually invalidated: {CacheKey} by admin", entry.Key);
            TNS.ShowSuccess(string.Format(L["Admin_CacheResetSuccess"].Value, L[entry.NameKey].Value),
                Ignyte.MOTB.RazorComponents.SharedClasses.NotificationTarget.Server);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to invalidate cache: {CacheKey}", entry.Key);
            TNS.ShowError(string.Format(L["Admin_CacheResetFailed"].Value, L[entry.NameKey].Value, ex.Message),
                Ignyte.MOTB.RazorComponents.SharedClasses.NotificationTarget.Server);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async Task ResetAllAsync()
    {
        _isLoading = true;
        try
        {
            await SettingsCache.InvalidateAsync();
            await ReferenceDataCache.InvalidateAllAsync();

            await SettingsCache.GetSettingsAsync();
            await ReferenceDataCache.GetGameTypeNameLookupAsync();
            await ReferenceDataCache.GetOfficialTournamentToGameTypeLookupAsync();

            Logger.LogInformation("All caches manually invalidated and refreshed by admin");
            TNS.ShowSuccess(L["Admin_CacheResetAllSuccess"].Value,
                Ignyte.MOTB.RazorComponents.SharedClasses.NotificationTarget.Server);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to invalidate all caches");
            TNS.ShowError(string.Format(L["Admin_CacheResetFailed"].Value, "All", ex.Message),
                Ignyte.MOTB.RazorComponents.SharedClasses.NotificationTarget.Server);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private record CacheEntry(string NameKey, string DescriptionKey, string TtlDisplay, bool IsAutoInvalidated, string Key, string CacheKey);
}
