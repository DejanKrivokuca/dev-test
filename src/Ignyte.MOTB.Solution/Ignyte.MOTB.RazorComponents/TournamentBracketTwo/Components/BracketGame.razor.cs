using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketGame : ComponentBase
    {
        [Parameter] public GameTwo Game { get; set; } = default!;
        [Parameter] public string CssClass { get; set; } = "";
        [Parameter] public bool IsInFinalGame { get; set; }

        private Team? Top => Game.Top;
        private Team? Bottom => Game.Bottom;
        private int? TopScore => Game.TopScore;
        private int? BottomScore => Game.BottomScore;

        private string WinnerBigLogo => Game.IsBye ? "winner-logo-big" : "";
    }
}
