using Csla;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class LeaderboardRecordPerRoundListQueryPageObjectCriteria : CriteriaBase<LeaderboardRecordPerRoundListQueryPageObjectCriteria>
{
    public LeaderboardRecordPerRoundListQueryPageObject? LeaderboardRecordPerRoundListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public LeaderboardRecordPerRoundListQueryPageObjectCriteria()
    { }

    public LeaderboardRecordPerRoundListQueryPageObjectCriteria(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject)
    {
        LeaderboardRecordPerRoundListQueryPageObject = leaderboardRecordPerRoundListQueryPageObject ?? throw new ArgumentNullException(nameof(leaderboardRecordPerRoundListQueryPageObject)); ;
    }
}
