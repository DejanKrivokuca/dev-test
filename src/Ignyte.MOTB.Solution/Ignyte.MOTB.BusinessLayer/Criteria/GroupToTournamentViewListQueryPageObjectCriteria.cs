using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class GroupToTournamentViewListQueryPageObjectCriteria : CriteriaBase<GroupToTournamentViewListQueryPageObjectCriteria>
{
    public GroupToTournamentViewListQueryPageObject? GroupToTournamentViewListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public GroupToTournamentViewListQueryPageObjectCriteria()
    { }

    public GroupToTournamentViewListQueryPageObjectCriteria(GroupToTournamentViewListQueryPageObject groupToTournamentViewListQueryPageObject)
    {
        GroupToTournamentViewListQueryPageObject = groupToTournamentViewListQueryPageObject ?? throw new ArgumentNullException(nameof(groupToTournamentViewListQueryPageObject)); ;
    }
}
