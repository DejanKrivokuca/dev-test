namespace Ignyte.MOTB.DataAccess.DataSync;

public class ConferenceSyncItemDTO
{
    public string SourceName { get; set; } = string.Empty;
    public string SourceAbbreviation { get; set; } = string.Empty;
    public string SourceCategory { get; set; } = string.Empty;
    public string SourceEspnId { get; set; } = string.Empty;
    public Guid? MotbKey { get; set; }
    public string MotbName { get; set; } = string.Empty;
    public SyncStatus Status { get; set; }
}
