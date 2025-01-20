using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Leaderboards;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards;

public partial class ReadOnlyLeaderboardListTotalCount
{
    [Fetch]
    private void Fetch(LeaderboardListQueryPageObjectCriteria criteria, [Inject] ILeaderboardDal dal)
    {
        if (criteria.LeaderboardListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.LeaderboardListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] ILeaderboardDal dal)
    {
        var myData = JsonSerializer.Deserialize<LeaderboardListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
