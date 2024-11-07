using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.BracketSizes;
using Ignyte.MOTB.DataAccess.BracketSizes.Query;

namespace Ignyte.MOTB.BusinessLayer.BracketSizes
{
    [Serializable]
    public class BracketSizeList() : BusinessListBase<BracketSizeList, BracketSize>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IBracketSizeDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IBracketSizeDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<BracketSize>();
                List<BracketSizeDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(BracketSizeListQueryPageObjectCriteria criteria, [Inject] IBracketSizeDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<BracketSize>();
                if (criteria.BracketSizeListQueryPageObject == null) return;
                var bracketSizeListWithTotalCountModel = dal.FetchPaged(criteria.BracketSizeListQueryPageObject);

                foreach (var item in bracketSizeListWithTotalCountModel.BracketSizeList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IBracketSizeDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<BracketSize>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<BracketSizeListQueryPageObject>(jsonData);
                if (myData == null) return;
                var bracketSizeListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in bracketSizeListWithTotalCountModel.BracketSizeList)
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

