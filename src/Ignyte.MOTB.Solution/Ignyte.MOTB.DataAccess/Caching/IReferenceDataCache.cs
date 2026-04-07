using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;

namespace Ignyte.MOTB.DataAccess.Caching
{
    /// <summary>
    /// Provides cached reference/lookup data for DataLayer consumers.
    /// Implemented by the host application (Blazor.Server) using HybridCache.
    /// </summary>
    public interface IReferenceDataCache
    {
        Task<Dictionary<Guid, string>> GetGameTypeNameLookupAsync();
        Task<Dictionary<string, OfficialTournamentToGameTypeLookupEntry>> GetOfficialTournamentToGameTypeLookupAsync();
    }
}
