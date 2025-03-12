using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.Sports;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Tournaments.Sections
{
    public partial class LiveAndUpcomingTournaments() : ComponentBase
    {
        [Parameter]
        public string tournamentRedirectionRoute { get; set; } = UrlService.Customer.BracketViewTemplate;

        private const int TimerValue = 300;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        private string _renderMode = "unknown";

        List<Tournament> _tournaments = new List<Tournament>();
        List<Tournament> _filteredTournaments = new List<Tournament>();

        private List<Sport> _sportList = new List<Sport>();
        private List<BracketSize> _bracketSizeList = new List<BracketSize>();

        private int? selectedYear { get; set; }
        private string? selectedSport { get; set; }
        private int? selectedBracketSize { get; set; }

        private void YearFilterChanged(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out var year))
            {
                if (selectedYear == year) return;

                selectedYear = year;
                FilterTournaments();
            }
        }

        private void SportFilterChanged(ChangeEventArgs e)
        {
            var sport = e.Value?.ToString();

            if (string.IsNullOrEmpty(sport)) return;

            if (selectedSport == e.Value?.ToString()) return;

            selectedSport = sport;
            FilterTournaments();
        }

        private void BracketSizeFilterChanged(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out var bracketSize))
            {
                if (selectedBracketSize == bracketSize) return;
                {
                    selectedBracketSize = bracketSize;
                    FilterTournaments();
                }
            }
        }

        private void FilterTournaments()
        {
            _filteredTournaments = _tournaments
                .Where(t =>
                    (selectedYear == null || selectedYear == -1 || t.DateTimeStart.Year == selectedYear) &&
                    (selectedBracketSize == null || selectedBracketSize == -1 || t.BracketSize == selectedBracketSize) &&
                    (string.IsNullOrEmpty(selectedSport) || selectedSport == "-1" || t.SportName == selectedSport)
                )
                .ToList();
        }

        private IEnumerable<int> GetDistinctYears()
        {
            return _tournaments.Select(t => t.DateTimeStart.Year).Distinct();
        }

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
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                var mainTournamentListQueryPageObject = new TournamentListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainTournamentListQueryPageObject);
                await vm.RefreshAsync(() => tournamentListPortal.FetchAsync(mainJsonData, ""));

                _sportList = (await sportListPortal.FetchAsync()).ToList();
                _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();

                var currentDateTime = DateTime.UtcNow;
                _tournaments = (await tournamentListPortal.FetchAsync()).Where(t => t.DateTimeEnd == null || t.DateTimeEnd >= currentDateTime).ToList();
                _filteredTournaments = _tournaments;
            }
            catch (Exception ex)
            {
                _errorMessage = $"Initialization failed: {ex.Message}";
            }
        }

        private string TimeRemainingUntilStart(DateTime startTime)
        {
            var remainingTime = startTime - DateTime.Now;
            if (remainingTime < TimeSpan.Zero)
            {
                return "";
            }

            return $"{remainingTime.Days:D2}:{remainingTime.Hours:D2}:{remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}";
        }

    }
}
