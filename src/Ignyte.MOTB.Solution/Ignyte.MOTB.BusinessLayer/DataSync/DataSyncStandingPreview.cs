using Csla;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

[Serializable]
public partial class DataSyncStandingPreview : ReadOnlyBase<DataSyncStandingPreview>
{
    public static readonly PropertyInfo<string> SourceTeamNameProperty = RegisterProperty<string>(c => c.SourceTeamName);
    public string SourceTeamName
    {
        get => GetProperty(SourceTeamNameProperty);
        private set => LoadProperty(SourceTeamNameProperty, value);
    }

    public static readonly PropertyInfo<string> SourceConferenceProperty = RegisterProperty<string>(c => c.SourceConference);
    public string SourceConference
    {
        get => GetProperty(SourceConferenceProperty);
        private set => LoadProperty(SourceConferenceProperty, value);
    }

    public static readonly PropertyInfo<string> SourceOverallRecordProperty = RegisterProperty<string>(c => c.SourceOverallRecord);
    public string SourceOverallRecord
    {
        get => GetProperty(SourceOverallRecordProperty);
        private set => LoadProperty(SourceOverallRecordProperty, value);
    }

    public static readonly PropertyInfo<string> SourceConferenceRecordProperty = RegisterProperty<string>(c => c.SourceConferenceRecord);
    public string SourceConferenceRecord
    {
        get => GetProperty(SourceConferenceRecordProperty);
        private set => LoadProperty(SourceConferenceRecordProperty, value);
    }

    public static readonly PropertyInfo<int?> SourceConferenceRankProperty = RegisterProperty<int?>(c => c.SourceConferenceRank);
    public int? SourceConferenceRank
    {
        get => GetProperty(SourceConferenceRankProperty);
        private set => LoadProperty(SourceConferenceRankProperty, value);
    }

    public static readonly PropertyInfo<string> MotbOverallRecordProperty = RegisterProperty<string>(c => c.MotbOverallRecord);
    public string MotbOverallRecord
    {
        get => GetProperty(MotbOverallRecordProperty);
        private set => LoadProperty(MotbOverallRecordProperty, value);
    }

    public static readonly PropertyInfo<string> MotbConferenceRecordProperty = RegisterProperty<string>(c => c.MotbConferenceRecord);
    public string MotbConferenceRecord
    {
        get => GetProperty(MotbConferenceRecordProperty);
        private set => LoadProperty(MotbConferenceRecordProperty, value);
    }

    public static readonly PropertyInfo<int> MotbSeedProperty = RegisterProperty<int>(c => c.MotbSeed);
    public int MotbSeed
    {
        get => GetProperty(MotbSeedProperty);
        private set => LoadProperty(MotbSeedProperty, value);
    }

    public static readonly PropertyInfo<string> SyncStatusProperty = RegisterProperty<string>(c => c.SyncStatus);
    public string SyncStatus
    {
        get => GetProperty(SyncStatusProperty);
        private set => LoadProperty(SyncStatusProperty, value);
    }
}
