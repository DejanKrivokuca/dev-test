using Ignyte.MOTB.BusinessLayer.Teams;
using Ignyte.MOTB.DataAccess.Teams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Teams
{
    public partial class EditTeam : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }
        [CascadingParameter] private Task<AuthenticationState>? AuthenticationState { get; set; }

        [Parameter] public bool AsComponent { get; set; } = false;
        [Parameter] public EventCallback<MouseEventArgs> OnCancelClickMethod { get; set; }
        [Parameter] public EventCallback<TeamDTO> OnSaveClick { get; set; }
        
        private string _renderMode = "unknown";
        public bool IsInteractive { get; set; }

        private PageOperation _currentOperation = PageOperation.Edit;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task DeleteTeam()
        {
            try
            {
                if (vmTeam.Model != null)
                {
                    vmTeam.Model.Delete();
                    await vmTeam.SaveAsync();

                    if (vmTeam.Exception == null)
                    {
                        TNS.ShowSuccess($"Successfully deleted team");
                        NavigationManagerInstance
                            .NavigateTo(
                                NavigationManagerInstance
                                    .GetUriWithQueryParameters($"/administrator/teams",
                                        new Dictionary<string, object?>
                                        {
                                            ["successDelete"] = true
                                        }));
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmTeam.ViewModelErrorText);
                        TNS.ShowError($"Delete failed. {vmTeam.ViewModelErrorText}");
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

            vmTeam.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                if (Key is null)
                {
                    await vmTeam.RefreshAsync(() => teamPortal.CreateAsync());
                    _currentOperation = PageOperation.Add;
                }
                else
                {
                    await vmTeam.RefreshAsync(() => teamPortal.FetchAsync(Key));
                    _currentOperation = PageOperation.Edit;
                }
            }
        }

        /// <summary>
        /// Save when edit team is used as component
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private async Task OnSaveClickMethod(MouseEventArgs arg)
        {
            var result = new TeamDTO()
            {
                Key = vmTeam.Model.Key,
                Name = vmTeam.Model.Name,
                ShortName = vmTeam.Model.ShortName,
                Icon = vmTeam.Model.Icon
            };

            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vmTeam.Model.CreatedBy = await GetUserName();
                        result.CreatedBy = vmTeam.Model.CreatedBy;
                        await OnSaveClick.InvokeAsync(result);
                        break;
                    case PageOperation.Edit:
                        vmTeam.Model.LastUpdatedBy = await GetUserName();
                        result.LastUpdatedBy = vmTeam.Model.LastUpdatedBy;
                        await OnSaveClick.InvokeAsync(result);
                        break;
                    default:
                        break;
                }

                if (vmTeam.Exception == null)
                {
                    TNS.ShowInfo($"Team is added. Please click on Save button on the bottom of the page.");
                }
                else
                {
                    Logger.LogError("Team save failed: {ExceptionObject}", vmTeam.ViewModelErrorText);
                    TNS.ShowError($"Team save failed: {vmTeam.ViewModelErrorText}");
                }
            }
            catch(Exception ex)
            {
                Logger.LogError("Team save failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Team save failed: {ex.Message}");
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
                        vmTeam.Model.CreatedBy = await GetUserName();
                        await vmTeam.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vmTeam.Model.LastUpdatedBy = await GetUserName();
                        await vmTeam.SaveAsync();
                        break;
                    default:
                        break;
                }

                if (vmTeam.Exception == null)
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
                    Logger.LogError("Team save failed: {ExceptionObject}", vmTeam.ViewModelErrorText);
                    TNS.ShowError($"Team save failed: {vmTeam.ViewModelErrorText}");
                }
            }
            catch(Exception ex)
            {
                Logger.LogError("Team save failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"Team save failed: {ex.Message}");
            }
        }

        private string Logo(Team t)
        {
            return string.IsNullOrEmpty(t.Icon) ? Constants.TeamLogos.Default : $"{Constants.TeamLogos.Path}{t.Icon}";
        }
    }
}

