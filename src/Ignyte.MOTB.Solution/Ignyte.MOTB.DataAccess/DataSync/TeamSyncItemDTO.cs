namespace Ignyte.MOTB.DataAccess.DataSync;

public class TeamSyncItemDTO
{
    public string SourceName { get; set; } = string.Empty;
    public string SourceEspnId { get; set; } = string.Empty;
    public string? SourceLogoUrl { get; set; }
    public string SourceConference { get; set; } = string.Empty;
    public Guid? MotbKey { get; set; }
    public string MotbName { get; set; } = string.Empty;
    public SyncStatus Status { get; set; }
}
