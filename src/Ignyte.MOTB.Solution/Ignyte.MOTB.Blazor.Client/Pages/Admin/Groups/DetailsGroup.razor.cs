using Ignyte.MOTB.RazorComponents.RenderModeElements;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups
{
    public partial class DetailsGroup : ComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                await vm.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
            }
        }
    }
}
