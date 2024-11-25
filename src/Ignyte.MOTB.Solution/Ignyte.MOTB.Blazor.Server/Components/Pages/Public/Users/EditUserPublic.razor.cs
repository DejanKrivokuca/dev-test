
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class EditUserPublic : ComponentBase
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
            NavigationManagerInstance.NavigateTo($"/editusersecure/{vm.Model.Username}");
        }

        private async Task SaveAsync()
        {
            try
            {
                await vm.SaveAsync();
                NotificationReference?.Show(NotificationService.GetNotificationModel(NotificationService.NotificationType.Success, "User saved"));
                StateHasChanged();
                await Task.Delay(5000);
                NavigationManagerInstance.NavigateTo($"/login");
            }
            catch(Exception ex)
            {
                NotificationReference?.Show(NotificationService.GetNotificationModel(NotificationService.NotificationType.Error, ex.Message));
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
