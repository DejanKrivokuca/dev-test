using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Sports;
using Ignyte.MOTB.DataAccess.Sports.Query;

namespace Ignyte.MOTB.BusinessLayer.Sports
{
    [Serializable]
    public class SportList() : BusinessListBase<SportList, Sport>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] ISportDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] ISportDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Sport>();
                List<SportDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(SportListQueryPageObjectCriteria criteria, [Inject] ISportDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Sport>();
                if (criteria.SportListQueryPageObject == null) return;
                var sportListWithTotalCountModel = dal.FetchPaged(criteria.SportListQueryPageObject);

                foreach (var item in sportListWithTotalCountModel.SportList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] ISportDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Sport>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<SportListQueryPageObject>(jsonData);
                if (myData == null) return;
                var sportListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in sportListWithTotalCountModel.SportList)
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

