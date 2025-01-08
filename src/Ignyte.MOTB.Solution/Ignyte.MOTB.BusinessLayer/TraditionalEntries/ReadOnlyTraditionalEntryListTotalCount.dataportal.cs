using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Query;

namespace Ignyte.MOTB.BusinessLayer.TraditionalEntries;

public partial class ReadOnlyTraditionalEntryListTotalCount
{
    [Fetch]
    private void Fetch(TraditionalEntryListQueryPageObjectCriteria criteria, [Inject] ITraditionalEntryDal dal)
    {
        if (criteria.TraditionalEntryListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.TraditionalEntryListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] ITraditionalEntryDal dal)
    {
        var myData = JsonSerializer.Deserialize<TraditionalEntryListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
