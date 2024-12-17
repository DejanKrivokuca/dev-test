using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.DataAccess.Teams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Telerik.Blazor.Components;


namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Teams
{
    public partial class EditTeam : CustomComponentBase
    {
        [Inject] private ILogger<EditTeam>? Logger { get; set; }
        [Parameter] public Guid? Key { get; set; }
        [CascadingParameter] private Task<AuthenticationState>? AuthenticationState { get; set; }

        [Parameter] public bool AsComponent { get; set; } = false;
        [Parameter] public EventCallback<MouseEventArgs> OnCancelClickMethod { get; set; }
        [Parameter] public EventCallback<TeamDTO> OnSaveClick { get; set; }


        private string _renderMode = "unknown";
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        public TelerikNotification? NotificationReference { get; set; }
        private PageOperation _currentOperation = PageOperation.Edit;

        private async Task DeleteTeam(Guid? key)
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

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (Key is null)
            {
                await vm.RefreshAsync(() => teamPortal.CreateAsync());
                _currentOperation = PageOperation.Add;
            }
            else
            {
                await vm.RefreshAsync(() => teamPortal.FetchAsync(Key));
                _currentOperation = PageOperation.Edit;
            }
        }

        /// <summary>
        /// Save when edit team is used as component
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private async Task OnSaveClickMethod(MouseEventArgs arg)
        {
            Logger?.LogInformation($"Save clicked with: {arg}");
            Logger?.LogInformation($"Short name: {vm.Model.ShortName}");
            Logger?.LogInformation($"Name: {vm.Model.Name}");
            Logger?.LogInformation($"IsSavable: {vm.Model.IsSavable}");

            var result = new TeamDTO()
            {
                Key = vm.Model.Key,
                Name = vm.Model.Name,
                ShortName = vm.Model.ShortName,
            };

            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vm.Model.CreatedBy = await GetUserName();
                        result.CreatedBy = vm.Model.CreatedBy;
                        await OnSaveClick.InvokeAsync(result);
                        break;
                    case PageOperation.Edit:
                        vm.Model.LastUpdatedBy = await GetUserName();
                        result.LastUpdatedBy = vm.Model.LastUpdatedBy;
                        await OnSaveClick.InvokeAsync(result);
                        break;
                    default:
                        break;
                }

                if (vm.Exception == null)
                {
                    NotificationReference?.ShowInfo($"Team is added. Please click on Save button on the bottom of the page.");
                }
                else
                {
                    NotificationReference?.ShowError($"Team save failed: {vm.ViewModelErrorText}");
                }
            }
            catch
            {
                NotificationReference?.ShowError($"Team save failed: {vm.ViewModelErrorText}");
            }
        }

        /// <summary>
        /// Save when edit team is NOT used as component
        /// </summary>
        /// <returns></returns>
        public async Task ClickSave()
        {
            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vm.Model.CreatedBy = await GetUserName();
                        await vm.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vm.Model.LastUpdatedBy = await GetUserName();
                        await vm.SaveAsync();
                        break;
                    default:
                        break;
                }

                if (vm.Exception == null)
                {
                    NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"/administrator/teams",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    NotificationReference?.ShowError($"Team save failed: {vm.ViewModelErrorText}");
                }
            }
            catch
            {
                NotificationReference?.ShowError($"Team save failed: {vm.ViewModelErrorText}");
            }
        }
    }
}

