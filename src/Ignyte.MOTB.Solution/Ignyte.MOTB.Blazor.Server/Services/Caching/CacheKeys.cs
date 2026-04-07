namespace Ignyte.MOTB.Blazor.Server.Services.Caching;

/// <summary>
/// Centralized cache key constants. Prefix convention: {category}:{entity}
/// </summary>
public static class CacheKeys
{
    public const string Settings = "ref:Settings";
    public const string GameTypeNameLookup = "ref:GameTypeNameLookup";
    public const string OfficialTournamentToGameTypeLookup = "ref:OfficialTournamentToGameTypeLookup";
}

/// <summary>
/// Tracks when each cache entry was last refreshed from the database.
/// Thread-safe singleton — updated by cache service factory callbacks.
/// </summary>
public static class CacheTimestamps
{
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, DateTime> _timestamps = new();

    public static void Set(string cacheKey) => _timestamps[cacheKey] = DateTime.Now;

    public static void Clear(string cacheKey) => _timestamps.TryRemove(cacheKey, out _);

    public static DateTime? Get(string cacheKey) => _timestamps.TryGetValue(cacheKey, out var ts) ? ts : null;
}

/// <summary>
/// Tracks occupancy metrics for each cache entry — populated at cache refresh time.
/// Thread-safe singleton, same lifecycle as CacheTimestamps.
/// </summary>
public static class CacheMetrics
{
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, CacheOccupancy> _metrics = new();

    public static void Set(string cacheKey, int entryCount, long byteSize)
        => _metrics[cacheKey] = new CacheOccupancy(entryCount, byteSize, DateTime.Now);

    public static void Clear(string cacheKey) => _metrics.TryRemove(cacheKey, out _);

    public static CacheOccupancy? Get(string cacheKey)
        => _metrics.TryGetValue(cacheKey, out var m) ? m : null;

    public static long TotalBytes => _metrics.Values.Sum(m => m.ByteSize);
    public static int TotalEntries => _metrics.Values.Sum(m => m.EntryCount);
}

public readonly record struct CacheOccupancy(int EntryCount, long ByteSize, DateTime MeasuredAt)
{
    public string FormattedSize => ByteSize switch
    {
        < 1024 => $"{ByteSize} B",
        < 1048576 => $"{ByteSize / 1024.0:F1} KB",
        _ => $"{ByteSize / 1048576.0:F2} MB"
    };
}

/// <summary>
/// Centralized cache TTL constants. Single source of truth for expiration values
/// used by cache services and displayed on the Admin Cache Management page.
/// </summary>
public static class CacheTTL
{
    // All reference data is admin-managed — no TTL needed.
    // Invalidated explicitly via Admin Cache Management or auto-invalidation on CRUD.
    private static readonly TimeSpan NoExpiry = TimeSpan.FromDays(365);

    // Settings
    public static readonly TimeSpan SettingsExpiration = NoExpiry;
    public static readonly TimeSpan SettingsLocalExpiration = NoExpiry;

    // Game Types
    public static readonly TimeSpan GameTypesExpiration = NoExpiry;
    public static readonly TimeSpan GameTypesLocalExpiration = NoExpiry;

    // Official Tournament to Game Types
    public static readonly TimeSpan OfficialTournamentExpiration = NoExpiry;
    public static readonly TimeSpan OfficialTournamentLocalExpiration = NoExpiry;
}
