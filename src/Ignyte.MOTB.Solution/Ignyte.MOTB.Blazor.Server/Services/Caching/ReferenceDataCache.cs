using Ignyte.MOTB.DataAccess.Caching;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;

namespace Ignyte.MOTB.Blazor.Server.Services.Caching;

/// <summary>
/// Bridges IReferenceDataCache (DataAccess interface) to ReferenceDataCacheService (HybridCache).
/// Registered as singleton — injected into DAL constructors.
/// </summary>
public class ReferenceDataCache : IReferenceDataCache
{
    private readonly ReferenceDataCacheService _cacheService;

    public ReferenceDataCache(ReferenceDataCacheService cacheService)
    {
        _cacheService = cacheService;
    }

    public async Task<Dictionary<Guid, string>> GetGameTypeNameLookupAsync()
        => await _cacheService.GetGameTypeNameLookupAsync();

    public async Task<Dictionary<string, OfficialTournamentToGameTypeLookupEntry>> GetOfficialTournamentToGameTypeLookupAsync()
        => await _cacheService.GetOfficialTournamentToGameTypeLookupAsync();
}
