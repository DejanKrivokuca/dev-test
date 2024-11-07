using Ignyte.MOTB.DataAccess.Brackets.Models;
using Ignyte.MOTB.DataAccess.Brackets.Query;

namespace Ignyte.MOTB.DataAccess.Brackets
{
    public interface IBracketDal
    {
        Task<List<BracketDTO>> FetchAsync();
        List<BracketDTO> Fetch();

        Task<List<BracketDTO>> FetchAsync(string nameFilter);
        List<BracketDTO> Fetch(string nameFilter);

        Task<BracketListWithTotalCountModel> FetchPagedAsync(BracketListQueryPageObject bracketListQueryPageObject);
        BracketListWithTotalCountModel FetchPaged(BracketListQueryPageObject bracketListQueryPageObject);
        
        Task<int> FetchPagedTotalCountAsync(BracketListQueryPageObject bracketListQueryPageObject);
        int FetchPagedTotalCount(BracketListQueryPageObject bracketListQueryPageObject);

        Task<BracketDTO> FetchAsync(Guid key);
        BracketDTO Fetch(Guid key);

        Task<BracketDTO> InsertAsync(BracketDTO bracket);
        Task<BracketDTO> UpdateAsync(BracketDTO bracket);
        Task<bool> DeleteAsync(Guid key);
    }
}

