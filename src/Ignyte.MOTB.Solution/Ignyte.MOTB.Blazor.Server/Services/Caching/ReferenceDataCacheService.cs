using System.Text.Json;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataLayer;
using Microsoft.Extensions.Caching.Hybrid;

namespace Ignyte.MOTB.Blazor.Server.Services.Caching;

/// <summary>
/// Caches reference/lookup tables that change only on admin operations.
/// Uses HybridCache for stampede protection and future Redis L2 support.
/// </summary>
public class ReferenceDataCacheService
{
    private static readonly HybridCacheEntryOptions GameTypeCacheOptions = new()
    {
        Expiration = CacheTTL.GameTypesExpiration,
        LocalCacheExpiration = CacheTTL.GameTypesLocalExpiration
    };

    private static readonly HybridCacheEntryOptions OfficialTournamentCacheOptions = new()
    {
        Expiration = CacheTTL.OfficialTournamentExpiration,
        LocalCacheExpiration = CacheTTL.OfficialTournamentLocalExpiration
    };

    private readonly HybridCache _cache;
    private readonly ILogger<ReferenceDataCacheService> _logger;

    public ReferenceDataCacheService(HybridCache cache, ILogger<ReferenceDataCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<Dictionary<Guid, string>> GetGameTypeNameLookupAsync(CancellationToken ct = default)
    {
        return await _cache.GetOrCreateAsync(
            CacheKeys.GameTypeNameLookup,
            _ =>
            {
                var dict = TGameTypeBase.SelectAll()
                    .Where(gt => gt.Key.HasValue)
                    .ToDictionary(gt => gt.Key!.Value, gt => gt.Name ?? string.Empty);
                CacheTimestamps.Set(CacheKeys.GameTypeNameLookup);
                CacheMetrics.Set(CacheKeys.GameTypeNameLookup, dict.Count,
                    JsonSerializer.SerializeToUtf8Bytes(dict).Length);
                return new ValueTask<Dictionary<Guid, string>>(dict);
            },
            GameTypeCacheOptions,
            cancellationToken: ct) ?? new();
    }

    public async Task<Dictionary<string, OfficialTournamentToGameTypeLookupEntry>> GetOfficialTournamentToGameTypeLookupAsync(CancellationToken ct = default)
    {
        return await _cache.GetOrCreateAsync(
            CacheKeys.OfficialTournamentToGameTypeLookup,
            _ =>
            {
                // (TGameTypeKey, TTournamentKey) is unique per DB constraint
                // UQ_TOfficialTournamentToGameType_TTournamentKeyTGameTypeKey
                var dict = TOfficialTournamentToGameTypeBase.SelectAll()
                    .ToDictionary(
                        t => $"{t.TGameTypeKey}|{t.TTournamentKey}",
                        t => new OfficialTournamentToGameTypeLookupEntry(t.Key ?? Guid.Empty, t.Prizepool ?? 0m));
                CacheTimestamps.Set(CacheKeys.OfficialTournamentToGameTypeLookup);
                CacheMetrics.Set(CacheKeys.OfficialTournamentToGameTypeLookup, dict.Count,
                    JsonSerializer.SerializeToUtf8Bytes(dict).Length);
                return new ValueTask<Dictionary<string, OfficialTournamentToGameTypeLookupEntry>>(dict);
            },
            OfficialTournamentCacheOptions,
            cancellationToken: ct) ?? new();
    }

    public async Task InvalidateGameTypesAsync(CancellationToken ct = default)
    {
        await _cache.RemoveAsync(CacheKeys.GameTypeNameLookup, ct);
        CacheTimestamps.Clear(CacheKeys.GameTypeNameLookup);
        CacheMetrics.Clear(CacheKeys.GameTypeNameLookup);
        _logger.LogInformation("GameTypeNameLookup cache invalidated");
    }

    public async Task InvalidateOfficialTournamentGameTypesAsync(CancellationToken ct = default)
    {
        await _cache.RemoveAsync(CacheKeys.OfficialTournamentToGameTypeLookup, ct);
        CacheTimestamps.Clear(CacheKeys.OfficialTournamentToGameTypeLookup);
        CacheMetrics.Clear(CacheKeys.OfficialTournamentToGameTypeLookup);
        _logger.LogInformation("OfficialTournamentToGameTypeLookup cache invalidated");
    }

    public async Task InvalidateAllAsync(CancellationToken ct = default)
    {
        await InvalidateGameTypesAsync(ct);
        await InvalidateOfficialTournamentGameTypesAsync(ct);
    }
}
