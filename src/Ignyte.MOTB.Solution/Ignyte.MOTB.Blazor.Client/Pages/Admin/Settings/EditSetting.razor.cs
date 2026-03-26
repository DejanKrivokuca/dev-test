using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;
using Exception = System.Exception;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Settings
{
    public partial class EditSetting : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        private string _renderMode = "unknown";
        public bool IsInteractive { get; set; }

        private async Task DeleteSetting(Guid? key)
        {
            if (key == null) return;


            try
            {
                vm.Model.Delete();
                await vm.SaveAsync();

                if (vm.Exception == null)
                {
                    NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"/administrator/settings",
                                new Dictionary<string, object?>
                                {
                                    ["successDelete"] = true
                                }));
                }
                else
                {
                    Logger.LogError("Settings delete failed: {ExceptionObject}", vm.Exception.Message);
                    TNS.ShowError($"Settings delete failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Settings delete failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Setting delete failed: {ex.Message}");
            }
        }

        public async Task ClickSave()
        {
            try
            {
                vm.Model.LastUpdatedBy = (await GetUserId()).ToString();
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
                    TNS.ShowError($"Settings save failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Settings save failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Setting save failed: {ex.Message}");
            }
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                await vm.RefreshAsync(() => settingPortal.FetchAsync(Key));
            }
        }
    }
}
