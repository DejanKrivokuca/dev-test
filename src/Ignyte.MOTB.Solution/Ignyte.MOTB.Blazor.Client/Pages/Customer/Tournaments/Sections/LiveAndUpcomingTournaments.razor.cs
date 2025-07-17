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
    public partial class LiveAndUpcomingTournaments() : CustomComponentBase, IDisposable
    {
        [Parameter]
        public string tournamentRedirectionRoute { get; set; } = UrlService.Customer.BracketViewTemplate;
        
        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private string _errorMessage = string.Empty;
        private bool IsInteractive { get; set; }
        private int? SelectedYear { get; set; }
        private string? SelectedSport { get; set; }
        private int? SelectedBracketSize { get; set; }
        
        private string _renderMode = "unknown";
        private readonly Dictionary<Guid, TimeSpan> _tournamentStartsInList = new Dictionary<Guid, TimeSpan>();
        private readonly System.Timers.Timer _timer = new();
        private const int TimerValue = 300;

        private List<Tournament> _tournaments = [];
        private List<Tournament> _filteredTournaments = [];
        private List<Sport> _sportList = [];
        private List<BracketSize> _bracketSizeList = [];

        private void YearFilterChanged(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out var year))
            {
                if (SelectedYear == year) return;

                SelectedYear = year;
                FilterTournaments();
            }
        }

        private void SportFilterChanged(ChangeEventArgs e)
        {
            var sport = e.Value?.ToString();

            if (string.IsNullOrEmpty(sport)) return;

            if (SelectedSport == e.Value?.ToString()) return;

            SelectedSport = sport;
            FilterTournaments();
        }

        private void BracketSizeFilterChanged(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out var bracketSize))
            {
                if (SelectedBracketSize == bracketSize) return;
                {
                    SelectedBracketSize = bracketSize;
                    FilterTournaments();
                }
            }
        }

        private void FilterTournaments()
        {
            _filteredTournaments = _tournaments
                .Where(t =>
                    (SelectedYear == null || SelectedYear == -1 || t.DateTimeStart.Year == SelectedYear) &&
                    (SelectedBracketSize == null || SelectedBracketSize == -1 || t.BracketSize == SelectedBracketSize) &&
                    (string.IsNullOrEmpty(SelectedSport) || SelectedSport == "-1" || t.SportName == SelectedSport)
                )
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
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var mainTournamentListQueryPageObject = new TournamentListQueryPageObject();
                    string mainJsonData = JsonConvert.SerializeObject(mainTournamentListQueryPageObject);
                    await vm.RefreshAsync(() => tournamentListPortal.FetchAsync(mainJsonData, ""));

                    _sportList = (await sportListPortal.FetchAsync()).ToList();
                    _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();

                    var currentDateTime = DateTime.UtcNow;
                    _tournaments = (await tournamentListPortal.FetchAsync())
                        .Where(t => t.DateTimeEnd == null || t.DateTimeEnd >= currentDateTime).ToList();
                    _filteredTournaments = _tournaments;
                    
                    var timeNow = DateTime.Now;

                    foreach (var filteredTournament in _filteredTournaments)
                    {
                        if (filteredTournament.DateTimeStart > timeNow)
                        {
                            if (filteredTournament.Key != null)
                            {
                                _tournamentStartsInList.Add((Guid)filteredTournament.Key,
                                    filteredTournament.DateTimeStart - timeNow);
                            }
                        }
                    }

                    _timer.Interval = 1000;
                    _timer.Elapsed += OnTimerTick;
                    _timer.Start();
                }
            }
            catch (Exception ex)
            {
                _errorMessage = $"Initialization failed: {ex.Message}";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeNow"></param>
        /// <returns></returns>
        private async Task UpdateClock()
        {
            var timeNow = DateTime.Now;
            foreach (var tournamentPair in _tournamentStartsInList)
            {
                var currentTournament =  _filteredTournaments.FirstOrDefault(tournament => tournament.Key == tournamentPair.Key);
                if (currentTournament != null)
                {
                    if (currentTournament.DateTimeStart > timeNow)
                    {
                        _tournamentStartsInList[tournamentPair.Key] = currentTournament.DateTimeStart - timeNow;
                    }
                    else
                    {
                        _tournamentStartsInList.Remove(tournamentPair.Key);
                    }
                }
            }
            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnTimerTick(object? sender, System.Timers.ElapsedEventArgs e)
        {
            InvokeAsync(UpdateClock);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        private static string TimeRemainingUntilStart(DateTime startTime)
        {
            var remainingTime = startTime - DateTime.Now;
            if (remainingTime < TimeSpan.Zero)
            {
                return "";
            }

            return $"{remainingTime.Days:D2}:{remainingTime.Hours:D2}:{remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}";
        }

        public void Dispose()
        {
            if (_timer == null) return;
            
            _timer.Stop();
            _timer.Elapsed -= OnTimerTick;
            _timer.Dispose();
        }

    }
}
