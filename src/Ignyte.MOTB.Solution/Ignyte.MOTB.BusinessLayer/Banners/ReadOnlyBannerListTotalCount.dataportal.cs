using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Banners;
using Ignyte.MOTB.DataAccess.Banners.Query;

namespace Ignyte.MOTB.BusinessLayer.Banners;

public partial class ReadOnlyBannerListTotalCount
{
    [Fetch]
    private void Fetch(BannerListQueryPageObjectCriteria criteria, [Inject] IBannerDal dal)
    {
        if (criteria.BannerListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.BannerListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IBannerDal dal)
    {
        var myData = JsonSerializer.Deserialize<BannerListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
