using Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournamentViews;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Groups
{
    public partial class Groups : ComponentBase
    {
        private const int TimerValue = 300;
        private Timer? _timerGroupName;
        private Timer? _timerTournamentName;
        private List<GameTypeFilter> _listGameTypes = new List<GameTypeFilter>();
        private int _totalCount;

        public Groups()
        {
        }

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<GroupToTournamentView> _groupViewListGrid = new();

        public bool IsInteractive { get; set; }

        private string _groupNameFilter = string.Empty;
        private string _tournamentNameFilter = string.Empty;
        private Guid _gameTypeIdFilter = Guid.Empty;

        private string _renderMode = "unknown";

        private string GroupName => string.IsNullOrEmpty(_groupNameFilter) ? "Group name" : "Group name (F)";
        private string TournamentName => string.IsNullOrEmpty(_tournamentNameFilter) ? "Tournament name" : "Tournament name (F)";
        private string GameTypeName => _gameTypeIdFilter == Guid.Empty ? "Game type" : "Game type (F)";

        private GridItemsProvider<GroupToTournamentView>? _groupViewListProvider;

        private string _quickGridCss = string.Empty;
        private string QuickGridCss
        {
            get { return _quickGridCss; }
            set { _quickGridCss = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void GroupNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_groupNameFilter == (string)e.Value) return;
            _timerGroupName?.Dispose();
            _timerGroupName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _groupNameFilter = (string)e.Value;
                    await _groupViewListGrid.RefreshDataAsync().ConfigureAwait(false);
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
            if (_tournamentNameFilter == (string)e.Value) return;
            _timerTournamentName?.Dispose();
            _timerTournamentName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _tournamentNameFilter = (string)e.Value;
                    await _groupViewListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        private async Task GameTypeFilterChanged(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                Guid.TryParse(e.Value.ToString(), out _gameTypeIdFilter);
            }
            else
            {
                _gameTypeIdFilter = Guid.Empty;
            }
            await _groupViewListGrid.RefreshDataAsync();
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                var mainCriteriaView = new GroupToTournamentViewListQueryPageObject()
                {
                    SortBy = string.Empty
                };

                string mainViewJsonData = JsonConvert.SerializeObject(mainCriteriaView);
                await vmView.RefreshAsync(() => groupToTournamentViewListPortal.FetchAsync(mainViewJsonData, "groupspublic"));

                _listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList().Select(g => new GameTypeFilter() { Key = g.Key, Name = g.Name }).ToList();
                var gameTypeAll = new GameTypeFilter() { Key = Guid.Empty, Name = "All" };
                _listGameTypes.Insert(0, gameTypeAll);

                GroupViewListProviderInit();
            }
        }

        private void GroupViewListProviderInit()
        {
            _groupViewListProvider = async req =>
            {
                var sortByProperty = req.GetSortByProperties().FirstOrDefault();

                var groupViewListQueryPageObject = new GroupToTournamentViewListQueryPageObject()
                {
                    Skip = req.StartIndex,
                    Take = req.Count,
                    SortBy = sortByProperty.PropertyName,
                    SortDirection = sortByProperty.Direction,
                    GroupNameSearchTerm = _groupNameFilter.Trim(),
                    TournamentNameSearchTerm = _tournamentNameFilter.Trim(),
                    GameTypeKeySearchTerm = _gameTypeIdFilter,
                };

                string jsonData = JsonConvert.SerializeObject(groupViewListQueryPageObject);
                await vmView.RefreshAsync(() => groupToTournamentViewListPortal.FetchAsync(jsonData, "groupspublic"));
                _totalCount = (await readOnlyGroupToTournamentViewListTotalCountPortal.FetchAsync(jsonData)).TotalCount;

                StateHasChanged();
                if (vmView.Model != null)
                {
                    return GridItemsProviderResult.From(
                        items: vmView.Model.ToList(),
                        totalItemCount: _totalCount);
                }
                else
                {
                    return GridItemsProviderResult.From<GroupToTournamentView>(
                        items: [],
                        totalItemCount: 0);
                }
            };
        }

        public void ClickJoin(Guid groupId)
        {
            try
            {
                NavigationManagerInstance.NavigateTo($"/customer/groups?joinGroupId={groupId}");
            }
            catch
            {
                TNS.ShowError($"Join to group error occurred.");
                Logger.LogError("Join to group error occurred.");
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
