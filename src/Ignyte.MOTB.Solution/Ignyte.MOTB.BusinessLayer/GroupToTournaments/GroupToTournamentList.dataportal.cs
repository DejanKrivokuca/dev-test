using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Csla;
using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Models;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.Tournaments;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    [Serializable]
    public class GroupToTournamentList() : BusinessListBase<GroupToTournamentList, GroupToTournament>
    {

        // Example of an additional property
        public int TotalCount { get; set; }

        [Fetch]
        private void Fetch([Inject] IGroupToTournamentDal dal, [Inject] IChildDataPortal<GroupToTournament> portal)
        {
            Fetch(name: null, dal, portal);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IGroupToTournamentDal dal, [Inject] IChildDataPortal<GroupToTournament> portal)
        {
            using (LoadListMode)
            {
                var list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private async Task Fetch(Guid groupId, [Inject] IGroupToTournamentDal dal, [Inject] IChildDataPortal<GroupToTournament> portal)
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
        private async Task Fetch(GroupToTournamentListQueryPageObjectCriteria criteria, [Inject] IGroupToTournamentDal dal, [Inject] IChildDataPortal<GroupToTournament> portal)
        {
            AddRange(new List<GroupToTournament>());

            using (LoadListMode)
            {
                if (criteria.GroupToTournamentListQueryPageObject == null) return;
                var groupToTournamentListWithTotalCountModel = await dal.FetchPagedPublic(criteria.GroupToTournamentListQueryPageObject);
                TotalCount = groupToTournamentListWithTotalCountModel.TotalCount;

                foreach (var item in groupToTournamentListWithTotalCountModel.GroupToTournamentList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private async Task Fetch(string jsonData, string fetchStrategy, [Inject] IGroupToTournamentDal dal, [Inject] IOfficialTournamentToGameTypeDal officialTournamentToGameTypeDal, [Inject] IChildDataPortalFactory childPortalFactory, [Inject] IChildDataPortal<EntryAction> entryActionPortal)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupToTournament>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<GroupToTournamentListQueryPageObject>(jsonData);
                if (myData == null) return;
                GroupToTournamentListWithTotalCountModel groupToTournamentListWithTotalCountModel;
                switch (fetchStrategy)
                {
                    case "groupspublic":
                        groupToTournamentListWithTotalCountModel = await dal.FetchPagedPublic(myData);
                        break;
                    default:
                        groupToTournamentListWithTotalCountModel = await dal.FetchPaged(myData);
                        // Pre-load all OfficialTournamentToGameType records once instead of per-item SelectAll()
                        var ottgtLookup = await officialTournamentToGameTypeDal.FetchAllAsLookupAsync();
                        foreach (var item in groupToTournamentListWithTotalCountModel.GroupToTournamentList)
                        {
                            var ottgt = ottgtLookup(item.TGameTypeKey, item.TTournamentKey);
                            var officialTournamentToGameTypeKey = ottgt?.Key ?? Guid.Empty;
                            var tournamentForGroup = new TournamentForGroupDTO()
                            {
                                UserKey = myData.CurrentUserIdSearchTerm ?? Guid.Empty,
                                GroupToTournamentKey = item.Key ?? Guid.Empty,
                                GameTypeKey = item.TGameTypeKey,
                                OfficialTournamentToGameTypeKey = officialTournamentToGameTypeKey
                            };
                            var entryAction = entryActionPortal.CreateChild(tournamentForGroup);
                            item.CreatedEntriesPerPlayer = entryAction.CreatedEntriesForUser;
                        }
                        break;
                }

                foreach (var item in groupToTournamentListWithTotalCountModel.GroupToTournamentList)
                {
                    Add(portal.FetchChild(item));
                }
            }
        }
    }

    [Serializable]
    public class GroupToTournamentListQueryPageObjectCriteria : CriteriaBase<GroupToTournamentListQueryPageObjectCriteria>
    {
        public GroupToTournamentListQueryPageObject? GroupToTournamentListQueryPageObject { get; private set; }

        // Parameterless constructor for serialization
        public GroupToTournamentListQueryPageObjectCriteria()
        { }

        public GroupToTournamentListQueryPageObjectCriteria(GroupToTournamentListQueryPageObject GroupToTournamentListQueryPageObject)
        {
            GroupToTournamentListQueryPageObject = GroupToTournamentListQueryPageObject ?? throw new ArgumentNullException(nameof(GroupToTournamentListQueryPageObject)); ;
        }
    }
}
