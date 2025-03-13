using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Messages
{
    public partial class EditMessage : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        public List<Group> listGroups = new List<Group>();
        public Guid messageBoardKey = Guid.Empty;

        private PageOperation _currentOperation = PageOperation.Edit;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private async Task DeleteMessage(Guid? key)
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
                listGroups = (await groupListPortal.FetchAsync()).ToList();
                await vm.RefreshAsync(() => messageEditPortal.CreateAsync());
                _currentOperation = PageOperation.Add;
            }
            else
            {
                await vm.RefreshAsync(() => messageEditPortal.FetchAsync(Key));
                _currentOperation = PageOperation.Edit;
            }
                
        }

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
                            .GetUriWithQueryParameters($"/administrator/messages",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    Logger.LogError("Message save failed: {ExceptionObject}", vm.ViewModelErrorText);
                    TNS.ShowError($"Message save failed: {vm.ViewModelErrorText}");
                }
            }
            catch(Exception ex)
            {
                Logger.LogError("Message save failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Message save failed: {ex.Message}");
            }
        }
    }
}
