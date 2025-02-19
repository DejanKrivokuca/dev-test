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
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.Game;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    [Serializable]
    public partial class TournamentListForGroup() : ReadOnlyListBase<TournamentListForGroup, TournamentForGroup>
    {

        [Fetch]
        private void FetchTournamentsByGroupId(Guid groupId, [Inject] IGroupDal groupDal, [Inject] IOfficialTournamentToGameTypeDal officialTournamentToGameTypeDal, [Inject] IChildDataPortal<TournamentForGroup> tournamentForGrouPortal, [Inject] IChildDataPortal<EntryAction> entryActionPortal)
        {
            using (LoadListMode)
            {
                List<TournamentForGroupDTO> list = groupDal.FetchTournamentsByGroupId(groupId);

                // Collect additional data
                foreach (var item in list)
                {
                    item.UserKey = UserService.CurrentUserId(this.ApplicationContext);
                    item.OfficialTournamentToGameTypeKey = officialTournamentToGameTypeDal.Fetch(item.GameTypeKey, item.Key ?? Guid.Empty).Key ?? Guid.Empty;
                    var entryAction = entryActionPortal.CreateChild(item);
                    item.IsCreateEntryActionAllowed = entryAction.IsAllowed;
                }

                foreach (var item in list)
                {
                    Add(tournamentForGrouPortal.FetchChild(item));
                }
            }
        }
    }
}
