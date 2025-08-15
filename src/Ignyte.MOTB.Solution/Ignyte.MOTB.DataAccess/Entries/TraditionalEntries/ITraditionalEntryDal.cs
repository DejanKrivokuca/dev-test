using Ignyte.MOTB.DataAccess.Entries.Entries.Model;
using Ignyte.MOTB.DataAccess.Entries.Model;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Model;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Query;

namespace Ignyte.MOTB.DataAccess.Entries.TraditionalEntries
{
    public interface ITraditionalEntryDal
    {
        Task<List<TraditionalEntryDTO>> FetchAsync();
        List<TraditionalEntryDTO> Fetch();

        Task<List<TraditionalEntryDTO>> FetchAsync(string nameFilter);
        List<TraditionalEntryDTO> Fetch(string nameFilter);

        Task<TraditionalEntryListWithTotalCountModel> FetchAsyncPaged(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject);
        TraditionalEntryListWithTotalCountModel FetchPaged(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject);

        Task<int> FetchAsyncPagedTotalCount(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject);
        int FetchPagedTotalCount(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject);

        Task<TraditionalEntryDTO> FetchAsync(Guid key);
        TraditionalEntryDTO Fetch(Guid key);

        Task<List<TraditionalEntryDTO>> FetchAsync(Guid userId, Guid officialTournamentToGameTypeKey);
        List<TraditionalEntryDTO> Fetch(Guid userId, Guid officialTournamentToGameTypeKey);

        Task<TraditionalEntryDTO> InsertAsync(TraditionalEntryDTO entry);
        Task<TraditionalEntryDTO> UpdateAsync(TraditionalEntryDTO entry);
        Task<bool> DeleteAsync(Guid key);
        Task<bool> DeleteAsync(TraditionalEntryDTO entry);

        EntryActionModel InsertIsAllowed(EntryActionCheck enntryActionCheck);
        EntryActionModel UpdateIsAllowed(EntryActionCheck enntryActionCheck);

        List<(Guid WinnerTeamKey, string WinnerTeamName)> FetchWinnersForEntry(Guid key);
        Task<List<(Guid WinnerTeamKey, string WinnerTeamName)>> FetchWinnersForEntryAsync(Guid key);
    }
}
