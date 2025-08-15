using Ignyte.MOTB.DataAccess.Entries.Entries.Model;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.Entries.Model;
using Ignyte.MOTB.DataAccess.RandomPickEntries.Model;
using Ignyte.MOTB.DataAccess.RandomPickEntries.Query;

namespace Ignyte.MOTB.DataAccess.RandomPickEntries
{
    public interface IRandomPickEntryDal
    {
        List<RandomPickEntryDTO> Fetch();
        Task<List<RandomPickEntryDTO>> FetchAsync();

        List<RandomPickEntryDTO> Fetch(string nameFilter);
        Task<List<RandomPickEntryDTO>> FetchAsync(string nameFilter);
		
        RandomPickEntryDTO Fetch(Guid key);
        Task<RandomPickEntryDTO> FetchAsync(Guid key);

        RandomPickEntryListWithTotalCountModel FetchPaged(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject);
        Task<RandomPickEntryListWithTotalCountModel> FetchPagedAsync(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject);

        int FetchPagedTotalCount(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject);
        Task<int> FetchPagedTotalCountAsync(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject);

        Task<RandomPickEntryDTO> InsertAsync(RandomPickEntryDTO randomPickEntry);
        Task<RandomPickEntryDTO> UpdateAsync(RandomPickEntryDTO randomPickEntry);
        Task<bool> DeleteAsync(Guid key);
        Task<bool> DeleteAsync(RandomPickEntryDTO entry);
        EntryActionModel InsertIsAllowed(EntryActionCheck enntryActionCheck);
        EntryActionModel UpdateIsAllowed(EntryActionCheck enntryActionCheck);
    }
}

