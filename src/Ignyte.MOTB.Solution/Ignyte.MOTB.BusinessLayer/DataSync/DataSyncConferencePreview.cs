using Csla;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

[Serializable]
public partial class DataSyncConferencePreview : ReadOnlyBase<DataSyncConferencePreview>
{
    public static readonly PropertyInfo<string> SourceNameProperty = RegisterProperty<string>(c => c.SourceName);
    public string SourceName
    {
        get => GetProperty(SourceNameProperty);
        private set => LoadProperty(SourceNameProperty, value);
    }

    public static readonly PropertyInfo<string> SourceAbbreviationProperty = RegisterProperty<string>(c => c.SourceAbbreviation);
    public string SourceAbbreviation
    {
        get => GetProperty(SourceAbbreviationProperty);
        private set => LoadProperty(SourceAbbreviationProperty, value);
    }

    public static readonly PropertyInfo<string> SourceCategoryProperty = RegisterProperty<string>(c => c.SourceCategory);
    public string SourceCategory
    {
        get => GetProperty(SourceCategoryProperty);
        private set => LoadProperty(SourceCategoryProperty, value);
    }

    public static readonly PropertyInfo<string> SourceEspnIdProperty = RegisterProperty<string>(c => c.SourceEspnId);
    public string SourceEspnId
    {
        get => GetProperty(SourceEspnIdProperty);
        private set => LoadProperty(SourceEspnIdProperty, value);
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
