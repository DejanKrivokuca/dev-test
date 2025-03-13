using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Settings
{
    public partial class CreateSetting : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        private string _renderMode = "unknown";
        public bool IsInteractive { get; set; }

        private async Task DeleteSetting(Guid? key)
        {
            if (key == null) return;
            vm.Model.Delete();
            await vm.SaveAsync();
        }

        public async Task ClickSave()
        {
            try
            {
                vm.Model.CreatedBy = await GetUserName();
                await vm.SaveAsync();

                if (vm.Exception == null)
                {
                    NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"/administrator/settings",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    Logger.LogError("Settings save failed: {ExceptionObject}", vm.Exception.Message);
                    TNS.ShowError($"Setting save failed: {vm.ViewModelErrorText}");
                }
            }
            catch(Exception ex)
            {
                Logger.LogError("Settings save failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Setting create failed: {ex.Message}");
            }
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
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await vm.RefreshAsync(() => settingPortal.CreateAsync());
        }
    }
}
