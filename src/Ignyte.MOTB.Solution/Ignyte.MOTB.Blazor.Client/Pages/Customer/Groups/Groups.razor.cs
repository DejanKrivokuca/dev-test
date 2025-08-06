using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class Groups : CustomComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery]
        public Guid joinGroupId { get; set; } = Guid.Empty;

        private const int TimerValue = 300;
        private Timer? _timerGroupName;
        private Timer? _timerTournamentName;
        public List<Group> listGroupsForCurrentUser = new List<Group>();
        public List<GameTypeFilter> listGameTypes = new List<GameTypeFilter>();
        private int _totalCount;

        public Groups()
        {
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
                    await _groupListGrid.RefreshDataAsync().ConfigureAwait(false);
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
                    await _groupListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        string onlyOngoing = "All";

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        QuickGrid<GroupToTournament> _groupListGrid = new();

        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        string _groupNameFilter = string.Empty;
        string _tournamentNameFilter = string.Empty;
        Guid _gameTypeIdFilter = Guid.Empty;

        private string _renderMode = "unknown";

        private string GroupName => string.IsNullOrEmpty(_groupNameFilter) ? "GroupName" : "GroupName (F)";
        private string TournamentName => string.IsNullOrEmpty(_tournamentNameFilter) ? "Tournament name" : "Tournament name (F)";

        GridItemsProvider<GroupToTournament>? _groupListProvider;

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vm.Model.Remove(vm.Model.First(p => p.Key == key));
            await vm.Model.SaveAndMergeAsync();
            StateHasChanged();
            await _groupListGrid.RefreshDataAsync();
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
                var mainCriteria = new GroupToTournamentListQueryPageObjectCriteria(new GroupToTournamentListQueryPageObject()
                {
                    SortBy = DefaultSortOptions.SortBy,
                    SortDirection = DefaultSortOptions.SortDirection
                });
                await vm.RefreshAsync(() => groupToTournamentListPortal.FetchAsync(mainCriteria));
                await groupToUserViewModel.RefreshAsync(() => groupToUserPortal.CreateAsync());

                if (successSave)
                {
                    TNS.ShowSuccessForServer("Successfully saved group");
                }

                if (joinGroupId != Guid.Empty)
                {
                    await JoinGroup(joinGroupId);
                }

                var currentUserId = await GetUserId();
                listGroupsForCurrentUser = (await groupListPortal.FetchAsync(currentUserId)).ToList();
                listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList().Select(g => new GameTypeFilter() { Key = g.Key, Name = g.Name }).ToList();
                var gameTypeAll = new GameTypeFilter() { Key = Guid.Empty, Name = "All" };
                listGameTypes.Insert(0, gameTypeAll);

                GroupListProviderInit();
            }
        }

        private async Task PublicFilterChanged(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                onlyOngoing = e.Value?.ToString() ?? string.Empty;
            }
            else
            {
                onlyOngoing = string.Empty;
            }

            await _groupListGrid.RefreshDataAsync();
        }

        public async void clickJoin(Guid groupId)
        {
            await JoinGroup(groupId);
        }

        private async Task JoinGroup(Guid groupId)
        {
            // Validate if user is already group memeber
            var currentUserId = await GetUserId();
            var listGroupsToUser = (await groupToUserListPortal.FetchAsync(currentUserId)).ToList();
            if (listGroupsToUser.Any(userGroup => userGroup.TGroupKey == groupId))
            {
                NavigationManagerInstance
                        .NavigateTo(
                            NavigationManagerInstance
                                .GetUriWithQueryParameters($"/customer/editgroup/{groupId}",
                                    new Dictionary<string, object?>
                                    {
                                        ["alreadyJoined"] = true
                                    }));

            }
            else
            {
                // Add user to group
                try
                {

                    var currentUsername = await GetUserName();
                    groupToUserViewModel.Model.TGroupKey = groupId;
                    groupToUserViewModel.Model.TIdentityUserId = currentUserId;
                    groupToUserViewModel.Model.CreatedBy = currentUsername;

                    await groupToUserViewModel.SaveAsync();
                    NavigationManagerInstance
                            .NavigateTo(
                                NavigationManagerInstance
                                    .GetUriWithQueryParameters($"/customer/editgroup/{groupId}",
                                        new Dictionary<string, object?>
                                        {
                                            ["successSave"] = true
                                        }));
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Failed to join group");
                    TNS.ShowErrorForServer(" Failed to join group");
                }
            }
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
            await _groupListGrid.RefreshDataAsync();
        }

        private void GroupListProviderInit()
        {
            _groupListProvider = async req =>
            {
                var sortByProperty = req.GetSortByProperties().FirstOrDefault();

                var groupListQueryPageObject = new GroupToTournamentListQueryPageObject()
                {
                    Skip = req.StartIndex,
                    Take = req.Count,
                    SortBy = !string.IsNullOrEmpty(sortByProperty.PropertyName) ? sortByProperty.PropertyName : DefaultSortOptions.SortBy,
                    SortDirection = sortByProperty.Direction != SortDirection.Auto ? sortByProperty.Direction : DefaultSortOptions.SortDirection,
                    GroupNameSearchTerm = _groupNameFilter.Trim(),
                    TournamentNameSearchTerm = _tournamentNameFilter.Trim(),
                    GameTypeKeySearchTerm = _gameTypeIdFilter
                };

                string jsonData = JsonConvert.SerializeObject(groupListQueryPageObject);
                await vm.RefreshAsync(() => groupToTournamentListPortal.FetchAsync(jsonData, ""));
                _totalCount = (await readOnlyGroupToTournamentListTotalCountPortal.FetchAsync(jsonData)).TotalCount;

                StateHasChanged();
                if (vm.Model != null)
                {
                    return GridItemsProviderResult.From(
                        items: vm.Model.ToList(),
                        totalItemCount: _totalCount);
                }
                else
                {
                    return GridItemsProviderResult.From<GroupToTournament>(
                        items: [],
                        totalItemCount: 0);
                }
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="changeEventArgs"></param>
        /// <returns></returns>
        private async Task NewPageSize(ChangeEventArgs changeEventArgs)
        {
            if (changeEventArgs.Value is not null)
            {
                var selectedValue = (int)Convert.ChangeType(changeEventArgs.Value, typeof(int));
                await _pagination.SetCurrentPageIndexAsync(0);
                _pagination.ItemsPerPage = selectedValue;
            }
        }

        private static class DefaultSortOptions
        {
            public static string SortBy = "DateCreated";
            public static SortDirection SortDirection = SortDirection.Descending;
        }
    }
}
