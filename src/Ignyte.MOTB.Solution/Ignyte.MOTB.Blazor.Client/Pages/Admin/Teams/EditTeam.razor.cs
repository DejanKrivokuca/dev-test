using System.Diagnostics;
using Ignyte.MOTB.DataAccess.Teams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Teams
{
    public partial class EditTeam : ComponentBase
    {
        [Inject] private ILogger<EditTeam>? Logger { get; set; }
        [Parameter] public Guid? Key { get; set; }
        [CascadingParameter] private Task<AuthenticationState>? AuthenticationState { get; set; }

        [Parameter] public bool AsComponent { get; set; } = false;
        [Parameter] public EventCallback<MouseEventArgs> OnCancelClickMethod { get; set; } 
        [Parameter] public EventCallback<TeamDTO> OnSaveClick{ get; set; } 
        

        private string _renderMode = "unknown";
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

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

            vm.Saved += () =>
            {
                if (!AsComponent)
                {
                    NavigationManagerInstance.NavigateTo("/administrator/teams");
                }
            };
            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (Key is null)
                await vm.RefreshAsync(() => teamPortal.CreateAsync());
            else
                await vm.RefreshAsync(() => teamPortal.FetchAsync(Key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private Task OnSaveClickMethod(MouseEventArgs arg)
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

            return OnSaveClick.InvokeAsync(result);
        }
    }
}

