using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Leaderboards;
using Ignyte.MOTB.BusinessLayer.Sports;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;
using Ignyte.MOTB.RazorComponents;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Leaderboards.Sections
{
    public partial class IndividualViewLeaderboards : ComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery]
        public Guid? tournamentId { get; set; }

        [Inject]
        protected Csla.IDataPortal<BusinessLayer.Tournaments.Tournament> tournamentPortal { get; set; } = default!;

        private const int TimerValue = 300;

        private readonly DebounceFilterString _entryNameDebounceString = new DebounceFilterString();
        private readonly DebounceFilterString _tournamentNameDebounceString = new DebounceFilterString();
        private readonly DebounceFilterString _usernameDebounceString = new DebounceFilterString();
        private Guid? _gameTypeKey = Guid.Empty;
        private Guid? _sportKey = Guid.Empty;
        private int? _tournamentYear;

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<Leaderboard> _leaderboardListGrid = new();

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private List<GameType> _gameTypeList = [];
        private List<Sport> _sportList = [];
        private List<LeaderboardTournamentYear> _tournamentYearList = [];
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string EntryName => string.IsNullOrEmpty(_entryNameDebounceString.Filter) ? Localizer["Table_EntryName"] : $"{Localizer["Table_EntryName"]} (F)";

        private string TournamentName => string.IsNullOrEmpty(_tournamentNameDebounceString.Filter) ? Localizer["Table_TournamentName"] : $"{Localizer["Table_TournamentName"]} (F)";

        private string Player => string.IsNullOrEmpty(_usernameDebounceString.Filter) ? Localizer["Table_Player"] : $"{Localizer["Table_Player"]} (F)";

        private string GameType => _gameTypeKey.Equals(Guid.Empty) ? Localizer["Table_GameType"] : $"{Localizer["Table_GameType"]} (F)";

        private string Sport => _sportKey.Equals(Guid.Empty) ? Localizer["Table_Sport"] : $"{Localizer["Table_Sport"]} (F)";


        private string Year =>  Localizer["Table_Year"];
        private string Points =>  Localizer["Table_Points"];
        private string Position =>  Localizer["Table_Position"];
        private string PossiblePoints =>  Localizer["Table_PossiblePoints"];

        private GridItemsProvider<Leaderboard>? _leaderboardListProvider;
        private bool IsInteractive { get; set; }
        private FilterInput? tournamentNameFilter;
        private LoadStatus _loadStatus = new LoadStatus();
        private class LoadStatus
        {
            public bool FirstInitIsDone = false;
            public bool FirstFilterByNameIsApplied = false;
        }


        public IndividualViewLeaderboards()
        {

        }

        #region Filter methods

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void EntryNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_entryNameDebounceString.Filter == (string)e.Value) return;

            _entryNameDebounceString.Timer?.Dispose();
            _entryNameDebounceString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _entryNameDebounceString.Filter = (string)e.Value;
                    await (_leaderboardListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void TournamentNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_tournamentNameDebounceString.Filter == (string)e.Value) return;

            _tournamentNameDebounceString.Timer?.Dispose();
            _tournamentNameDebounceString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _tournamentNameDebounceString.Filter = (string)e.Value;
                    await (_leaderboardListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void UsernameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_usernameDebounceString.Filter == (string)e.Value) return;

            _usernameDebounceString.Timer?.Dispose();
            _usernameDebounceString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _usernameDebounceString.Filter = (string)e.Value;
                    await (_leaderboardListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private async Task GameTypeFilterChanged(ChangeEventArgs e)
        {
            if (e.Value != null && Guid.TryParse(e.Value.ToString(), out Guid gameTypeKey))
            {
                _gameTypeKey = gameTypeKey;
            }
            else
            {
                _gameTypeKey = Guid.Empty;
            }
            await _leaderboardListGrid.RefreshDataAsync().ConfigureAwait(false);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private async Task SportFilterChanged(ChangeEventArgs e)
        {
            if (e.Value != null && Guid.TryParse(e.Value.ToString(), out Guid sportKey))
            {
                _sportKey = sportKey;
            }
            else
            {
                _sportKey = Guid.Empty;
            }
            await _leaderboardListGrid.RefreshDataAsync().ConfigureAwait(false);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private async Task TournamentYearFilterChanged(ChangeEventArgs e)
        {
            if (e.Value != null && int.TryParse(e.Value.ToString(), out int tournamentYear))
            {
                _tournamentYear = tournamentYear;
            }
            else
            {
                _tournamentYear = null;
            }
            await _leaderboardListGrid.RefreshDataAsync().ConfigureAwait(false);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteLeaderboard(Guid? key)
        {
            try
            {
                if (key == null) return;
                vm.Model.Remove(vm.Model.First(p => p.Key == key));
                await vm.Model.SaveAndMergeAsync();
                StateHasChanged();
                await _leaderboardListGrid.RefreshDataAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError($"{Localizer["Error_DeleteFailed"]}: {ex.Message}");
                // Optionally log the error
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            
            if (tournamentNameFilter != null && _loadStatus.FirstInitIsDone && !_loadStatus.FirstFilterByNameIsApplied)
            {
                // Step two - the tournament name filter set text value
                _loadStatus.FirstFilterByNameIsApplied = true;
                await FilterTournamentName();
                StateHasChanged();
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
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    // Step one - filter data by tournament name if provided
                    await FilterTournamentName();
                    var mainPageObject = new LeaderboardListQueryPageObject()
                    {
                        TournamentNameSearchTerm = _tournamentNameDebounceString.Filter
                    };
                    string mainJsonData = JsonConvert.SerializeObject(mainPageObject);
                    await vm.RefreshAsync(() => leaderboardListPortal.FetchAsync(mainJsonData, ""));

                    _gameTypeList = (await gameTypeListPortal.FetchAsync()).ToList();
                    _sportList = (await sportListPortal.FetchAsync()).ToList();
                    _tournamentYearList = (await leaderboardTournamentYearListPortal.FetchAsync()).ToList();
                    
                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"{Localizer["Error_InitializationFailed"]}: {ex.Message}");
                // Optionally log the error
            }

            _loadStatus.FirstInitIsDone = true;
        }

        private async Task FilterTournamentName()
        {
            if (tournamentId != null && tournamentId != Guid.Empty)
            {
                // If a specific tournament is provided, filter the leaderboard by that tournament
                var tournament = await tournamentPortal.FetchAsync(tournamentId);
                if (tournament != null)
                {
                    _tournamentNameDebounceString.Filter = tournament.Name;
                    if (tournamentNameFilter != null)
                    {
                        tournamentNameFilter!.TextValue = tournament.Name;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineItemsProviderLambda()
        {
            _leaderboardListProvider = async req =>
            {
                try
                {
                    var leaderboardListQueryPageObject = new LeaderboardListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        EntryNameSearchTerm = _entryNameDebounceString.Filter.Trim(),
                        TournamentNameSearchTerm = _tournamentNameDebounceString.Filter.Trim(),
                        UsernameSearchTerm = _usernameDebounceString.Filter.Trim(),
                        GameTypeSearchTerm = _gameTypeKey,
                        SportSearchTerm = _sportKey,
                        TournamentYearSearchTerm = _tournamentYear
                    };

                    string jsonData = JsonConvert.SerializeObject(leaderboardListQueryPageObject);
                    await vm.RefreshAsync(() => leaderboardListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyLeaderboardListTotalCount.FetchAsync(jsonData)).TotalCount;

                    StateHasChanged();

                    if (vm.Model != null)
                    {

                        return GridItemsProviderResult.From(
                            items: vm.Model.ToList(),
                            totalItemCount: _totalCount);
                    }
                    else
                    {
                        return GridItemsProviderResult.From(
                            items: (List<Leaderboard>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"{Localizer["Error_DataFetchFailed"]}: {ex.Message}");
                    // Optionally log the error
                    return GridItemsProviderResult.From<Leaderboard>(
                        items: (List<Leaderboard>)[],
                        totalItemCount: 0);
                }
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="newPageSize"></param>
        /// <returns></returns>
        private async Task NewPageSize(int newPageSize)
        {
            await _pagination.SetCurrentPageIndexAsync(0);
            _pagination.ItemsPerPage = newPageSize;
        }
    }
}
