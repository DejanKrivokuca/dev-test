using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.Leaderboards;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using System.Reflection;
using Ignyte.MOTB.BusinessLayer.Game;
using Ignyte.MOTB.BusinessLayer.Sports;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Leaderboards
{
    public partial class ListLeaderboards : ComponentBase
    {
        private const int TimerValue = 300;

        private readonly DebounceFilter _entryNameDebounce = new DebounceFilter();
        private readonly DebounceFilter _tournamentNameDebounce = new DebounceFilter();
        private readonly DebounceFilter _usernameDebounce = new DebounceFilter();
        private Guid? _gameTypeKey = Guid.Empty;
        private Guid? _sportKey = Guid.Empty;
        private int? _tournamentYear;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Leaderboards.Leaderboard> _leaderboardListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private List<GameType> _gameTypeList = new List<GameType>();
        private List<Sport> _sportList = new List<Sport>();
        private List<LeaderboardTournamentYear> _tournamentYearList = new List<LeaderboardTournamentYear>();
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string EntryName => string.IsNullOrEmpty(_entryNameDebounce.Filter) ? "Entry name" : "Entry name (F)";
        private string TournamentName => string.IsNullOrEmpty(_tournamentNameDebounce.Filter) ? "TournamentName" : "Tournament name (F)";
        private string Player => string.IsNullOrEmpty(_usernameDebounce.Filter) ? "Player" : "Player (F)";

        private string GameType => _gameTypeKey.Equals(Guid.Empty) ? "Game type" : "Game type (F)";
        private string Sport => _sportKey.Equals(Guid.Empty) ? "Sport" : "Sport (F)";

        GridItemsProvider<Leaderboard>? _leaderboardListProvider;

        public ListLeaderboards()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void EntryNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_entryNameDebounce.Filter == (string)e.Value) return;

            _entryNameDebounce.Timer?.Dispose();
            _entryNameDebounce.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _entryNameDebounce.Filter = (string)e.Value;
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
            if (_tournamentNameDebounce.Filter == (string)e.Value) return;

            _tournamentNameDebounce.Timer?.Dispose();
            _tournamentNameDebounce.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _tournamentNameDebounce.Filter = (string)e.Value;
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
            if (_usernameDebounce.Filter == (string)e.Value) return;

            _usernameDebounce.Timer?.Dispose();
            _usernameDebounce.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _usernameDebounce.Filter = (string)e.Value;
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
                _errorMessage = $"Delete failed: {ex.Message}";
                // Optionally log the error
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
                        _leaderboardListGrid.RefreshDataAsync();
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
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                var mainCriteria = new LeaderboardListQueryPageObjectCriteria(new LeaderboardListQueryPageObject());
                await vm.RefreshAsync(() => leaderboardListPortal.FetchAsync(mainCriteria));

                _gameTypeList = (await gameTypeListPortal.FetchAsync()).ToList();
                _sportList = (await sportListPortal.FetchAsync()).ToList();
                _tournamentYearList = (await leaderboardTournamentYearListPortal.FetchAsync()).ToList();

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
                            EntryNameSearchTerm = _entryNameDebounce.Filter.Trim(),
                            TournamentNameSearchTerm = _tournamentNameDebounce.Filter.Trim(),
                            UsernameSearchTerm = _usernameDebounce.Filter.Trim(),
                            GameTypeSearchTerm = _gameTypeKey,
                            SportSearchTerm = _sportKey,
                            TournamentYearSearchTerm = _tournamentYear
                        };

                        string jsonData = JsonConvert.SerializeObject(leaderboardListQueryPageObject);
                        await vm.RefreshAsync(() => leaderboardListPortal.FetchAsync(jsonData, ""));
                        _totalCount = (await readOnlyLeaderboardListTotalCount.FetchAsync(jsonData)).TotalCount;

                        // var criteria = leaderboardListQueryPageObject != null ? new LeaderboardListQueryPageObjectCriteria(leaderboardListQueryPageObject) : new LeaderboardListQueryPageObjectCriteria(new LeaderboardListQueryPageObject());
                        // await vm.RefreshAsync(() => leaderboardListPortal.FetchAsync(criteria));
                        // _totalCount = (await leaderboardListTotalCountPortal.FetchAsync(criteria)).TotalCount;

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
                        _errorMessage = $"Data fetch failed: {ex.Message}";
                        // Optionally log the error
                        return GridItemsProviderResult.From<Leaderboard>(
                            items: (List<Leaderboard>)[],
                            totalItemCount: 0);
                    }
                };
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                _errorMessage = $"Initialization failed: {ex.Message}";
                // Optionally log the error
            }
        }
    }
}
