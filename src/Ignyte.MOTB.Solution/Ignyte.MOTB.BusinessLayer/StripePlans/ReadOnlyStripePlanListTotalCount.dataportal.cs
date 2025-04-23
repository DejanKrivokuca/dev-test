using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.StripePlans;
using Ignyte.MOTB.DataAccess.StripePlans.Query;

namespace Ignyte.MOTB.BusinessLayer.StripePlans;

public partial class ReadOnlyStripePlanListTotalCount
{
    [Fetch]
    private void Fetch(StripePlanListQueryPageObjectCriteria criteria, [Inject] IStripePlanDal dal)
    {
        if (criteria.StripePlanListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.StripePlanListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IStripePlanDal dal)
    {
        var myData = JsonSerializer.Deserialize<StripePlanListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
