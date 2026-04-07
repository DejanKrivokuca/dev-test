namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    /// <summary>
    /// Provides cached application settings to avoid repeated DB queries on every component render.
    /// Backed by HybridCache with L1 in-memory + future L2 Redis support.
    /// </summary>
    public interface ISettingsCacheService
    {
        Task<IReadOnlyList<CachedSetting>> GetSettingsAsync();
        Task InvalidateAsync(CancellationToken ct = default);
    }

    public record CachedSetting(Guid? Key, string Value);
}
