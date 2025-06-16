using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.RandomPickEntries;
using Ignyte.MOTB.DataAccess.RandomPickEntries.Query;

namespace Ignyte.MOTB.BusinessLayer.RandomPickEntries
{
    [Serializable]
    public class RandomPickEntryList() : BusinessListBase<RandomPickEntryList, RandomPickEntry>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IRandomPickEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IRandomPickEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<RandomPickEntry>();
                List<RandomPickEntryDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(RandomPickEntryListQueryPageObjectCriteria criteria, [Inject] IRandomPickEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<RandomPickEntry>();
                if (criteria.RandomPickEntryListQueryPageObject == null) return;
                var randomPickEntryListWithTotalCountModel = dal.FetchPaged(criteria.RandomPickEntryListQueryPageObject);

                foreach (var item in randomPickEntryListWithTotalCountModel.RandomPickEntryList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IRandomPickEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<RandomPickEntry>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<RandomPickEntryListQueryPageObject>(jsonData);
                if (myData == null) return;
                var randomPickEntryListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in randomPickEntryListWithTotalCountModel.RandomPickEntryList)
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

