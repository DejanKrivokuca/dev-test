using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.Sports;
using Ignyte.MOTB.BusinessLayer.Teams;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Components.Web;
using Telerik.Blazor.Components;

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
                    var selectedBracketSize = _bracketSizeList.FirstOrDefault(bs => bs.Key == value);
                    if (selectedBracketSize != null)
                    {
                        // vm.Model.BracketSize = selectedBracketSize.Size;
                        _selectedBracketSize = selectedBracketSize.Size;
                        // Update other properties as needed

                        _scoringTable = GetScoringTable();
                        StateHasChanged();
                    }
                    else
                    {
                        _scoringTable = new List<ScoringRound>();
                    }
                }
            }
        }

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private List<Sport> _sportList = new List<Sport>();
        private List<BracketSize> _bracketSizeList = new List<BracketSize>();
        IEnumerable<ScoringRound> _scoringTable = new List<ScoringRound>();
        int _selectedBracketSize = 0;

        //private string _currentOperation = "Edit";
        public TelerikNotification? NotificationReference { get; set; }
        private PageOperation _currentOperation = PageOperation.Edit;

        private string _renderMode = "unknown";
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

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
                _selectedBracketSize = 0;
                _currentOperation = PageOperation.Add;
            }
            else
            {
                await vm.RefreshAsync(() => tournamentPortal.FetchAsync(Key));
                _selectedBracketSize = vm.Model.BracketSize;
                _currentOperation = PageOperation.Edit;
            }

            _scoringTable = GetScoringTable();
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
                    NotificationReference?.ShowError($"Tournament save failed: {vm.ViewModelErrorText}");
                }
            }
            catch
            {
                NotificationReference?.ShowError($"Tournament save failed: {vm.ViewModelErrorText}");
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
                    NotificationReference?.ShowInfo("Team is added. Please click on Save button at the bottom of the page.");
                }
                else
                {
                    NotificationReference?.ShowError($"Team {tournamentToTeamDTO.TeamName} already added.");
                }

                _showAddTournamentToTeam = false;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Team add failed.");
                NotificationReference?.ShowError("Team add failed.");
                _errorMessage = $"Delete failed: {ex.Message}";
                // Optionally log the error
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
                NotificationReference?.ShowInfo("Team is deleted. Please click on Save button at the bottom of the page.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Team delete failed.");
                NotificationReference?.ShowError("Team delete failed.");
                _errorMessage = $"Delete failed: {ex.Message}";
                // Optionally log the error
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
                    _tournamentToTeamForEdit.Conference = tournamentToTeamDTO.Conference;
                    _tournamentToTeamForEdit.ConferenceRecord = tournamentToTeamDTO.ConferenceRecord;
                    _tournamentToTeamForEdit.OverallRecord = tournamentToTeamDTO.OverallRecord;
                    _tournamentToTeamForEdit.Seed = tournamentToTeamDTO.Seed;
                    _tournamentToTeamForEdit.FantasyValue = tournamentToTeamDTO.FantasyValue;
                    _tournamentToTeamForEdit.LastUpdatedBy = tournamentToTeamDTO.LastUpdatedBy;
                }

                _showEditTournamentToTeam = false;
                await InvokeAsync(StateHasChanged);

                NotificationReference?.ShowInfo($"Team is updated. Please click on Save button on the bottom of the page.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Team update failed.");
                NotificationReference?.ShowError("Team update failed.");
                _errorMessage = $"Delete failed: {ex.Message}";
                // Optionally log the error
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerable<ScoringRound> GetScoringTable()
        {
            int totalRounds = (int)Math.Ceiling(Math.Log2(_selectedBracketSize));
            int points = 1;
            var rounds = new List<ScoringRound>();

            for (int i = 1; i <= totalRounds; i++)
            {
                rounds.Add(new ScoringRound { RoundName = $"Round {i}", Points = points });
                points *= 2; // Doubling points each round
            }

            return rounds;
        }

        /// <summary>
        /// 
        /// </summary>
        public class ScoringRound
        {
            public string RoundName { get; set; } = "";
            public int Points { get; set; }
        }
    }
}
