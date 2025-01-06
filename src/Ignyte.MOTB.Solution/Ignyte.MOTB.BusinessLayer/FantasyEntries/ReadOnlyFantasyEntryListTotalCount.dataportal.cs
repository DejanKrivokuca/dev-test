using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.FantasyEntries;
using Ignyte.MOTB.DataAccess.FantasyEntries.Query;

namespace Ignyte.MOTB.BusinessLayer.FantasyEntries;

public partial class ReadOnlyFantasyEntryListTotalCount
{
    [Fetch]
    private void Fetch(FantasyEntryListQueryPageObjectCriteria criteria, [Inject] IFantasyEntryDal dal)
    {
        if (criteria.FantasyEntryListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.FantasyEntryListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IFantasyEntryDal dal)
    {
        var myData = JsonSerializer.Deserialize<FantasyEntryListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
