using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Query;


namespace Ignyte.MOTB.BusinessLayer.TraditionalEntries
{
    [Serializable]
    public class TraditionalEntryList() : BusinessListBase<TraditionalEntryList, TraditionalEntry>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] ITraditionalEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] ITraditionalEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TraditionalEntry>();
                List<TraditionalEntryDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(TraditionalEntryListQueryPageObjectCriteria criteria, [Inject] ITraditionalEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TraditionalEntry>();
                if (criteria.TraditionalEntryListQueryPageObject == null) return;
                var traditionalEntryListWithTotalCountModel = dal.FetchPaged(criteria.TraditionalEntryListQueryPageObject);

                foreach (var item in traditionalEntryListWithTotalCountModel.TraditionalEntryList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] ITraditionalEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TraditionalEntry>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<TraditionalEntryListQueryPageObject>(jsonData);
                if (myData == null) return;
                var traditionalEntryListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in traditionalEntryListWithTotalCountModel.TraditionalEntryList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(Guid userId, Guid officialTournamentToGameTypeKey, [Inject] ITraditionalEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TraditionalEntry>();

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

