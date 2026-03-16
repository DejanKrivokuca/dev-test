using System.Text.Json;
using Csla;
using Ignyte.MOTB.DataAccess.LogViewer;
using Ignyte.MOTB.DataAccess.LogViewer.Query;

namespace Ignyte.MOTB.BusinessLayer.LogViewer;

public partial class ReadOnlyLogListTotalCount
{
    [Fetch]
    private void Fetch(string jsonData, [Inject] ILogDal dal)
    {
        var myData = JsonSerializer.Deserialize<LogListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
