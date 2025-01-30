using Csla;
using Ignyte.MOTB.DataAccess.GroupLeaderboardUsers;
using Ignyte.MOTB.DataAccess.GroupLeaderboards.Query;
using System.Text.Json;
using System.Xml.Linq;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboardUsers
{
    [Serializable]
    public class GroupLeaderboardUserList() : BusinessListBase<GroupLeaderboardUserList, GroupLeaderboardUser>
    {
        [Fetch]
        private void Fetch(Guid groupId, [Inject] IGroupLeaderboardUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupLeaderboardUser>();
                var topTenUsers = dal.FetchTopTenUsers(groupId);
                foreach (var item in topTenUsers)
                {
                    Add(portal.FetchChild(item));
                }
            }
        }
    }
}
