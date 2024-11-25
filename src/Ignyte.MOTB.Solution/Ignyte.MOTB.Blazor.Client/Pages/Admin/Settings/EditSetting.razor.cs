using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Settings
{
    public partial class EditSetting : ComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        
        private string _renderMode = "unknown";
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        private string _currentOperation = "Edit";

        private async Task DeleteSetting(Guid? key)
        {
            if (key == null) return;
            vm.Model.Delete();
            await vm.SaveAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    if (localRenderMode is RenderModes.ServerInteractive)
                    {
                        StateHasChanged();
                    }
                }
            }

            return Task.CompletedTask;
        }

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.Saved += () => NavigationManagerInstance.NavigateTo("/administrator/settings");
            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (Key is null)
            {
                await vm.RefreshAsync(() => settingPortal.CreateAsync());
                _currentOperation = "Add";
            }
            else
            {
                await vm.RefreshAsync(() => settingPortal.FetchAsync(Key));
                _currentOperation = "Edit";
            }
        }
    }
}
