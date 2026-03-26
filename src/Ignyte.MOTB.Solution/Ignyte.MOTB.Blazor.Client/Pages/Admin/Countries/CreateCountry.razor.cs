using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Countries
{
    public partial class CreateCountry : CustomComponentBase
    {
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        private string _renderMode = "unknown";
        public bool IsInteractive { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    await vm.RefreshAsync(() => countryPortal.CreateAsync());
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }
        }

        public async void ClickSave()
        {
            try
            {
                vm.Model.CreatedBy = (await GetUserId()).ToString();
                await vm.SaveAsync();

                if (vm.Exception == null)
                {
                    NavigationManagerInstance.NavigateTo("/administrator/countries?success=true");

                    NavigationManagerInstance
                        .NavigateTo(
                            NavigationManagerInstance
                                .GetUriWithQueryParameters($"/administrator/countries",
                                    new Dictionary<string, object?>
                                    {
                                        ["successSave"] = true
                                    }));
                }
                else
                {
                    Logger.LogError($"Country save failed: {vm.ViewModelErrorText}");
                    TNS.ShowError($"Country save failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Country save failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Country save failed: {ex.Message}");
            }
        }
    }
}
