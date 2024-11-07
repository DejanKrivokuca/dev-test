using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Sports;
using Ignyte.MOTB.DataAccess.Sports.Query;

namespace Ignyte.MOTB.BusinessLayer.Sports;

public partial class ReadOnlySportListTotalCount
{
    [Fetch]
    private void Fetch(SportListQueryPageObjectCriteria criteria, [Inject] ISportDal dal)
    {
        if (criteria.SportListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.SportListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] ISportDal dal)
    {
        var myData = JsonSerializer.Deserialize<SportListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
