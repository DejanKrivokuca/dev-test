using Ignyte.MOTB.DataAccess.Caching;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Services.Caching;

/// <summary>
/// Routes cache invalidation requests from CSLA BusinessLayer objects
/// to the appropriate cache services.
/// </summary>
public class CacheInvalidator : ICacheInvalidator
{
    private readonly ISettingsCacheService _settingsCache;
    private readonly ReferenceDataCacheService _referenceDataCache;

    public CacheInvalidator(ISettingsCacheService settingsCache, ReferenceDataCacheService referenceDataCache)
    {
        _settingsCache = settingsCache;
        _referenceDataCache = referenceDataCache;
    }

    public Task InvalidateSettingsAsync() => _settingsCache.InvalidateAsync();
    public Task InvalidateReferenceDataAsync() => _referenceDataCache.InvalidateAllAsync();
}
