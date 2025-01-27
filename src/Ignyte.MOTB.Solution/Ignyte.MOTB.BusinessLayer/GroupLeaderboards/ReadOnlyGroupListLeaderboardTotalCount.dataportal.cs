using Csla;
using Ignyte.MOTB.DataAccess.GroupLeaderboards;
using Ignyte.MOTB.DataAccess.GroupLeaderboards.Query;
using System.Text.Json;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboards
{
    public partial class ReadOnlyGroupListLeaderboardTotalCount
    {
        [Fetch]
        private void Fetch(GroupListLeaderboardsQueryPageObjectCriteria criteria, [Inject] IGroupLeaderboardDal dal)
        {
            if (criteria.GroupListLeaderboardsQueryPageObject == null) return;
            TotalCount = dal.FetchPagedTotalCount(criteria.GroupListLeaderboardsQueryPageObject);
        }

        [Fetch]
        private void Fetch(string jsonData, [Inject] IGroupLeaderboardDal dal)
        {
            var myData = JsonSerializer.Deserialize<GroupListLeaderboardQueryPageObject>(jsonData);
            if (myData == null) return;
            TotalCount = dal.FetchPagedTotalCount(myData);

        }
    }
}
