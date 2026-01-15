using Ignyte.MOTB.BusinessLayer.Leaderboards;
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
        [Parameter] public Guid? GroupToTournamentKey { get; set; }

        [Parameter] public bool ScoringStarted { get; set; } = false;

        [Parameter] public bool IsReadOnly { get; set; } = false;

        private const int TimerValue = 300;

        private readonly DebounceFilterString _entryNameDebounceString = new();
        private readonly DebounceFilterString _usernameDebounceString = new();

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<Leaderboard> _leaderboardListGrid = new();
        private bool IsInteractive { get; set; }

        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string EntryName => string.IsNullOrEmpty(_entryNameDebounceString.Filter) ? Localizer["Table_EntryName"] : $"{Localizer["Table_EntryName"]} (F)";
        private string Player => string.IsNullOrEmpty(_usernameDebounceString.Filter) ? Localizer["Table_Player"] : $"{Localizer["Table_Player"]} (F)";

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

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var mainPageObject = new LeaderboardListQueryPageObject()
                    {
                        GroupToTournamentKey = GroupToTournamentKey
                    };
                    string mainJsonData = JsonConvert.SerializeObject(mainPageObject);
                    await vm.RefreshAsync(() => leaderboardListPortal.FetchAsync(mainJsonData, ""));

                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"{Localizer["Error_InitializationFailed"]}: {ex.Message}");
                // Optionally log the error
            }
        }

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
