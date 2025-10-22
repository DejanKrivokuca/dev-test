using Ignyte.MOTB.RazorComponents.RenderModeElements;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentToTeams
{
    public partial class DetailsTournamentToTeam : ComponentBase
    {
        [Parameter] public Guid? Key { get; set; }
        [CascadingParameter] private Task<AuthenticationState>? AuthenticationState { get; set; }
        [Parameter] public bool AsComponent { get; set; } = false;

        [Parameter] public EventCallback<MouseEventArgs> OnCancelClick { get; set; } 

        private string _renderMode = "unknown";
        public bool IsInteractive { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    await vm.RefreshAsync(() => tournamentToTeamPortal.FetchAsync(Key));
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }
        }
    }
}

