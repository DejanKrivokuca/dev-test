// Models/Game.cs
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

public class GameTwo: Game
{
    public Team? Top { get; set; }
    public Team? Bottom { get; set; }
    public int? TopScore { get; set; }
    public int? BottomScore { get; set; }
    public bool TopIsWinner { get; set; } = false;
    public bool BottomIsWinner { get; set; } = false;
    public bool WinnerSelected { get; set; } = false;
    public bool IsVirtual { get; set; } = false;
    public bool IsBye { get; set; } = false;
    public int VirtualGameNumber { get; set; }

    public bool IsGameForFirstParentTeam { get; set; } = false;
}