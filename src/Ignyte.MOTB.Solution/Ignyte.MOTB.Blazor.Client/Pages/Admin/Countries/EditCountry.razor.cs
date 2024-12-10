using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Telerik.Blazor;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents;
using Ignyte.MOTB.DataAccess.Settings.Model;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Countries
{
    public partial class EditCountry : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }
        public TelerikNotification? NotificationReference { get; set; }

        private string _renderMode = "unknown";
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        private Operation _currentOperation = Operation.Edit;
        private enum Operation { Add, Edit }

        private async Task DeleteCountry(Guid? key)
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

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (Key is null)
            {
                await vm.RefreshAsync(() => countryPortal.CreateAsync());
                _currentOperation = Operation.Add;
            }
            else
            {
                await vm.RefreshAsync(() => countryPortal.FetchAsync(Key));
                _currentOperation = Operation.Edit;
            }
        }

        public async void clickSave()
        {
            try
            {
                switch (_currentOperation)
                {
                    case Operation.Add:
                        vm.Model.CreatedBy = await GetUserName();
                        await vm.SaveAsync();
                        break;
                    case Operation.Edit:
                        vm.Model.LastUpdatedBy = await GetUserName();
                        await vm.SaveAsync();
                        break;
                    default:
                        break;
                }

                if (vm.Exception == null)
                {
                    NavigationManagerInstance.NavigateTo("/administrator/countries?success=true");
                }
                else
                {
                    var message = new NotificationModel() { Text = $"Country save failied:{vm.ViewModelErrorText}", ThemeColor = ThemeConstants.Notification.ThemeColor.Error };
                    NotificationReference?.Show(message);
                }
            }
            catch
            {
                var message = new NotificationModel() { Text = $"Country save failied:{vm.ViewModelErrorText}", ThemeColor = ThemeConstants.Notification.ThemeColor.Error };
                NotificationReference?.Show(message);
            }
        }
    }
}
