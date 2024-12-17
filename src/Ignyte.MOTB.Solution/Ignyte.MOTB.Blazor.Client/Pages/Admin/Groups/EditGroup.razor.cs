using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups
{
    public partial class EditGroup : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        public List<Group> listGroups = new List<Group>();

        public TelerikNotification? NotificationReference { get; set; }
        private PageOperation _currentOperation = PageOperation.Edit;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private async Task DeleteGroup(Guid? key)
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
            listGroups = (await groupListPortal.FetchAsync()).ToList();

            if (Key is null)
            {
                await vm.RefreshAsync(() => groupEditPortal.CreateAsync());
                _currentOperation = PageOperation.Add;
            }
            else
            {
                await vm.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
                _currentOperation = PageOperation.Edit;
            }
        }

        public async Task ClickSave()
        {
            if (listGroups.Any(group => group.ShortName == vm.Model.ShortName))
            {
                NotificationReference?.ShowError($"The ShortName '{vm.Model.ShortName}' already exists.");
            }
            else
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
                                .GetUriWithQueryParameters($"/administrator/groups",
                                    new Dictionary<string, object?>
                                    {
                                        ["successSave"] = true
                                    }));
                    }
                    else
                    {
                        NotificationReference?.ShowError($"Group save failed: {vm.ViewModelErrorText}");
                    }
                }
                catch
                {
                    NotificationReference?.ShowError($"Group save failed: {vm.ViewModelErrorText}");
                }
            }
        }
    }
}