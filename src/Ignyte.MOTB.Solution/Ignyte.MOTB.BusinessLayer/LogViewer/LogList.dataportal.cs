using System.Text.Json;
using Csla;
using Ignyte.MOTB.DataAccess.LogViewer;
using Ignyte.MOTB.DataAccess.LogViewer.Query;

namespace Ignyte.MOTB.BusinessLayer.LogViewer;

public partial class LogList
{
    [Fetch]
    private void Fetch(string jsonData, string emptyElement, [Inject] ILogDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
    {
        using (LoadListMode)
        {
            var portal = childPortalFactory.GetPortal<LogItem>();
            var myData = JsonSerializer.Deserialize<LogListQueryPageObject>(jsonData);
            if (myData == null) return;
            var list = dal.FetchPaged(myData);

            foreach (var item in list)
                Add(portal.FetchChild(item));
        }
    }
}
