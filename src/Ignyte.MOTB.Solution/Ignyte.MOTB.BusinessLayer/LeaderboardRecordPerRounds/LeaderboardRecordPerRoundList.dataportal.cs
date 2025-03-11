using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Query;

namespace Ignyte.MOTB.BusinessLayer.LeaderboardRecordPerRounds
{
    [Serializable]
    public class LeaderboardRecordPerRoundList() : BusinessListBase<LeaderboardRecordPerRoundList, LeaderboardRecordPerRound>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] ILeaderboardRecordPerRoundDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] ILeaderboardRecordPerRoundDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<LeaderboardRecordPerRound>();
                List<LeaderboardRecordPerRoundDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(LeaderboardRecordPerRoundListQueryPageObjectCriteria criteria, [Inject] ILeaderboardRecordPerRoundDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<LeaderboardRecordPerRound>();
                if (criteria.LeaderboardRecordPerRoundListQueryPageObject == null) return;
                var leaderboardRecordPerRoundListWithTotalCountModel = dal.FetchPaged(criteria.LeaderboardRecordPerRoundListQueryPageObject);

                foreach (var item in leaderboardRecordPerRoundListWithTotalCountModel.LeaderboardRecordPerRoundList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] ILeaderboardRecordPerRoundDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<LeaderboardRecordPerRound>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<LeaderboardRecordPerRoundListQueryPageObject>(jsonData);
                if (myData == null) return;
                var leaderboardRecordPerRoundListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in leaderboardRecordPerRoundListWithTotalCountModel.LeaderboardRecordPerRoundList)
                    Add(portal.FetchChild(item));
            }
        }

        [Update]
        private void Update()
        {
            using (LoadListMode)
            {
                Child_Update();
            }
        }
    }
}

