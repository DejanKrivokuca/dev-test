using System.Text.Json;
using Csla;

using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.Games.Query;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;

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

        [Fetch]
        private async Task Fetch(string jsonData, string emptyElement, [Inject] IGroupToTournamentDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupToTournament>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<GroupToTournamentListQueryPageObject>(jsonData);
                if (myData == null) return;
                var listWithTotalCountModel = await dal.FetchPaged(myData);

                foreach (var item in listWithTotalCountModel.GroupToTournamentList)
                    Add(portal.FetchChild(item));
            }
        }
    }
}
