using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournamentViews;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class Groups : CustomComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery]
        public bool SuccessSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery]
        public Guid JoinGroupId { get; set; } = Guid.Empty;

        private const int TimerValue = 300;
        private readonly DebounceFilterString _groupNameDebounceString = new DebounceFilterString();
        private readonly DebounceFilterString _tournamentNameDebounceString = new DebounceFilterString();

        private List<Group> _listGroupsForCurrentUser = new List<Group>();
        private List<GameTypeFilter> _listGameTypes = new List<GameTypeFilter>();
        private int _totalCount;

        public Groups()
        {
        }

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        private QuickGrid<GroupToTournamentView> _groupViewListGrid = new();
        private GridItemsProvider<GroupToTournamentView>? _groupViewListProvider;

        public bool IsInteractive { get; set; }

        private Guid _gameTypeIdFilter = Guid.Empty;

        private string _renderMode = "unknown";

        private string GroupName => string.IsNullOrEmpty(_groupNameDebounceString.Filter) ? Localizer["Table_GroupName"] : $"{Localizer["Table_GroupName"]} (F)";
        private string TournamentName => string.IsNullOrEmpty(_tournamentNameDebounceString.Filter) ? Localizer["Table_TournamentName"] : $"{Localizer["Table_TournamentName"]} (F)";
        private string GameTypeName => _gameTypeIdFilter == Guid.Empty ? Localizer["Table_GameType"] : $"{Localizer["Table_GameType"]} (F)";


        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void GroupNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_groupNameDebounceString.Filter == (string)e.Value) return;
            _groupNameDebounceString.Timer?.Dispose();
            _groupNameDebounceString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _groupNameDebounceString.Filter = (string)e.Value;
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
            if (_tournamentNameDebounceString.Filter == (string)e.Value) return;
            _tournamentNameDebounceString.Timer?.Dispose();
            _tournamentNameDebounceString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _tournamentNameDebounceString.Filter = (string)e.Value;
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

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vmView.Model.Remove(vmView.Model.First(p => p.Key == key));
            await vmView.Model.SaveAndMergeAsync();
            StateHasChanged();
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
                    SortBy = string.Empty,
                    GroupIsSystemSearchTerm = false,
                };

                string mainViewJsonData = JsonConvert.SerializeObject(mainCriteriaView);
                await vmView.RefreshAsync(() => groupToTournamentViewListPortal.FetchAsync(mainViewJsonData, "groupspublic"));

                await groupToUserViewModel.RefreshAsync(() => groupToUserPortal.CreateAsync());

                if (SuccessSave)
                {
                    TNS.ShowSuccess("Successfully saved group");
                }

                if (JoinGroupId != Guid.Empty)
                {
                    await JoinGroup(JoinGroupId);
                }

                var currentUserId = await GetUserId();
                _listGroupsForCurrentUser = (await groupListPortal.FetchAsync(currentUserId)).ToList();
                _listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList().Select(g => new GameTypeFilter() { Key = g.Key, Name = g.Name }).ToList();
                var gameTypeAll = new GameTypeFilter() { Key = Guid.Empty, Name = "All" };
                _listGameTypes.Insert(0, gameTypeAll);

                GroupListProviderInit();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private async Task JoinGroup(Guid groupId)
        {
            // Validate if user is already group member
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

                    if (groupToUserViewModel.Exception == null)
                    {
                        NavigationManagerInstance
                            .NavigateTo(
                                NavigationManagerInstance
                                    .GetUriWithQueryParameters($"/customer/editgroup/{groupId}",
                                        new Dictionary<string, object?>
                                        {
                                            ["successSave"] = true
                                        }));
                    }
                    else
                    {
                        throw groupToUserViewModel.Exception ?? new Exception("Group join failed");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Failed to join group");
                    TNS.ShowError(" Failed to join group");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void GroupListProviderInit()
        {
            _groupViewListProvider = async req =>
            {
                var sortByProperty = req.GetSortByProperties().FirstOrDefault();

                var queryPageObject = new GroupToTournamentViewListQueryPageObject()
                {
                    Skip = req.StartIndex,
                    Take = req.Count,
                    SortBy = sortByProperty.PropertyName,
                    SortDirection = sortByProperty.Direction,
                    GroupNameSearchTerm = _groupNameDebounceString.Filter.Trim(),
                    TournamentNameSearchTerm = _tournamentNameDebounceString.Filter.Trim(),
                    GameTypeKeySearchTerm = _gameTypeIdFilter,
                    GroupIsSystemSearchTerm = false
                };

                string jsonData = JsonConvert.SerializeObject(queryPageObject);
                await vmView.RefreshAsync(() => groupToTournamentViewListPortal.FetchAsync(jsonData, ""));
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
