using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.StripePlans;
using Ignyte.MOTB.DataAccess.StripePlans.Query;

namespace Ignyte.MOTB.BusinessLayer.StripePlans
{
    [Serializable]
    public class StripePlanList() : BusinessListBase<StripePlanList, StripePlan>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IStripePlanDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IStripePlanDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<StripePlan>();
                List<StripePlanDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(StripePlanListQueryPageObjectCriteria criteria, [Inject] IStripePlanDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<StripePlan>();
                if (criteria.StripePlanListQueryPageObject == null) return;
                var stripePlanListWithTotalCountModel = dal.FetchPaged(criteria.StripePlanListQueryPageObject);

                foreach (var item in stripePlanListWithTotalCountModel.StripePlanList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IStripePlanDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<StripePlan>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<StripePlanListQueryPageObject>(jsonData);
                if (myData == null) return;
                var stripePlanListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in stripePlanListWithTotalCountModel.StripePlanList)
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

