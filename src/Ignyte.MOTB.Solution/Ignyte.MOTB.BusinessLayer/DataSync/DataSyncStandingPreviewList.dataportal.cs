using Csla;
using Ignyte.MOTB.DataAccess.DataSync;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

public partial class DataSyncStandingPreviewList
{
    [Fetch]
    private async Task Fetch(string season, [Inject] IDataSyncDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
    {
        var preview = await dal.PreviewStandingSyncAsync(season);
        NewCount = preview.NewCount;
        UpdatedCount = preview.UpdatedCount;
        UnchangedCount = preview.UnchangedCount;

        using (LoadListMode)
        {
            var portal = childPortalFactory.GetPortal<DataSyncStandingPreview>();
            foreach (var item in preview.Items)
                Add(portal.FetchChild(item));
        }
    }
}
