using Csla;

using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Entries;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;

using System.Diagnostics;
using System.Text.Json;

namespace Ignyte.MOTB.BusinessLayer.Entries
{
    [Serializable]
    public class EntryList() : BusinessListBase<EntryList, Entry>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Entry>();
                List<EntryDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(EntryListQueryPageObjectCriteria criteria, [Inject] IEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Entry>();
                if (criteria.EntryListQueryPageObject == null) return;
                var entryListWithTotalCountModel = dal.FetchPaged(criteria.EntryListQueryPageObject);

                foreach (var item in entryListWithTotalCountModel.EntryList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Entry>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<EntryListQueryPageObject>(jsonData);
                if (myData == null) return;
                var entryListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in entryListWithTotalCountModel.EntryList)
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

