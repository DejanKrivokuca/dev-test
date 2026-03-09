using Csla;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

[Serializable]
public partial class DataSyncConferencePreviewList : ReadOnlyListBase<DataSyncConferencePreviewList, DataSyncConferencePreview>
{
    public int NewCount { get; private set; }
    public int UpdatedCount { get; private set; }
    public int UnchangedCount { get; private set; }
}
