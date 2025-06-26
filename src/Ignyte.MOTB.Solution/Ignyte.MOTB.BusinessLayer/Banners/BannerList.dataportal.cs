using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Banners;
using Ignyte.MOTB.DataAccess.Banners.Query;

namespace Ignyte.MOTB.BusinessLayer.Banners
{
    [Serializable]
    public class BannerList() : BusinessListBase<BannerList, Banner>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IBannerDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IBannerDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Banner>();
                List<BannerDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(BannerListQueryPageObjectCriteria criteria, [Inject] IBannerDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Banner>();
                if (criteria.BannerListQueryPageObject == null) return;
                var bannerListWithTotalCountModel = dal.FetchPaged(criteria.BannerListQueryPageObject);

                foreach (var item in bannerListWithTotalCountModel.BannerList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IBannerDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Banner>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<BannerListQueryPageObject>(jsonData);
                if (myData == null) return;
                var bannerListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in bannerListWithTotalCountModel.BannerList)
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

