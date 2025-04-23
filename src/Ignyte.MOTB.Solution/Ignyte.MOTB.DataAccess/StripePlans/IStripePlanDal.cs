using Ignyte.MOTB.DataAccess.StripePlans.Model;
using Ignyte.MOTB.DataAccess.StripePlans.Query;

namespace Ignyte.MOTB.DataAccess.StripePlans
{
    public interface IStripePlanDal
    {
        List<StripePlanDTO> Fetch();
        Task<List<StripePlanDTO>> FetchAsync();

        List<StripePlanDTO> Fetch(string nameFilter);
        Task<List<StripePlanDTO>> FetchAsync(string nameFilter);
		
        StripePlanDTO Fetch(Guid key);
        Task<StripePlanDTO> FetchAsync(Guid key);

        StripePlanListWithTotalCountModel FetchPaged(StripePlanListQueryPageObject stripePlanListQueryPageObject);
        Task<StripePlanListWithTotalCountModel> FetchPagedAsync(StripePlanListQueryPageObject stripePlanListQueryPageObject);

        int FetchPagedTotalCount(StripePlanListQueryPageObject stripePlanListQueryPageObject);
        Task<int> FetchPagedTotalCountAsync(StripePlanListQueryPageObject stripePlanListQueryPageObject);

        Task<StripePlanDTO> InsertAsync(StripePlanDTO stripePlan);
        Task<StripePlanDTO> UpdateAsync(StripePlanDTO stripePlan);
        Task<bool> DeleteAsync(Guid key);
    }
}

