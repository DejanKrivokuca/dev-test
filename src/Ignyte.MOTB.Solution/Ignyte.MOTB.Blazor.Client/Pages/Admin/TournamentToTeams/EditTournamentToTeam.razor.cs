using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Teams;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentToTeams
{
    public partial class EditTournamentToTeam : CustomComponentBase
    {
        [Inject] private ILogger<EditTournamentToTeam>? Logger { get; set; }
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private async Task OnSaveClickMethod(MouseEventArgs arg)
        {
            Logger?.LogInformation($"Save clicked with: {arg}");
            Logger?.LogInformation($"Short name: {vm.Model.TeamShortName}");
            Logger?.LogInformation($"Name: {vm.Model.TeamName}");
            Logger?.LogInformation($"IsSavable: {vm.Model.IsSavable}");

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

                if (vm.Exception != null)
                {
                    Logger?.LogError("TournamentToTeam save failed: {ExceptionObject}", vm.ViewModelErrorText);
                    TNS.ShowError($"TournamentToTeam save failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger?.LogError("TournamentToTeam save failed: {ExceptionObject}", ex);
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
                            .GetUriWithQueryParameters($"/administrator/tournamentToTeams",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    Logger?.LogError("TournamentToTeam save failed: {ExceptionObject}", vm.ViewModelErrorText);
                    TNS.ShowError($"TournamentToTeam save failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger?.LogError("TournamentToTeam save failed: {ExceptionObject}", ex);
                TNS.ShowError($"TournamentToTeam save failed: {vm.ViewModelErrorText}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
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
                Logger?.LogError("Team does not exist");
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

