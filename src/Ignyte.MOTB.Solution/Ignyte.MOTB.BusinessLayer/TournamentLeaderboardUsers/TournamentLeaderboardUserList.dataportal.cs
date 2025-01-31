using Csla;
using Ignyte.MOTB.DataAccess.TournamentLeaderboardUsers;

namespace Ignyte.MOTB.BusinessLayer.TournamentLeaderboardUsers
{
    [Serializable]
    public class TournamentLeaderboardUserList() : BusinessListBase<TournamentLeaderboardUserList, TournamentLeaderboardUser>
    {
        [Fetch]
        private void Fetch(Guid groupId, [Inject] ITournamentLeaderboardUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TournamentLeaderboardUser>();
                var topTenUsers = dal.FetchTopTenUsers(groupId);
                foreach (var item in topTenUsers)
                {
                    Add(portal.FetchChild(item));
                }
            }
        }
    }
}
