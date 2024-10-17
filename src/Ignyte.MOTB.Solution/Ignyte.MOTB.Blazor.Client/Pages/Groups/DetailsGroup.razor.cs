using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Ignyte.MOTB.Blazor.Client.Pages.Groups
{
    public partial class DetailsGroup : ComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManager.InitializeAsync();
            await vm.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
        }
    }
}
