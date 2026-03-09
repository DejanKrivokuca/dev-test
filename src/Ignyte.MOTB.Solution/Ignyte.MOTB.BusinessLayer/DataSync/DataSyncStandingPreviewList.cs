using Csla;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

[Serializable]
public partial class DataSyncStandingPreviewList : ReadOnlyListBase<DataSyncStandingPreviewList, DataSyncStandingPreview>
{
    public int NewCount { get; private set; }
    public int UpdatedCount { get; private set; }
    public int UnchangedCount { get; private set; }
}
