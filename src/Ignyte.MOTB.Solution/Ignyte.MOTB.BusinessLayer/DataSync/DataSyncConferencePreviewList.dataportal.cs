using Csla;
using Ignyte.MOTB.DataAccess.DataSync;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

public partial class DataSyncConferencePreviewList
{
    [Fetch]
    private async Task Fetch(string season, [Inject] IDataSyncDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
    {
        var preview = await dal.PreviewConferenceSyncAsync(season);
        NewCount = preview.NewCount;
        UpdatedCount = preview.UpdatedCount;
        UnchangedCount = preview.UnchangedCount;

        using (LoadListMode)
        {
            var portal = childPortalFactory.GetPortal<DataSyncConferencePreview>();
            foreach (var item in preview.Items)
                Add(portal.FetchChild(item));
        }
    }
}
