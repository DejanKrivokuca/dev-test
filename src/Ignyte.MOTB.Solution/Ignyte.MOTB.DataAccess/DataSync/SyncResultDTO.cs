namespace Ignyte.MOTB.DataAccess.DataSync;

public class SyncResultDTO
{
    public int InsertedCount { get; set; }
    public int UpdatedCount { get; set; }
    public string Message { get; set; } = string.Empty;
}
