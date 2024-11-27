using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Csla;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.Groups.Models;
using Ignyte.MOTB.DataAccess.Groups.Query;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    [Serializable]
    public class GroupToTournamentList() : BusinessListBase<TournamentList, Tournament>
    {

        [Fetch]
        private void FetchTournamentsByGroupId(Guid groupId, [Inject] IGroupDal dal, [Inject] IChildDataPortal<Tournament> portal)
        {
            using (LoadListMode)
            {
                List<TournamentDTO> list = dal.FetchTournamentsByGroupId(groupId);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }
    }
}
