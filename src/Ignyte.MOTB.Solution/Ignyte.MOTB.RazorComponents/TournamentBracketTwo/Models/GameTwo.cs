// Models/Game.cs
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

public class GameTwo: Game
{
    public TeamTwo? Top { get; init; }
    public TeamTwo? Bottom { get; init; }
    public int? TopScore { get; init; }
    public int? BottomScore { get; init; }
    public bool TopIsWinner { get; set; } = false;
    public bool BottomIsWinner { get; set; } = false;
    public bool WinnerSelected { get; set; } = false;
    public bool IsVirtual { get; set; } = false;
    public bool IsBye { get; set; } = false;
    public int VirtualGameNumber { get; set; } 
}