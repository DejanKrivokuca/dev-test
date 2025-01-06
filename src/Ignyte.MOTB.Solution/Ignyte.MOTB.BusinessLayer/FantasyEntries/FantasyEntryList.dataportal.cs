using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.FantasyEntries;
using Ignyte.MOTB.DataAccess.FantasyEntries.Query;

namespace Ignyte.MOTB.BusinessLayer.FantasyEntries
{
    [Serializable]
    public class FantasyEntryList() : BusinessListBase<FantasyEntryList, FantasyEntry>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IFantasyEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IFantasyEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<FantasyEntry>();
                List<FantasyEntryDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(FantasyEntryListQueryPageObjectCriteria criteria, [Inject] IFantasyEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<FantasyEntry>();
                if (criteria.FantasyEntryListQueryPageObject == null) return;
                var fantasyEntryListWithTotalCountModel = dal.FetchPaged(criteria.FantasyEntryListQueryPageObject);

                foreach (var item in fantasyEntryListWithTotalCountModel.FantasyEntryList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IFantasyEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<FantasyEntry>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<FantasyEntryListQueryPageObject>(jsonData);
                if (myData == null) return;
                var fantasyEntryListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in fantasyEntryListWithTotalCountModel.FantasyEntryList)
                    Add(portal.FetchChild(item));
            }
        }


        [Fetch]
        private void Fetch(Guid userId, Guid officialTournamentToGameTypeKey, [Inject] IFantasyEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<FantasyEntry>();

                var elementList = dal.Fetch(userId, officialTournamentToGameTypeKey);

                foreach (var item in elementList)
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

