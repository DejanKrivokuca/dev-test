using Csla;
using Ignyte.MOTB.DataAccess.GroupLeaderboards;
using Ignyte.MOTB.DataAccess.GroupLeaderboards.Query;
using System.Text.Json;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboards
{
    [Serializable]
    public class GroupListLeaderboard() : BusinessListBase<GroupListLeaderboard, GroupLeaderboard>
    {
        public int TotalCount { get; set; }

        [Fetch]
        private void Fetch(GroupListLeaderboardsQueryPageObjectCriteria criteria, [Inject] IGroupLeaderboardDal dal, [Inject] IChildDataPortal<GroupLeaderboard> portal)
        {
            AddRange(new List<GroupLeaderboard>());

            using (LoadListMode)
            {
                if (criteria.GroupListLeaderboardsQueryPageObject == null) return;
                var groupListWithTotalCountModel = dal.FetchPaged(criteria.GroupListLeaderboardsQueryPageObject);
                TotalCount = groupListWithTotalCountModel.TotalCount;

                foreach (var item in groupListWithTotalCountModel.GroupList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IGroupLeaderboardDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupLeaderboard>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<GroupListLeaderboardQueryPageObject>(jsonData);
                if (myData == null) return;
                var groupListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in groupListWithTotalCountModel.GroupList)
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

    [Serializable]
    public class GroupListLeaderboardsQueryPageObjectCriteria : CriteriaBase<GroupListLeaderboardsQueryPageObjectCriteria>
    {
        public GroupListLeaderboardQueryPageObject? GroupListLeaderboardsQueryPageObject { get; private set; }

        // Parameterless constructor for serialization
        public GroupListLeaderboardsQueryPageObjectCriteria()
        { }

        public GroupListLeaderboardsQueryPageObjectCriteria(GroupListLeaderboardQueryPageObject groupListQueryPageObject)
        {
            GroupListLeaderboardsQueryPageObject = groupListQueryPageObject ?? throw new ArgumentNullException(nameof(groupListQueryPageObject)); ;
        }
    }
}
