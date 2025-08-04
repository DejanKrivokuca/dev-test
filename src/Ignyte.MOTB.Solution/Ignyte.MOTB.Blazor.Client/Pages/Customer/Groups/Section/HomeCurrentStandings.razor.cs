using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.Leaderboards;
using Ignyte.MOTB.BusinessLayer.Sports;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class HomeCurrentStandings : ComponentBase
    {
        private const int TimerValue = 300;

        private readonly DebounceFilterString _entryNameDebounceString = new DebounceFilterString();
        private readonly DebounceFilterString _usernameDebounceString = new DebounceFilterString();

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Leaderboards.Leaderboard> _leaderboardListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string EntryName => string.IsNullOrEmpty(_entryNameDebounceString.Filter) ? "Entry name" : "Entry name (F)";
        private string Player => string.IsNullOrEmpty(_usernameDebounceString.Filter) ? "Player" : "Player (F)";


        [Parameter]
        public Guid? GroupToTournamentKey { get; set; }

        GridItemsProvider<Leaderboard>? _leaderboardListProvider;

        public HomeCurrentStandings()
        {

        }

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
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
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
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                var mainPageObject = new LeaderboardListQueryPageObject()
                {
                    GroupToTournamentKey = GroupToTournamentKey
                };
                string mainJsonData = JsonConvert.SerializeObject(mainPageObject);
                await vm.RefreshAsync(() => leaderboardListPortal.FetchAsync(mainJsonData, ""));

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
                            UsernameSearchTerm = _usernameDebounceString.Filter.Trim(),
                            GroupToTournamentKey = GroupToTournamentKey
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
