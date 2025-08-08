using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.Sports;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Tournaments
{
    public partial class EditTournament : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }
        [CascadingParameter] private Task<AuthenticationState>? AuthenticationState { get; set; }

        public Guid BracketSizeKeyParameter
        {
            get => vm.Model.TBracketSizeKey;
            set
            {
                if (vm.Model.TBracketSizeKey != value)
                {
                    vm.Model.TBracketSizeKey = value;
                    // Update additional properties based on the new value
                    _selectedBracketSize = _bracketSizeList.FirstOrDefault(bs => bs.Key == value);
                }
            }
        }

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private List<Sport> _sportList = [];
        private List<BracketSize> _bracketSizeList = [];
        private BracketSize? _selectedBracketSize = null;


        private PageOperation _currentOperation = PageOperation.Edit;

        private string _renderMode = "unknown";
        private bool IsInteractive { get; set; }

        private bool _showAddTournamentToTeam = false;
        private bool _showEditTournamentToTeam = false;
        private TournamentToTeam? _tournamentToTeamForEdit;

        private async Task DeleteTournament(Guid? key)
        {
            if (key == null) return;
            vm.Model.Delete();
            await vm.SaveAsync();
        }

        private void GoToTournamentBracket(Guid? key)
        {
            if (key == null) return;
            NavigationManagerInstance.NavigateTo($"/administrator/tournamentbracket/teamselection/{key}");
        }

        private void GoToTournamentBracketTwo(Guid? key, BracketMode bracketMode)
        {
            if (key == null) return;

            switch (bracketMode)
            {
                case BracketMode.Create:
                    NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackettwo/create/{key}");
                    break;
                case BracketMode.Edit:
                    NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackettwo/edit/{key}");
                    break;
                case BracketMode.View:
                    NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackettwo/view/{key}");
                    break;
                case BracketMode.ScoresWinners:
                    NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackettwo/scoreswinners/{key}");
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(bracketMode), bracketMode, null);
            }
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
            _showAddTournamentToTeam = false;

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            _sportList = (await sportListPortal.FetchAsync()).ToList();
            _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();

            if (Key is null)
            {
                await vm.RefreshAsync(() => tournamentPortal.CreateAsync());
                vm.Model.TSportKey = Guid.Empty;
                vm.Model.TBracketSizeKey = Guid.Empty;
                vm.Model.MaxEntriesPerPlayer = 1;
                vm.Model.OfficialTraditionalTournament = true;
                vm.Model.OfficialFantasyTournament = true;
                vm.Model.OfficialRandomPickTournament = true;
                vm.Model.GroupTraditionalTournament = true;
                vm.Model.GroupFantasyTournament = true;
                vm.Model.GroupRandomPickTournament = false;
                _selectedBracketSize = null;
                _currentOperation = PageOperation.Add;
            }
            else
            {
                await vm.RefreshAsync(() => tournamentPortal.FetchAsync(Key));
                _selectedBracketSize = _bracketSizeList.FirstOrDefault(bs => bs.Key == vm.Model.TBracketSizeKey);
                _currentOperation = PageOperation.Edit;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task OnSave()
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
                            .GetUriWithQueryParameters($"/administrator/tournaments",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    Logger.LogError("Tournament save failed {ErrorObject}", vm.ViewModelErrorText);
                    TNS.ShowError($"Tournament save failed: {vm.ViewModelErrorText}");
                }
            }
            catch(Exception ex)
            {
                Logger.LogError("Tournament save failed {ErrorObject}", ex);
                TNS.ShowError($"Tournament save failed: {ex.Message}");
            }
            await vm.SaveAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeamDTO"></param>
        private void AddTournamentToTeamList(TournamentToTeamDTO tournamentToTeamDTO)
        {
            if (Key is not null)
            {
                tournamentToTeamDTO.TTournamentKey = Key.Value;
            }

            try
            {
                bool isNewTeam = tournamentToTeamDTO.TTeamKey.Equals(Guid.Empty);
                bool isDuplicate = vm.Model.TournamentToTeamItems.Any(item => item.TTeamKey.Equals(tournamentToTeamDTO.TTeamKey));

                if (isNewTeam || !isDuplicate)
                {
                    vm.Model.TournamentToTeamItems.Add(tournamentToTeamChildPortal.CreateChild(tournamentToTeamDTO));
                    TNS.ShowInfo("Team is added. Please click on Save button at the bottom of the page.");
                }
                else
                {
                    Logger.LogError("Team {TeamName} already added.", tournamentToTeamDTO.TeamName);
                    TNS.ShowError($"Team {tournamentToTeamDTO.TeamName} already added.");
                }

                _showAddTournamentToTeam = false;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Team add failed.");
                TNS.ShowError("Team add failed.");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        /// <returns></returns>
        private Task DeleteSelectedTournamentToTeam(TournamentToTeam tournamentToTeam)
        {
            try
            {
                if (tournamentToTeam is null or { Key: null }) return Task.CompletedTask;
                vm.Model.TournamentToTeamItems.Remove(tournamentToTeam);
                TNS.ShowInfo("Team is deleted. Please click on Save button at the bottom of the page.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Team delete failed.");
                TNS.ShowError("Team delete failed.");
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        private void EditSelectedTournamentToTeam(TournamentToTeam tournamentToTeam)
        {
            if (tournamentToTeam is null or { Key: null }) return;
            _tournamentToTeamForEdit = tournamentToTeam;
            _showEditTournamentToTeam = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeamDTO"></param>
        /// <returns></returns>
        private async Task EditTournamentToTeamList(TournamentToTeamDTO tournamentToTeamDTO)
        {
            try
            {
                if (_tournamentToTeamForEdit != null)
                {
                    _tournamentToTeamForEdit.TeamName = tournamentToTeamDTO.TeamName;
                    _tournamentToTeamForEdit.TeamShortName = tournamentToTeamDTO.TeamShortName;
                    _tournamentToTeamForEdit.TeamIcon = tournamentToTeamDTO.TeamIcon;
                    _tournamentToTeamForEdit.Conference = tournamentToTeamDTO.Conference;
                    _tournamentToTeamForEdit.ConferenceRecord = tournamentToTeamDTO.ConferenceRecord;
                    _tournamentToTeamForEdit.OverallRecord = tournamentToTeamDTO.OverallRecord;
                    _tournamentToTeamForEdit.Seed = tournamentToTeamDTO.Seed;
                    _tournamentToTeamForEdit.FantasyValue = tournamentToTeamDTO.FantasyValue;
                    _tournamentToTeamForEdit.LastUpdatedBy = tournamentToTeamDTO.LastUpdatedBy;
                }

                _showEditTournamentToTeam = false;
                await InvokeAsync(StateHasChanged);

                TNS.ShowInfo($"Team is updated. Please click on Save button on the bottom of the page.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Team update failed.");
                TNS.ShowError("Team update failed.");
            }
        }

        private string Logo(TournamentToTeam t)
        {
            return string.IsNullOrEmpty(t.TeamIcon) ? Constants.TeamLogos.Default : $"{Constants.TeamLogos.Path}{t.TeamIcon}";
        }
    }
}
