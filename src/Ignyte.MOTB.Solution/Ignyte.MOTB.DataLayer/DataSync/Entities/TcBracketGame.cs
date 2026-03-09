namespace Ignyte.MOTB.DataLayer.DataSync.Entities;

public class TcBracketGame
{
    public int Id { get; set; }
    public int BracketTournamentId { get; set; }
    public int RoundNumber { get; set; }
    public int GameNumber { get; set; }
    public int? Team1Id { get; set; }
    public int? Team2Id { get; set; }
    public int? WinnerId { get; set; }
    public int? Team1Score { get; set; }
    public int? Team2Score { get; set; }
    public int? Seed1 { get; set; }
    public int? Seed2 { get; set; }
    public string? EspnGameId { get; set; }
    public TcBracketTournament BracketTournament { get; set; } = null!;
    public TcTeam? Team1 { get; set; }
    public TcTeam? Team2 { get; set; }
    public TcTeam? Winner { get; set; }
}
