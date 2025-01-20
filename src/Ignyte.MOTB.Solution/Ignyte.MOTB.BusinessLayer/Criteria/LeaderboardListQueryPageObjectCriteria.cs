using Csla;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class LeaderboardListQueryPageObjectCriteria : CriteriaBase<LeaderboardListQueryPageObjectCriteria>
{
    public LeaderboardListQueryPageObject? LeaderboardListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public LeaderboardListQueryPageObjectCriteria()
    { }

    public LeaderboardListQueryPageObjectCriteria(LeaderboardListQueryPageObject leaderboardListQueryPageObject)
    {
        LeaderboardListQueryPageObject = leaderboardListQueryPageObject ?? throw new ArgumentNullException(nameof(leaderboardListQueryPageObject)); ;
    }
}
