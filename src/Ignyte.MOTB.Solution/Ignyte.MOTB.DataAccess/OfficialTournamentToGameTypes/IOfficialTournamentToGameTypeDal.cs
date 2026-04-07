using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes.Models;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes.Query;

namespace Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes
{
    public interface IOfficialTournamentToGameTypeDal
    {
        Task<List<OfficialTournamentToGameTypeDTO>> FetchAsync();
        List<OfficialTournamentToGameTypeDTO> Fetch();

        Task<List<OfficialTournamentToGameTypeDTO>> FetchAsync(string nameFilter);
        List<OfficialTournamentToGameTypeDTO> Fetch(string nameFilter);

        Task<OfficialTournamentToGameTypeListWithTotalCountModel> FetchAsyncPaged(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject);
        OfficialTournamentToGameTypeListWithTotalCountModel FetchPaged(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject);

        Task<int> FetchAsyncPagedTotalCount(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject);
        int FetchPagedTotalCount(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject);

        Task<OfficialTournamentToGameTypeDTO> FetchAsync(Guid key);
        OfficialTournamentToGameTypeDTO Fetch(Guid key);

        Task<OfficialTournamentToGameTypeDTO> InsertAsync(OfficialTournamentToGameTypeDTO officialTournamentToGameType);
        Task<OfficialTournamentToGameTypeDTO> UpdateAsync(OfficialTournamentToGameTypeDTO officialTournamentToGameType);
        Task<bool> DeleteAsync(Guid key);

        OfficialTournamentToGameTypeDTO Fetch(Guid gameTypeKey, Guid tournamentKey);
        Task<Func<Guid, Guid, OfficialTournamentToGameTypeLookupEntry?>> FetchAllAsLookupAsync();
    }
}

