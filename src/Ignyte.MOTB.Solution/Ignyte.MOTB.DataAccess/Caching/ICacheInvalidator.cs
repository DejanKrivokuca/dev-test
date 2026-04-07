namespace Ignyte.MOTB.DataAccess.Caching
{
    /// <summary>
    /// Thin interface for cache invalidation from BusinessLayer CSLA objects.
    /// Implemented by the host application (Blazor.Server) using HybridCache.
    /// </summary>
    public interface ICacheInvalidator
    {
        Task InvalidateSettingsAsync();
        Task InvalidateReferenceDataAsync();
    }
}
