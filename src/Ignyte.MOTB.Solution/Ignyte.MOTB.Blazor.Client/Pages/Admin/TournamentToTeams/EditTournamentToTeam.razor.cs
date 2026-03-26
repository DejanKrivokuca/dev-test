using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentToTeams
{
    public partial class EditTournamentToTeam : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }
        [CascadingParameter] private Task<AuthenticationState>? AuthenticationState { get; set; }

        [Parameter] public TournamentToTeam? TournamentToTeamForEdit { get; set; }

        [Parameter] public bool AsComponent { get; set; } = false;
        [Parameter] public EventCallback<MouseEventArgs> OnCancelClick { get; set; }
        [Parameter] public EventCallback<TournamentToTeamDTO> OnSaveClick { get; set; }

        private string _renderMode = "unknown";
        private bool IsInteractive { get; set; }

        private bool _showSelectTeam = false;

        private string TeamIconValue
        {
            get => (string)vm.GetPropertyInfo(() => vm.Model.TeamIcon).Value;
            set => vm.GetPropertyInfo(() => vm.Model.TeamIcon).Value = value;
        }

        private string TeamNameValue
        {
            get => (string)vm.GetPropertyInfo(() => vm.Model.TeamName).Value;
            set => vm.GetPropertyInfo(() => vm.Model.TeamName).Value = value;
        }

        private string ShortTeamNameValue
        {
            get => (string)vm.GetPropertyInfo(() => vm.Model.TeamShortName).Value;
            set => vm.GetPropertyInfo(() => vm.Model.TeamShortName).Value = value;
        }

        private PageOperation _currentOperation = PageOperation.Edit;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteTournamentToTeam(Guid? key)
        {
            if (key == null) return;
            vm.Model.Delete();
            await vm.SaveAsync();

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
                                .GetUriWithQueryParameters($"/administrator/tournamentToTeams",
                                    new Dictionary<string, object?>
                                    {
                                        ["successDelete"] = true
                                    }));
                }
                else
                {
                    Logger.LogError("TournamentToTeam delete failed: {ExceptionObject}", vm.Exception.Message);
                    TNS.ShowError($"TournamentToTeam delete failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("TournamentToTeam delete failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"TournamentToTeam delete failed: {ex.Message}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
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

                    if (AsComponent)
                    {
                        if (TournamentToTeamForEdit is null)
                        {
                            await vm.RefreshAsync(() => tournamentToTeamPortal.CreateAsync());
                            _currentOperation = PageOperation.Add;
                        }
                        else
                        {
                            await vm.RefreshAsync(() => tournamentToTeamPortal.CreateAsync());
                            vm.Model.Key = TournamentToTeamForEdit.Key;
                            vm.Model.Conference = TournamentToTeamForEdit.Conference;
                            vm.Model.ConferenceRecord = TournamentToTeamForEdit.ConferenceRecord;
                            vm.Model.OverallRecord = TournamentToTeamForEdit.OverallRecord;
                            vm.Model.Seed = TournamentToTeamForEdit.Seed;
                            vm.Model.FantasyValue = TournamentToTeamForEdit.FantasyValue;
                            vm.Model.TeamName = TournamentToTeamForEdit.TeamName;
                            vm.Model.TeamShortName = TournamentToTeamForEdit.TeamShortName;
                            vm.Model.TeamIcon = TournamentToTeamForEdit.TeamIcon;
                            vm.Model.TTeamKey = TournamentToTeamForEdit.TTeamKey;
                            _currentOperation = PageOperation.Edit;
                        }
                    }
                    else
                    {
                        if (Key is null)
                        {
                            await vm.RefreshAsync(() => tournamentToTeamPortal.CreateAsync());
                            _currentOperation = PageOperation.Add;
                        }
                        else
                        {
                            await vm.RefreshAsync(() => tournamentToTeamPortal.FetchAsync(Key));
                            _currentOperation = PageOperation.Edit;
                        }
                    }

                    await vmTeam.RefreshAsync(() => teamPortal.CreateAsync());
                    await vmTeamList.RefreshAsync(() => teamListPortal.FetchAsync());
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private async Task OnSaveClickMethod(MouseEventArgs arg)
        {
            Logger.LogInformation("Save clicked with: {MouseEventArgs}", arg);
            Logger.LogInformation("Short name: {ModelTeamShortName}", vm.Model.TeamShortName);
            Logger.LogInformation("Name: {ModelTeamName}", vm.Model.TeamName);
            Logger.LogInformation("IsSavable: {ModelIsSavable}", vm.Model.IsSavable);

            var result = new TournamentToTeamDTO()
            {
                Key = vm.Model.Key,
                TeamName = vm.Model.TeamName,
                TeamShortName = vm.Model.TeamShortName,
                TeamIcon = vm.Model.TeamIcon,
                TTeamKey = vm.Model.TTeamKey,
                Conference = vm.Model.Conference,
                ConferenceRecord = vm.Model.ConferenceRecord,
                OverallRecord = vm.Model.OverallRecord,
                Seed = vm.Model.Seed,
                FantasyValue = vm.Model.FantasyValue
            };

            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vm.Model.CreatedBy = (await GetUserId()).ToString();
                        result.CreatedBy = vm.Model.CreatedBy;
                        await OnSaveClick.InvokeAsync(result);
                        break;
                    case PageOperation.Edit:
                        vm.Model.LastUpdatedBy = (await GetUserId()).ToString();
                        result.LastUpdatedBy = vm.Model.LastUpdatedBy;
                        await OnSaveClick.InvokeAsync(result);
                        break;
                    default:
                        break;
                }

                if (vm.Exception != null)
                {
                    Logger.LogError("TournamentToTeam save failed: {ExceptionObject}", vm.ViewModelErrorText);
                    TNS.ShowError($"TournamentToTeam save failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("TournamentToTeam save failed: {ExceptionObject}", ex);
                TNS.ShowError($"TournamentToTeam save failed: {ex.Message}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task ClickSave()
        {
            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vm.Model.CreatedBy = (await GetUserId()).ToString();
                        await vm.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vm.Model.LastUpdatedBy = (await GetUserId()).ToString();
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
                            .GetUriWithQueryParameters($"/administrator/tournamentToTeams",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    Logger.LogError("TournamentToTeam save failed: {ExceptionObject}", vm.ViewModelErrorText);
                    TNS.ShowError($"TournamentToTeam save failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("TournamentToTeam save failed: {ExceptionObject}", ex);
                TNS.ShowError($"TournamentToTeam save failed: {vm.ViewModelErrorText}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task OnTeamKeySelected(Guid key)
        {
            vmTeam.Model.Key = key == Guid.Empty ? (Guid?)null : key;
            if (key != Guid.Empty)
                await TeamSelected();
        }

        private Task TeamSelected()
        {
            var selectedTeam = vmTeamList.Model.FirstOrDefault(item => item.Key.Equals(vmTeam.Model.Key));

            if (selectedTeam != null)
            {
                vm.Model.TeamName = selectedTeam.Name;
                vm.Model.TeamShortName = selectedTeam.ShortName;
                vm.Model.TTeamKey = selectedTeam.Key!.Value;
            }
            else
            {
                Logger.LogError("Team does not exist");
                TNS.ShowError($"Team does not exist");
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        private void NewTeamChecked()
        {
            _showSelectTeam = false;
        }

        /// <summary>
        /// 
        /// </summary>
        private void SelectTeamChecked()
        {
            _showSelectTeam = true;
        }
    }
}

