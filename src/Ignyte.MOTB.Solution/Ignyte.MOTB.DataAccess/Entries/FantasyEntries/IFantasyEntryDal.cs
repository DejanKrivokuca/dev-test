using Ignyte.MOTB.DataAccess.Entries.Entries.Model;
using Ignyte.MOTB.DataAccess.Entries.Model;
using Ignyte.MOTB.DataAccess.FantasyEntries.Model;
using Ignyte.MOTB.DataAccess.FantasyEntries.Query;

namespace Ignyte.MOTB.DataAccess.Entries.FantasyEntries
{
    public interface IFantasyEntryDal
    {
        Task<List<FantasyEntryDTO>> FetchAsync();
        List<FantasyEntryDTO> Fetch();
        Task<FantasyEntryDTO> InsertAsync(FantasyEntryDTO entry);
        Task<FantasyEntryDTO> UpdateAsync(FantasyEntryDTO entry);
        Task<bool> DeleteAsync(Guid key);
        Task<bool> DeleteAsync(FantasyEntryDTO entry);

        FantasyEntryDTO Fetch(Guid key);

        Task<List<FantasyEntryDTO>> FetchAsync(string nameFilter);
        List<FantasyEntryDTO> Fetch(string nameFilter);


        Task<List<FantasyEntryDTO>> FetchAsync(Guid userId, Guid officialTournamentToGameTypeKey);
        List<FantasyEntryDTO> Fetch(Guid userId, Guid officialTournamentToGameTypeKey);

        Task<FantasyEntryListWithTotalCountModel> FetchAsyncPaged(
            FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject);

        FantasyEntryListWithTotalCountModel FetchPaged(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject);

        Task<int> FetchAsyncPagedTotalCount(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject);
        int FetchPagedTotalCount(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject);

        Task<FantasyEntryDTO> FetchAsync(Guid key);
        EntryActionModel InsertIsAllowed(EntryActionCheck enntryActionCheck);
        EntryActionModel UpdateIsAllowed(EntryActionCheck enntryActionCheck);

        List<(Guid WinnerTeamKey, string WinnerTeamName)> FetchWinnersForEntry(Guid key);
        Task<List<(Guid WinnerTeamKey, string WinnerTeamName)>> FetchWinnersForEntryAsync(Guid key);
    }
}
