using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.TournamentBracket.Blazor;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket
{
    public partial class TournamentBracketLeftToRight : ComponentBase
    {
        [Parameter, EditorRequired]
        public TournamentCell? TournamentCell { get; set; }

        [Parameter]
        public Dictionary<Enum, EventCallback<object?>> EventsCallbacks { get; set; } = new Dictionary<Enum, EventCallback<object?>>();

        [Parameter]
        public Dictionary<Enum, object> Extensions { get; set; } = new Dictionary<Enum, object>();
    }
}
