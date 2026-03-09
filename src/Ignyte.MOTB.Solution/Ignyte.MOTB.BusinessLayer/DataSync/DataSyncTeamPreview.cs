using Csla;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

[Serializable]
public partial class DataSyncTeamPreview : ReadOnlyBase<DataSyncTeamPreview>
{
    public static readonly PropertyInfo<string> SourceNameProperty = RegisterProperty<string>(c => c.SourceName);
    public string SourceName
    {
        get => GetProperty(SourceNameProperty);
        private set => LoadProperty(SourceNameProperty, value);
    }

    public static readonly PropertyInfo<string> SourceEspnIdProperty = RegisterProperty<string>(c => c.SourceEspnId);
    public string SourceEspnId
    {
        get => GetProperty(SourceEspnIdProperty);
        private set => LoadProperty(SourceEspnIdProperty, value);
    }

    public static readonly PropertyInfo<string?> SourceLogoUrlProperty = RegisterProperty<string?>(c => c.SourceLogoUrl);
    public string? SourceLogoUrl
    {
        get => GetProperty(SourceLogoUrlProperty);
        private set => LoadProperty(SourceLogoUrlProperty, value);
    }

    public static readonly PropertyInfo<string> SourceConferenceProperty = RegisterProperty<string>(c => c.SourceConference);
    public string SourceConference
    {
        get => GetProperty(SourceConferenceProperty);
        private set => LoadProperty(SourceConferenceProperty, value);
    }

    public static readonly PropertyInfo<Guid?> MotbKeyProperty = RegisterProperty<Guid?>(c => c.MotbKey);
    public Guid? MotbKey
    {
        get => GetProperty(MotbKeyProperty);
        private set => LoadProperty(MotbKeyProperty, value);
    }

    public static readonly PropertyInfo<string> MotbNameProperty = RegisterProperty<string>(c => c.MotbName);
    public string MotbName
    {
        get => GetProperty(MotbNameProperty);
        private set => LoadProperty(MotbNameProperty, value);
    }

    public static readonly PropertyInfo<string> SyncStatusProperty = RegisterProperty<string>(c => c.SyncStatus);
    public string SyncStatus
    {
        get => GetProperty(SyncStatusProperty);
        private set => LoadProperty(SyncStatusProperty, value);
    }
}
