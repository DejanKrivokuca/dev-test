using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Messages
{
    public partial class EditMessage : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        public List<Group> listGroups = [];

        private PageOperation _currentOperation = PageOperation.Edit;
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private async Task DeleteMessage(Guid? key)
        {
            if (key == null) return;
            try
            {
                vm.Model.Delete();
                await vm.SaveAsync();

                if (vm.Exception == null)
                {
                    NavigationManagerInstance
                        .NavigateTo(
                            NavigationManagerInstance
                                .GetUriWithQueryParameters($"/administrator/messages",
                                    new Dictionary<string, object?>
                                    {
                                        ["successDelete"] = true
                                    }));
                }
                else
                {
                    Logger.LogError("Message delete failed: {ExceptionObject}", vm.Exception.Message);
                    TNS.ShowError($"Message delete failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Message delete failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Message delete failed: {ex.Message}");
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

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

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
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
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
