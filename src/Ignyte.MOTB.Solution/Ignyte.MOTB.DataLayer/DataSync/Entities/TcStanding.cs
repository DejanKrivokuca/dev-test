namespace Ignyte.MOTB.DataLayer.DataSync.Entities;

public class TcStanding
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public string Season { get; set; } = string.Empty;
    public int ConferenceWins { get; set; }
    public int ConferenceLosses { get; set; }
    public int OverallWins { get; set; }
    public int OverallLosses { get; set; }
    public int? ConferenceRank { get; set; }
    public int? ConferenceId { get; set; }
    public TcTeam Team { get; set; } = null!;
    public TcConference? Conference { get; set; }
}
