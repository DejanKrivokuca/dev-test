namespace Ignyte.MOTB.DataAccess.DataSync;

public class DataSyncPreviewDTO<T>
{
    public int NewCount { get; set; }
    public int UpdatedCount { get; set; }
    public int UnchangedCount { get; set; }
    public List<T> Items { get; set; } = [];
}
