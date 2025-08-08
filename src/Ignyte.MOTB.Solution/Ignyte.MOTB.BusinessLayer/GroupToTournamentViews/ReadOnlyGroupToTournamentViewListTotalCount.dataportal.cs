using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Query;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournamentViews;

public partial class ReadOnlyGroupToTournamentViewListTotalCount
{
    [Fetch]
    private void Fetch(GroupToTournamentViewListQueryPageObjectCriteria criteria, [Inject] IGroupToTournamentViewDal dal)
    {
        if (criteria.GroupToTournamentViewListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.GroupToTournamentViewListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IGroupToTournamentViewDal dal)
    {
        var myData = JsonSerializer.Deserialize<GroupToTournamentViewListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
