using Ignyte.MOTB.DataAccess.BracketSizes.Model;
using Ignyte.MOTB.DataAccess.BracketSizes.Query;

namespace Ignyte.MOTB.DataAccess.BracketSizes
{
    public interface IBracketSizeDal
    {
        Task<List<BracketSizeDTO>> FetchAsync();
        List<BracketSizeDTO> Fetch();

        Task<List<BracketSizeDTO>> FetchAsync(string nameFilter);
        List<BracketSizeDTO> Fetch(string nameFilter);

        Task<BracketSizeListWithTotalCountModel> FetchPagedAsync(BracketSizeListQueryPageObject bracketSizeListQueryPageObject);
        BracketSizeListWithTotalCountModel FetchPaged(BracketSizeListQueryPageObject bracketSizeListQueryPageObject);

        Task<int> FetchPagedTotalCountAsync(BracketSizeListQueryPageObject bracketSizeListQueryPageObject);
        int FetchPagedTotalCount(BracketSizeListQueryPageObject bracketSizeListQueryPageObject);

        Task<BracketSizeDTO> FetchAsync(Guid key);
        BracketSizeDTO Fetch(Guid key);

        Task<BracketSizeDTO> InsertAsync(BracketSizeDTO bracketSize);
        Task<BracketSizeDTO> UpdateAsync(BracketSizeDTO bracketSize);
        Task<bool> DeleteAsync(Guid key);
    }
}

