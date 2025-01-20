using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Leaderboards;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards
{
    [Serializable]
    public class LeaderboardList() : BusinessListBase<LeaderboardList, Leaderboard>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] ILeaderboardDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] ILeaderboardDal dal,
            [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Leaderboard>();
                List<LeaderboardDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(LeaderboardListQueryPageObjectCriteria criteria, [Inject] ILeaderboardDal dal,
            [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Leaderboard>();
                if (criteria.LeaderboardListQueryPageObject == null) return;
                var leaderboardListWithTotalCountModel = dal.FetchPaged(criteria.LeaderboardListQueryPageObject);

                foreach (var item in leaderboardListWithTotalCountModel.LeaderboardList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] ILeaderboardDal dal,
            [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Leaderboard>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<LeaderboardListQueryPageObject>(jsonData);
                if (myData == null) return;
                var leaderboardListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in leaderboardListWithTotalCountModel.LeaderboardList)
                    Add(portal.FetchChild(item));
            }
        }
    }
}