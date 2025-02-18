using Ignyte.AddressDataTree;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Ignyte.MOTB.RazorComponents.TournamentBracket.PageBases;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.TournamentBrackets
{

    public partial class TournamentBracket : TournamentBracketPageBase
    {
        protected void OnTeamBoxClicked((HierarchyCell team, Address address, MouseEventArgs mouseEventArgs) value)
        {
        }

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();
            await vm.RefreshAsync(() => groupJoinOfficialPortal.FetchAsync(Key));
            await base.OnInitializedAsync();
        }
    }
}
