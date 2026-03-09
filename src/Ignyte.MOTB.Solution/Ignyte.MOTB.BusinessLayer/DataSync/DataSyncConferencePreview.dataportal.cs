using Csla;
using Ignyte.MOTB.DataAccess.DataSync;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

public partial class DataSyncConferencePreview
{
    [FetchChild]
    private void Fetch(ConferenceSyncItemDTO data)
    {
        SourceName = data.SourceName;
        SourceAbbreviation = data.SourceAbbreviation;
        SourceCategory = data.SourceCategory;
        SourceEspnId = data.SourceEspnId;
        MotbKey = data.MotbKey;
        MotbName = data.MotbName;
        SyncStatus = data.Status.ToString();
    }
}
