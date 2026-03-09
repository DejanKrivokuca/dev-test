namespace Ignyte.MOTB.DataLayer.DataSync.Entities;

public class TcBracketTournament
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Season { get; set; } = string.Empty;
    public int? ConferenceId { get; set; }
    public int BracketSize { get; set; }
    public int? Rounds { get; set; }
    public string? Dates { get; set; }
    public string? Location { get; set; }
    public TcConference? Conference { get; set; }
}
