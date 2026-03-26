using Ignyte.MOTB.BusinessLayer.Conferences;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Conferences
{
    public partial class EditConference : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }
        [CascadingParameter] private Task<AuthenticationState>? AuthenticationState { get; set; }

        [Parameter] public bool AsComponent { get; set; } = false;

        private string _renderMode = "unknown";
        public bool IsInteractive { get; set; }

        private PageOperation _currentOperation = PageOperation.Edit;

        private async Task DeleteConference()
        {
            try
            {
                if (vmConference.Model != null)
                {
                    vmConference.Model.Delete();
                    await vmConference.SaveAsync();

                    if (vmConference.Exception == null)
                    {
                        TNS.ShowSuccess("Successfully deleted conference");
                        NavigationManagerInstance
                            .NavigateTo(
                                NavigationManagerInstance
                                    .GetUriWithQueryParameters($"/administrator/conferences",
                                        new Dictionary<string, object?>
                                        {
                                            ["successDelete"] = true
                                        }));
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmConference.ViewModelErrorText);
                        TNS.ShowError($"Delete failed. {vmConference.ViewModelErrorText}");
                    }
                }
                else
                {
                    Logger.LogError("Delete failed. Element not in list");
                    TNS.ShowError($"Delete failed. Element not in list");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError($"Delete failed: {ex.Message}");
            }
        }

        protected override async Task OnInitializedAsync()
        {
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vmConference.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                if (Key is null)
                {
                    await vmConference.RefreshAsync(() => conferencePortal.CreateAsync());
                    _currentOperation = PageOperation.Add;
                }
                else
                {
                    await vmConference.RefreshAsync(() => conferencePortal.FetchAsync(Key));
                    _currentOperation = PageOperation.Edit;
                }
            }
        }

        public async Task ClickSave()
        {
            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vmConference.Model.CreatedBy = (await GetUserId()).ToString();
                        await vmConference.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vmConference.Model.LastUpdatedBy = (await GetUserId()).ToString();
                        await vmConference.SaveAsync();
                        break;
                    default:
                        break;
                }

                if (vmConference.Exception == null)
                {
                    NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"/administrator/conferences",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    Logger.LogError("Conference save failed: {ExceptionObject}", vmConference.ViewModelErrorText);
                    TNS.ShowError($"Conference save failed: {vmConference.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Conference save failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Conference save failed: {ex.Message}");
            }
        }
    }
}
