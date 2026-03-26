
using System.Security.Claims;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class EditUserPublic : ComponentBase
    {
        [Parameter]
        public string? username { get; set; }

        [Parameter]
        public Guid? Key { get; set; } public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        [Inject]
        private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;

        private void GoToSecureEdit()
        {
            NavigationManagerInstance.NavigateTo($"/editusersecure/{vm.Model.Username}");
        }

        private async Task SaveAsync()
        {
            try
            {
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var currentUserGuid = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
                vm.Model.LastUpdatedBy = currentUserGuid;
                await vm.SaveAsync();

                if (vm.Exception == null)
                {
                    NavigationManagerInstance
                        .NavigateTo(
                            NavigationManagerInstance
                                .GetUriWithQueryParameters($"/login",
                                    new Dictionary<string, object?>
                                    {
                                        ["successSave"] = true
                                    }));
                }
                else
                {
                    Logger.LogError("User save failed: {ExceptionObject}", vm.ViewModelErrorText);
                    TNS.ShowError($"{Localizer["Error_UserSaveFailed"]}: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                TNS.ShowError(ex.Message);
                StateHasChanged();
            }
        }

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
                    await vm.RefreshAsync(() => userPortal.FetchAsync(Key));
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
