using System.Diagnostics;
using Csla;
using Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Ignyte.MOTB.BusinessLayer.Groups;
using Telerik.Blazor.Components;
using System.Linq;
using Microsoft.AspNetCore.Components.Authorization;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class Groups : CustomComponentBase
    {
        private const int TimerValue = 300;
        private Timer? _timerGroupName;
        private Timer? _timerTournamentName;
        public List<Group> listGroupsForCurrentUser = new List<Group>();
        public List<GameTypeFilter> listGameTypes = new List<GameTypeFilter>();
        private int _totalCount;
        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery]
        public Guid joinGroupId { get; set; } = Guid.Empty;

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
                        _groupListGrid.RefreshDataAsync();
                    }
                }
            }
            return Task.CompletedTask;
        }


        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            var mainCriteria = new GroupToTournamentListQueryPageObjectCriteria(new GroupToTournamentListQueryPageObject());
            await vm.RefreshAsync(() => groupToTournamentListPortal.FetchAsync(mainCriteria));
            await groupToUserViewModel.RefreshAsync(() => groupToUserPortal.CreateAsync());

            if (successSave)
            {
                NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully saved group"));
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
                                        ["success"] = "alreadyjoined"
                                    }));

            }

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
            catch
            {
                NotificationReference?.Show(NotificationService.GetNotificationModel(NotificationService.NotificationType.Error, "groups"));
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
                var groupListQueryPageObject = new GroupToTournamentListQueryPageObject()
                {
                    Skip = req.StartIndex,
                    Take = req.Count,
                    SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                    SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                    GroupNameSearchTerm = _groupNameFilter.Trim(),
                    TournamentNameSearchTerm = _tournamentNameFilter.Trim(),
                    GameTypeSearchTerm = _gameTypeIdFilter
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
    }
}
