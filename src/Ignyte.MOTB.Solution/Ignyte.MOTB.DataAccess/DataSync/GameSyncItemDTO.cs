namespace Ignyte.MOTB.DataAccess.DataSync;

public class GameSyncItemDTO
{
    public string TournamentName { get; set; } = string.Empty;
    public string SourceHomeTeam { get; set; } = string.Empty;
    public string SourceAwayTeam { get; set; } = string.Empty;
    public int? SourceHomeScore { get; set; }
    public int? SourceAwayScore { get; set; }
    public string SourceEspnGameId { get; set; } = string.Empty;
    public DateTime? SourceDate { get; set; }
    public int? MotbRoundNumber { get; set; }
    public int? MotbGameNumber { get; set; }
    public string MotbTeam1 { get; set; } = string.Empty;
    public string MotbTeam2 { get; set; } = string.Empty;
    public int? MotbTeam1Score { get; set; }
    public int? MotbTeam2Score { get; set; }
    public string? MotbWinner { get; set; }
    public Guid? MotbGameKey { get; set; }
    public SyncStatus Status { get; set; }
}
