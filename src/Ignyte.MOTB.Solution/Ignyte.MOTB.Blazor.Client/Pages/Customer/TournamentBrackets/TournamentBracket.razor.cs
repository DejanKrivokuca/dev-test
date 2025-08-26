using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.TournamentBrackets
{

    public partial class TournamentBracket : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }
    }
}
