using Ignyte.MOTB.DataAccess.Entries.Model;
using Ignyte.MOTB.DataAccess.Entries.Query;

namespace Ignyte.MOTB.DataAccess.Entries
{
    public interface IEntryDal
    {
        Task<List<EntryDTO>> FetchAsync();
        List<EntryDTO> Fetch();

        Task<List<EntryDTO>> FetchAsync(string nameFilter);
        List<EntryDTO> Fetch(string nameFilter);

        Task<EntryListWithTotalCountModel> FetchAsyncPaged(EntryListQueryPageObject entryListQueryPageObject);
        EntryListWithTotalCountModel FetchPaged(EntryListQueryPageObject entryListQueryPageObject);

        Task<int> FetchAsyncPagedTotalCount(EntryListQueryPageObject entryListQueryPageObject);
        int FetchPagedTotalCount(EntryListQueryPageObject entryListQueryPageObject);

        Task<EntryDTO> FetchAsync(Guid key);
        EntryDTO Fetch(Guid key);
    }
}

