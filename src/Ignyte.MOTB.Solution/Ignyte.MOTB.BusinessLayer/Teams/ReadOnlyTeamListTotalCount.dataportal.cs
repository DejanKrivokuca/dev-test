using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Teams;
using Ignyte.MOTB.DataAccess.Teams.Query;

namespace Ignyte.MOTB.BusinessLayer.Teams;

public partial class ReadOnlyTeamListTotalCount
{
    [Fetch]
    private void Fetch(TeamListQueryPageObjectCriteria criteria, [Inject] ITeamDal dal)
    {
        if (criteria.TeamListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.TeamListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] ITeamDal dal)
    {
        var myData = JsonSerializer.Deserialize<TeamListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
