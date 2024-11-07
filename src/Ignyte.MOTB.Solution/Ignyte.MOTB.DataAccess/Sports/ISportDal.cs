using Ignyte.MOTB.DataAccess.Sports.Model;
using Ignyte.MOTB.DataAccess.Sports.Query;

namespace Ignyte.MOTB.DataAccess.Sports
{
    public interface ISportDal
    {
        Task<List<SportDTO>> FetchAsync();
        List<SportDTO> Fetch();

        Task<List<SportDTO>> FetchAsync(string nameFilter);
        List<SportDTO> Fetch(string nameFilter);

        Task<SportListWithTotalCountModel> FetchPagedAsync(SportListQueryPageObject sportListQueryPageObject);
        SportListWithTotalCountModel FetchPaged(SportListQueryPageObject sportListQueryPageObject);

        Task<int> FetchPagedTotalCountAsync(SportListQueryPageObject sportListQueryPageObject);
        int FetchPagedTotalCount(SportListQueryPageObject sportListQueryPageObject);

        Task<SportDTO> FetchAsync(Guid key);
        SportDTO Fetch(Guid key);

        Task<SportDTO> InsertAsync(SportDTO sport);
        Task<SportDTO> UpdateAsync(SportDTO sport);
        Task<bool> DeleteAsync(Guid key);
    }
}

