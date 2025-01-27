using Ignyte.MOTB.DataAccess.GroupLeaderboards.Models;
using Ignyte.MOTB.DataAccess.GroupLeaderboards.Query;

namespace Ignyte.MOTB.DataAccess.GroupLeaderboards
{
    public interface IGroupLeaderboardDal
    {
        Task<GroupListLeaderboardWithTotalCountModel> FetchAsyncPaged(GroupListLeaderboardQueryPageObject GroupListQueryPageObject);
        GroupListLeaderboardWithTotalCountModel FetchPaged(GroupListLeaderboardQueryPageObject GroupListQueryPageObject);
        Task<int> FetchAsyncPagedTotalCount(GroupListLeaderboardQueryPageObject groupListQueryPageObject);
        int FetchPagedTotalCount(GroupListLeaderboardQueryPageObject groupListQueryPageObject);
    }
}
