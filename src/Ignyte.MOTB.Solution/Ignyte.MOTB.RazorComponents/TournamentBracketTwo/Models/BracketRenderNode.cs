using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

public class BracketRenderNode
{
    public required GameTwo Game { get; set; }
    public required string TopSlot { get; set; }
    public required string BottomSlot { get; set; }
    public bool IsGameForParentTopTeam { get; set; }
    public bool IsFinal { get; set; }
    public int RoundNumber { get; set; }
    public int VirtualGameNumber { get; set; }
    public required string CssClass { get; set; }

    public required string WinnerBigLogo { get; set; }
    public bool IsBye { get; set; }

    public Team? Top { get; set; }
    public Team? Bottom { get; set; }

    public int? TopScore { get; set; }
    public int? BottomScore { get; set; }

    public bool TopIsWinner { get; set; }
    public bool BottomIsWinner { get; set; }
    public bool WinnerSelected { get; set; }
}