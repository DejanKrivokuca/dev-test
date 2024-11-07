using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams.Query;

namespace Ignyte.MOTB.BusinessLayer.TournamentToTeams;

public partial class ReadOnlyTournamentToTeamListTotalCount
{
    [Fetch]
    private void Fetch(TournamentToTeamListQueryPageObjectCriteria criteria, [Inject] ITournamentToTeamDal dal)
    {
        if (criteria.TournamentToTeamListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.TournamentToTeamListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] ITournamentToTeamDal dal)
    {
        var myData = JsonSerializer.Deserialize<TournamentToTeamListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
