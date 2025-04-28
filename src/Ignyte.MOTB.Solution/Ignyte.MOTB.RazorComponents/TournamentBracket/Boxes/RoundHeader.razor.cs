using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.Boxes
{
    public partial class RoundHeader : Ignyte.TournamentBracket.Blazor.View.BoxesBase.RoundHeaderBase<BracketRoundData>
    {
        [Parameter, EditorRequired]
        public int Height { get; set; }

        [Parameter, EditorRequired]
        public int Width { get; set; }

        [Parameter, EditorRequired]
        public int Left { get; set; }
    }
}
