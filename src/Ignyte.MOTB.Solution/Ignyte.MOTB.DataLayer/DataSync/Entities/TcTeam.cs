namespace Ignyte.MOTB.DataLayer.DataSync.Entities;

public class TcTeam
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mascot { get; set; }
    public string EspnId { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public int ConferenceId { get; set; }
    public TcConference Conference { get; set; } = null!;
}
