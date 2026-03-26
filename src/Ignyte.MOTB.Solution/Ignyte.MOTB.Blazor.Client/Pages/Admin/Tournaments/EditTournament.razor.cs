using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.Sports;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using iSolutions.TournamentBracket.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;
using Constants = Ignyte.MOTB.RazorComponents.SharedClasses.Constants;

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
        
        private string _tournamentNameForDelete = string.Empty;
        private Guid? _tournamentKeyForDelete;

        private bool _deleteDisabled = true;
        private bool _confirmDelete = false;

        /// <summary>
        /// Checks if entry end date overlaps with tournament start date.
        /// </summary>
        private bool HasDateOverlap
        {
            get
            {
                if (vm.Model == null) return false;

                // Check if entry end date overlaps with tournament start date
                if (vm.Model.EntryEndDateTime.HasValue && vm.Model.DateTimeStart != default)
                {
                    return vm.Model.EntryEndDateTime.Value >= vm.Model.DateTimeStart;
                }
                return false;
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteTournament(Guid? key)
        {
            try
            {
                if (key == null) return;
                if (vm.Model != null)
                {
                    vm.Model.Delete();
                    await vm.SaveAsync();

                    if (vm.Exception == null)
                    {
                        NavigationManagerInstance
                            .NavigateTo(
                                NavigationManagerInstance
                                    .GetUriWithQueryParameters($"/administrator/tournaments",
                                        new Dictionary<string, object?>
                                        {
                                            ["successDelete"] = true
                                        }));
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vm.ViewModelErrorText);
                        TNS.ShowError($"Delete failed. {vm.ViewModelErrorText}");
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
                TNS.ShowError("Delete failed");
            }

            _deleteDisabled = true;
            _confirmDelete = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        private void GoToTournamentBracket(Guid? key)
        {
            if (key == null) return;
            NavigationManagerInstance.NavigateTo($"/administrator/tournamentbracket/teamselection/{key}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="bracketMode"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        private void GoToTournamentBracketHTML(Guid? key, BracketMode bracketMode)
        {
            if (key == null) return;

            switch (bracketMode)
            {
                case BracketMode.Create:
                    NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/create/{key}");
                    break;
                case BracketMode.Edit:
                    NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/create/{key}");
                    break;
                case BracketMode.View:
                    NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/create/{key}");
                    break;
                case BracketMode.ScoresWinners:
                    NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/create/{key}");
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(bracketMode), bracketMode, null);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void OnRadioChange(ChangeEventArgs e)
        {
            if (bool.TryParse(e.Value?.ToString(), out bool value))
            {
                _confirmDelete = value;
                _deleteDisabled = !_confirmDelete;
                StateHasChanged(); // Eksplicitno osvežavanje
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
                _showAddTournamentToTeam = false;

                vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
                
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    _sportList = (await sportListPortal.FetchAsync()).OrderBy(s => s.Name).ToList();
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
        /// <returns></returns>
        private async Task OnSave()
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
                    if (_currentOperation == PageOperation.Add && vm.Model?.Key != null)
                    {
                        _currentOperation = PageOperation.Edit;
                        Key = vm.Model.Key;
                        await JSRuntime.InvokeVoidAsync(
                            "window.history.replaceState", null, "",
                            $"/administrator/edittournament/{Key}");
                    }
                    TNS.ShowSuccess("Tournament saved successfully.");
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

        private string Logo(TournamentToTeam t) => UrlService.GetTeamLogoUrl(t.TeamIcon);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentName"></param>
        /// <param name="tournamentKey"></param>
        private void ConfirmForDelete(string tournamentName, Guid? tournamentKey)
        {
            _tournamentNameForDelete = tournamentName;
            _tournamentKeyForDelete = tournamentKey;
        }
    }
}
