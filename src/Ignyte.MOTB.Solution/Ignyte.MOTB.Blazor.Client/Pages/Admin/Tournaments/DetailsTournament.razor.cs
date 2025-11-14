using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Tournaments
{
    public partial class DetailsTournament : ComponentBase
    {
        [Parameter] public Guid? Key { get; set; }

        [CascadingParameter] private Task<AuthenticationState>? AuthenticationState { get; set; }

        private string _renderMode = "unknown";
        private bool IsInteractive { get; set; }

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

                    await vm.RefreshAsync(() => tournamentPortal.FetchAsync(Key));
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"{Localizer["Error_InitializationFailed"]}: {ex.Message}");
                // Optionally log the error
            }
        }
    }
}
