namespace Ignyte.MOTB.DataAccess.DataSync;

public class StandingSyncItemDTO
{
    public string SourceTeamName { get; set; } = string.Empty;
    public string SourceConference { get; set; } = string.Empty;
    public string SourceOverallRecord { get; set; } = string.Empty;
    public string SourceConferenceRecord { get; set; } = string.Empty;
    public int? SourceConferenceRank { get; set; }
    public Guid? MotbTournamentToTeamKey { get; set; }
    public string MotbOverallRecord { get; set; } = string.Empty;
    public string MotbConferenceRecord { get; set; } = string.Empty;
    public int MotbSeed { get; set; }
    public SyncStatus Status { get; set; }
}
