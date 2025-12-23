using Ignyte.MOTB.Blazor.Client.Pages.Customer.Tournaments.Sections;
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.Sports;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;

using Newtonsoft.Json;

using System.Globalization;
using System.Threading.Tasks;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Tournaments
{
    public partial class Tournaments : ComponentBase
    {
        private sealed record DropDownOption<T>(T Value, string Text);

        private List<Tournament> _tournaments = [];
        private List<Sport> _sportList = [];
        private List<BracketSize> _bracketSizeList = [];

        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private int _selectedYear = -1;
        private string _selectedSport = "-1";
        private int _selectedBracketSize = -1;
        private bool _initialFilterShown = false;

        private int SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (_selectedYear == value) return;

                _selectedYear = value;
                _ = FilterTournamentsAsync();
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
                _ = FilterTournamentsAsync();
            }
        }

        private int SelectedBracketSize
        {
            get => _selectedBracketSize;
            set
            {
                if (_selectedBracketSize == value) return;
                _selectedBracketSize = value;
                _ = FilterTournamentsAsync();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task FilterTournamentsAsync()
        {
            await BuildAndRefreshCurrentTournamentQuery();
            await BuildAndRefreshPastTournamentsQuery();
            StateHasChanged();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task BuildAndRefreshPastTournamentsQuery()
        {
            var listQueryPageObject = new TournamentListQueryPageObject()
            {
                Take = int.MaxValue,
                Skip = 0,
                IsPastSearchTerm = true,
                YearSearchTerm = SelectedYear,
                SportSearchTerm = SelectedSport,
                BracketSizeSearchTerm = SelectedBracketSize
            };
            var jsonData = JsonConvert.SerializeObject(listQueryPageObject);
            await vmPast.RefreshAsync(() => tournamentListPortal.FetchAsync(jsonData, ""));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task BuildAndRefreshCurrentTournamentQuery()
        {
            var listQueryPageObject = new TournamentListQueryPageObject()
            {
                Take = int.MaxValue,
                Skip = 0,
                IsCurrentSearchTerm = true,
                YearSearchTerm = SelectedYear,
                SportSearchTerm = SelectedSport,
                BracketSizeSearchTerm = SelectedBracketSize
            };
            var jsonData = JsonConvert.SerializeObject(listQueryPageObject);
            await vmCurrent.RefreshAsync(() => tournamentListPortal.FetchAsync(jsonData, ""));
        }

        private IEnumerable<int> GetDistinctYears()
        {
            return _tournaments.Select(t => t.DateTimeStart.Year).Distinct();
        }

        private IEnumerable<DropDownOption<int>> GetYearOptions()
        {
            yield return new DropDownOption<int>(-1, Localizer["Dropdown_AllYears"]);
            foreach (var year in GetDistinctYears().OrderByDescending(y => y))
            {
                yield return new DropDownOption<int>(year, year.ToString(CultureInfo.InvariantCulture));
            }
        }

        private IEnumerable<DropDownOption<string>> GetSportOptions()
        {
            yield return new DropDownOption<string>("-1", Localizer["Dropdown_AllSports"]);
            foreach (var sport in _sportList.OrderBy(s => s.Name))
            {
                yield return new DropDownOption<string>(sport.Name, sport.Name);
            }
        }

        private IEnumerable<DropDownOption<int>> GetBracketSizeOptions()
        {
            yield return new DropDownOption<int>(-1, Localizer["Dropdown_AllBracketSizes"]);
            foreach (var bracketSize in _bracketSizeList.OrderBy(bs => bs.Size))
            {
                yield return new DropDownOption<int>(bracketSize.Size, bracketSize.Size.ToString(CultureInfo.InvariantCulture));
            }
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

                    (Task<SportList> task1, Task<BracketSizeList> task2, Task<TournamentList> task3) tasks =
                    (
                        sportListPortal.FetchAsync(),
                        bracketSizeListPortal.FetchAsync(),
                        tournamentListPortal.FetchAsync()
                    );

                    await Task.WhenAll(tasks.task1, tasks.task2, tasks.task3);

                    _sportList = tasks.task1.Result.ToList();
                    _bracketSizeList = tasks.task2.Result.ToList();
                    _tournaments = tasks.task3.Result.ToList();

                    await (BuildAndRefreshCurrentTournamentQuery(), BuildAndRefreshPastTournamentsQuery());
                    _initialFilterShown = vmCurrent.Model.Any() || vmPast.Model.Any();
                }
            }
            catch (Exception ex)
            {
                TNS.ShowError($"{Localizer["Error_InitializationFailed"]}: {ex.Message}");
                Logger.LogError("Initialization failed: {ExceptionObject}", ex);
            }
        }

        /// <summary>
        /// Resets all tournament filters to their default state.
        /// </summary>
        /// <remarks>This method clears any selected filters for year, sport, and bracket size, and resets
        /// the filtered tournament lists to include all current and past tournaments.</remarks>
        private async Task ResetFilters()
        {
            SelectedYear = -1;
            SelectedSport = "-1";
            SelectedBracketSize = -1;

            await FilterTournamentsAsync();
        }

        /// <summary>
        /// Filters should be shown if there are any tournaments in current or past lists, without any filters applied.
        /// </summary>
        /// <returns></returns>
        private bool ShowFilters()
        {
            return _initialFilterShown;
        }
    }
}

