using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Entries;
using Ignyte.MOTB.DataAccess.Entries.Query;

namespace Ignyte.MOTB.BusinessLayer.Entries;

public partial class ReadOnlyEntryListTotalCount
{
    [Fetch]
    private void Fetch(EntryListQueryPageObjectCriteria criteria, [Inject] IEntryDal dal)
    {
        if (criteria.EntryListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.EntryListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IEntryDal dal)
    {
        var myData = JsonSerializer.Deserialize<EntryListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
