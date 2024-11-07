using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.BracketSizes;
using Ignyte.MOTB.DataAccess.BracketSizes.Query;

namespace Ignyte.MOTB.BusinessLayer.BracketSizes;

public partial class ReadOnlyBracketSizeListTotalCount
{
    [Fetch]
    private void Fetch(BracketSizeListQueryPageObjectCriteria criteria, [Inject] IBracketSizeDal dal)
    {
        if (criteria.BracketSizeListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.BracketSizeListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IBracketSizeDal dal)
    {
        var myData = JsonSerializer.Deserialize<BracketSizeListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
