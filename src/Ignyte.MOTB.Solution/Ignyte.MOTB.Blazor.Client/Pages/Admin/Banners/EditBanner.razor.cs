using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Banners
{
    public partial class EditBanner : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }
        
        private string _renderMode = "unknown";
        public bool IsInteractive { get; set; }

        private async Task DeleteBanner(Guid? key)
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
                            .GetUriWithQueryParameters($"/administrator/banners",
                                new Dictionary<string, object?>
                                {
                                    ["successDelete"] = true
                                }));
                }
                else
                {
                    Logger.LogError("Banners delete failed: {ExceptionObject}", vm.Exception.Message);
                    TNS.ShowError($"Banners delete failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Banners delete failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Banners delete failed: {ex.Message}");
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
                            .GetUriWithQueryParameters($"/administrator/banners",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    Logger.LogError("Banners save failed: {ExceptionObject}", vm.Exception.Message);
                    TNS.ShowError($"Banners save failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Banners save failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Banners save failed: {ex.Message}");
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
                            await vm.RefreshAsync(() => bannerPortal.FetchAsync(Key));
            }
        }
    }
}

