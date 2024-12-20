using Csla;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.Tournaments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    [Serializable]
    public class GroupToTournamentListForGroup() : BusinessListBase<GroupToTournamentList, GroupToTournament>
    {
        [Fetch]
        private void FetchGroupToTournamentsByGroupId(Guid groupId, [Inject] IGroupToTournamentDal dal, [Inject] IChildDataPortal<GroupToTournament> portal)
        {
            using (LoadListMode)
            {
                List<GroupToTournamentDTO> list = dal.FetchByGroupId(groupId);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }
    }
}
