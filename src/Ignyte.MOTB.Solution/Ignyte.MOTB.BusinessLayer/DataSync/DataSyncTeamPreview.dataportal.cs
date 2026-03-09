using Csla;
using Ignyte.MOTB.DataAccess.DataSync;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

public partial class DataSyncTeamPreview
{
    [FetchChild]
    private void Fetch(TeamSyncItemDTO data)
    {
        SourceName = data.SourceName;
        SourceEspnId = data.SourceEspnId;
        SourceLogoUrl = data.SourceLogoUrl;
        SourceConference = data.SourceConference;
        MotbKey = data.MotbKey;
        MotbName = data.MotbName;
        SyncStatus = data.Status.ToString();
    }
}
