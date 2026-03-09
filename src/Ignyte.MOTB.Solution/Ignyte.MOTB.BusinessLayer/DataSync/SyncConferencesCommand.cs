using Csla;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

[Serializable]
public class SyncConferencesCommand : CommandBase<SyncConferencesCommand>
{
    public static readonly PropertyInfo<string> SeasonProperty = RegisterProperty<string>(nameof(Season));
    public string Season
    {
        get => ReadProperty(SeasonProperty);
        set => LoadProperty(SeasonProperty, value);
    }

    public static readonly PropertyInfo<int> InsertedCountProperty = RegisterProperty<int>(nameof(InsertedCount));
    public int InsertedCount
    {
        get => ReadProperty(InsertedCountProperty);
        private set => LoadProperty(InsertedCountProperty, value);
    }

    public static readonly PropertyInfo<int> UpdatedCountProperty = RegisterProperty<int>(nameof(UpdatedCount));
    public int UpdatedCount
    {
        get => ReadProperty(UpdatedCountProperty);
        private set => LoadProperty(UpdatedCountProperty, value);
    }

    public static readonly PropertyInfo<string> ResultMessageProperty = RegisterProperty<string>(nameof(ResultMessage));
    public string ResultMessage
    {
        get => ReadProperty(ResultMessageProperty);
        private set => LoadProperty(ResultMessageProperty, value);
    }

    [Create]
    [RunLocal]
    private void Create() { }

    [Execute]
    private async Task Execute([Inject] DataAccess.DataSync.IDataSyncDal dal)
    {
        var result = await dal.ExecuteConferenceSyncAsync(Season);
        InsertedCount = result.InsertedCount;
        UpdatedCount = result.UpdatedCount;
        ResultMessage = result.Message;
    }
}
