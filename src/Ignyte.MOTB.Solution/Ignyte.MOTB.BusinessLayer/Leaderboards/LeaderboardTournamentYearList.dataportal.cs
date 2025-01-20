using Csla;
using Ignyte.MOTB.DataAccess.Leaderboards;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards;

[Serializable]
public class LeaderboardTournamentYearList: BusinessListBase<LeaderboardTournamentYearList, LeaderboardTournamentYear>
{
    [Fetch]
    private void Fetch([Inject] ILeaderboardDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
    {
        using (LoadListMode)
        {
            var portal = childPortalFactory.GetPortal<LeaderboardTournamentYear>();
            List<int> yearList = dal.FetchTournamentYears();
            foreach (var year in yearList)
                Add(portal.FetchChild(year));
        }
    }
}