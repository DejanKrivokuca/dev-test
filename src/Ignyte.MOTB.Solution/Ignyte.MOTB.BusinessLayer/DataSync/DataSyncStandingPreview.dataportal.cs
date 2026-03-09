using Csla;
using Ignyte.MOTB.DataAccess.DataSync;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

public partial class DataSyncStandingPreview
{
    [FetchChild]
    private void Fetch(StandingSyncItemDTO data)
    {
        SourceTeamName = data.SourceTeamName;
        SourceConference = data.SourceConference;
        SourceOverallRecord = data.SourceOverallRecord;
        SourceConferenceRecord = data.SourceConferenceRecord;
        SourceConferenceRank = data.SourceConferenceRank;
        MotbOverallRecord = data.MotbOverallRecord;
        MotbConferenceRecord = data.MotbConferenceRecord;
        MotbSeed = data.MotbSeed;
        SyncStatus = data.Status.ToString();
    }
}
