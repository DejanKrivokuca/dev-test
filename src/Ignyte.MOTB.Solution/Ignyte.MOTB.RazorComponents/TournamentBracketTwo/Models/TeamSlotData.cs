namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

public class TeamSlotData
{
    public TeamSlotData(bool isTopTeam, Guid? bracketKey, int roundNumber, int virtualGameNumber, bool isWinner)
    {
        IsTopTeam = isTopTeam;
        BracketKey = bracketKey;
        RoundNumber = roundNumber;
        VirtualGameNumber = virtualGameNumber;
        IsWinner = isWinner;
    }

    public bool IsTopTeam { get; set; }
    public Guid? BracketKey { get; set; }
    public int RoundNumber { get; set; }
    public int VirtualGameNumber { get; set; }
    public bool IsWinner { get; set; }
}