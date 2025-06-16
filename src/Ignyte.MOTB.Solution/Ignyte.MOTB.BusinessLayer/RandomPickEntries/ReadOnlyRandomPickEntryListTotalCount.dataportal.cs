using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.RandomPickEntries;
using Ignyte.MOTB.DataAccess.RandomPickEntries.Query;

namespace Ignyte.MOTB.BusinessLayer.RandomPickEntries;

public partial class ReadOnlyRandomPickEntryListTotalCount
{
    [Fetch]
    private void Fetch(RandomPickEntryListQueryPageObjectCriteria criteria, [Inject] IRandomPickEntryDal dal)
    {
        if (criteria.RandomPickEntryListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.RandomPickEntryListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IRandomPickEntryDal dal)
    {
        var myData = JsonSerializer.Deserialize<RandomPickEntryListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
