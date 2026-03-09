namespace Ignyte.MOTB.DataLayer.DataSync.Entities;

public class TcGame
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Season { get; set; } = string.Empty;
    public int HomeTeamId { get; set; }
    public int AwayTeamId { get; set; }
    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsConferenceGame { get; set; }
    public string EspnGameId { get; set; } = string.Empty;
    public int Phase { get; set; }
    public string? CompetitionTypeAbbreviation { get; set; }
    public string? CompetitionTypeId { get; set; }
    public TcTeam HomeTeam { get; set; } = null!;
    public TcTeam AwayTeam { get; set; } = null!;
}
