using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournaments;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    [Serializable]
    public class GroupToTournamentListForGroup() : BusinessListBase<GroupToTournamentList, GroupToTournament>
    {
        [Fetch]
        private async Task FetchGroupToTournamentsByGroupId(Guid groupId, 
            [Inject] IGroupToTournamentDal dal, 
            [Inject] IChildDataPortal<GroupToTournament> portal)
        {
            using (LoadListMode)
            {
                var list = await dal.FetchByGroupId(groupId);
                foreach (var item in list)
                {
                    if (item != null)
                    {
                        Add(portal.FetchChild(item));
                    }
                }
            }
        }
    }
}
