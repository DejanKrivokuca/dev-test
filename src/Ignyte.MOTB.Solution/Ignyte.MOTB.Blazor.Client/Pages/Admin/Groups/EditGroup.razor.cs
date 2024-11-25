using Ignyte.MOTB.Blazor.Client.RenderModeElements;
using Ignyte.MOTB.BusinessLayer.Groups;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups
{
    public partial class EditGroup : ComponentBase
    {
        public List<Group> listGroups = new List<Group>();
        public string WarningMessage { get; set; } = "";

        [Parameter]
        public Guid? Key { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }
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

            vm.Saved += () => NavigationManagerInstance.NavigateTo("/administrator/groups");
            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            listGroups = (await groupListPortal.FetchAsync()).ToList();

            if (Key is null)
            {
                await vm.RefreshAsync(() => groupEditPortal.CreateAsync());
            }
            else
            {
                await vm.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
            }
        }

        public void clickSave()
        {
            if (listGroups.Any(group => group.ShortName == vm.Model.ShortName))
            {
                WarningMessage = $"The ShortName '{vm.Model.ShortName}' already exists.";
                return;
            }
            else
            {
                vm.SaveAsync();
                WarningMessage = string.Empty;
            }
        }
    }
}