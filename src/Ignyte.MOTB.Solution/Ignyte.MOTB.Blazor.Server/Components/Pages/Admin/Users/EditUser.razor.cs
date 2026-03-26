
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public partial class EditUser : CustomComponentBase
    {
        [Parameter]
        public string? username { get; set; }

        [Parameter]
        public Guid? Key { get; set; }

        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private void GoToSecureEdit()
        {
            NavigationManagerInstance.NavigateTo($"/administrator/editusersecure/{vm.Model.Username}");
        }

        private async Task SaveAsync()
        {
            try
            {
                vm.Model.LastUpdatedBy = (await GetUserId()).ToString();
                await vm.SaveAsync();
                //NavigationManagerInstance.NavigateTo($"/administrator/users?successSave=true");
                NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"/administrator/users",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
            }
            catch(Exception ex)
            {
                Logger.LogError("Failed user save: {ExceptionObject}", ex.Message);
                TNS.ShowError(Localizer["Error_UserSaveFailedWithMessage", ex.Message], NotificationTarget.Server);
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
                TNS.ShowError(Localizer["Error_InitializationFailedWithMessage", ex.Message]);
                // Optionally log the error
            }
        }
    }
}
