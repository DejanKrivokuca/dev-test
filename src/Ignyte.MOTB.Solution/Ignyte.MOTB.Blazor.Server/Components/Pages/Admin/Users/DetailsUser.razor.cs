using Ignyte.MOTB.RazorComponents.RenderModeElements;

using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public partial class DetailsUser : ComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    await vm.RefreshAsync(() => userPortal.FetchAsync(Key));
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError(Localizer["Error_InitializationFailedWithMessage", ex.Message]);
                // Optionally log the error
            }
        }
    }
}
