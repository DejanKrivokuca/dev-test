using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.Sports;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;

using Microsoft.AspNetCore.Components;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Tournaments
{
    public partial class Tournaments : ComponentBase
    {
        private List<Tournament> _tournaments = [];
        private List<Tournament> _currentTournaments = [];
        private List<Tournament> _pastTournaments = [];
        private List<Tournament> _filteredPastTournaments = [];
        private List<Tournament> _filteredCurrentTournaments = [];
        private List<Sport> _sportList = [];
        private List<BracketSize> _bracketSizeList = [];

        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private int _selectedYear = -1;
        private string _selectedSport = "-1";
        private int _selectedBracketSize = -1;

        private int SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (_selectedYear == value) return;

                _selectedYear = value;
                FilterTournaments();
            }
        }

        private string SelectedSport
        {
            get => _selectedSport;
            set
            {
                if (string.IsNullOrEmpty(value)) return;
                if (_selectedSport == value) return;
                _selectedSport = value;
                FilterTournaments();
            }
        }

        private int SelectedBracketSize
        {
            get => _selectedBracketSize;
            set
            {
                if (_selectedBracketSize == value) return;
                _selectedBracketSize = value;
                FilterTournaments();
            }
        }

        private void FilterTournaments()
        {
            _filteredCurrentTournaments = _currentTournaments
                .Where(t =>
                    (SelectedYear == -1 || t.DateTimeStart.Year == SelectedYear) &&
                    (SelectedBracketSize == -1 ||
                     t.BracketSize == SelectedBracketSize) &&
                    (string.IsNullOrEmpty(SelectedSport) || SelectedSport == "-1" || t.SportName == SelectedSport)
                )
                .OrderBy(t => t.DateTimeStart)
                .ToList();

            _filteredPastTournaments = _pastTournaments
                .Where(t =>
                    (SelectedYear == -1 || t.DateTimeStart.Year == SelectedYear) &&
                    (SelectedBracketSize == -1 || t.BracketSize == SelectedBracketSize) &&
                    (string.IsNullOrEmpty(SelectedSport) || SelectedSport == "-1" || t.SportName == SelectedSport)
                )
                .OrderByDescending(t => t.DateTimeEnd)
                .ToList();
        }

        private IEnumerable<int> GetDistinctYears()
        {
            return _tournaments.Select(t => t.DateTimeStart.Year).Distinct();
        }


        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    var mainTournamentListQueryPageObject = new TournamentListQueryPageObject();
                    var mainJsonData = JsonConvert.SerializeObject(mainTournamentListQueryPageObject);
                    await vm.RefreshAsync(() => tournamentListPortal.FetchAsync(mainJsonData, ""));

                    _sportList = (await sportListPortal.FetchAsync()).ToList();
                    _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();

                    var currentDateTime = DateTime.UtcNow;

                    _tournaments = (await tournamentListPortal.FetchAsync()).ToList();

                    _currentTournaments = _tournaments
                        .Where(t => t.DateTimeEnd == null || t.DateTimeEnd >= currentDateTime).OrderBy(t => t.DateTimeStart).ToList();

                    _pastTournaments = _tournaments.Where(t => t.DateTimeEnd < currentDateTime).OrderBy(t => t.DateTimeEnd).ToList();

                    _filteredCurrentTournaments = _currentTournaments.OrderBy(t => t.DateTimeStart).ToList();
                    _filteredPastTournaments = _pastTournaments.OrderByDescending(t => t.DateTimeEnd).ToList();
                }
            }
            catch (Exception ex)
            {
                TNS.ShowError($"Initialization failed: {ex.Message}");
                Logger.LogError("Initialization failed: {ExceptionObject}", ex);
            }
        }

        /// <summary>
        /// Resets all tournament filters to their default state.
        /// </summary>
        /// <remarks>This method clears any selected filters for year, sport, and bracket size, and resets
        /// the filtered tournament lists to include all current and past tournaments.</remarks>
        private void ResetFilters()
        {
            SelectedYear = -1;
            SelectedSport = "-1";
            SelectedBracketSize = -1;

            FilterTournaments();
        }

        private bool ShowFilters()
        {
            return _currentTournaments.Any() || _pastTournaments.Any();
        }
    }
}
