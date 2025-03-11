using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Query;

namespace Ignyte.MOTB.BusinessLayer.LeaderboardRecordPerRounds;

public partial class ReadOnlyLeaderboardRecordPerRoundListTotalCount
{
    [Fetch]
    private void Fetch(LeaderboardRecordPerRoundListQueryPageObjectCriteria criteria, [Inject] ILeaderboardRecordPerRoundDal dal)
    {
        if (criteria.LeaderboardRecordPerRoundListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.LeaderboardRecordPerRoundListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] ILeaderboardRecordPerRoundDal dal)
    {
        var myData = JsonSerializer.Deserialize<LeaderboardRecordPerRoundListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
