
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public partial class EditUser : CustomComponentBase
    {
        [Parameter]
        public string? username { get; set; }

        [Parameter]
        public Guid? Key { get; set; }

        public TelerikNotification? NotificationReference { get; set; }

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
                vm.Model.LastUpdatedBy = await GetUserName();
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
                NotificationReference?.Show(NotificationService.GetNotificationModel(NotificationService.NotificationType.Error,ex.Message));
                StateHasChanged();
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
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await vm.RefreshAsync(() => userPortal.FetchAsync(Key));
        }
    }
}
