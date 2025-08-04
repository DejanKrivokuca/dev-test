using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.GroupLeaderboards;
using Ignyte.MOTB.DataAccess.GroupLeaderboards.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Leaderboards.Sections
{
    public partial class GroupViewLeaderboards
        : ComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;
        
        private const int TimerValue = 300;
        private Timer? _timerName;
        private int _totalCount;

        string onlyOngoing = "All";

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        QuickGrid<GroupLeaderboard> _groupListGrid = new();

        string _nameFilter = string.Empty;
        string _shortNameFilter = string.Empty;

        private string _renderMode = "unknown";

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string Players => "Players";
        private string AvgPoints => "Avg. Points";
        private string ShortName => string.IsNullOrEmpty(_shortNameFilter) ? "Short name" : "Short name (F)";

        GridItemsProvider<GroupLeaderboard>? _groupListProvider;
        public GroupViewLeaderboards()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void NameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_nameFilter == (string)e.Value) return;
            _timerName?.Dispose();
            _timerName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _nameFilter = (string)e.Value;
                    await _groupListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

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
            }
            return Task.CompletedTask;
        }


        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            //var mainCriteria = new GroupListLeaderboardsQueryPageObjectCriteria(new GroupListLeaderboardQueryPageObject());
            //await vm.RefreshAsync(() => groupListLeaderboardPortal.FetchAsync(mainCriteria));

            var mainGroupListQueryPageObject = new GroupListLeaderboardQueryPageObject();

            string mainJsonData = JsonConvert.SerializeObject(mainGroupListQueryPageObject);
            await vm.RefreshAsync(() => groupListLeaderboardPortal.FetchAsync(mainJsonData, ""));

            if (successSave)
            {
                TNS.ShowSuccess("Successfully saved group");
            }

            DefineItemsProviderLambda();
        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineItemsProviderLambda()
        {
            _groupListProvider = async req =>
            {
                var groupListQueryPageObject = new GroupListLeaderboardQueryPageObject()
                {
                    Skip = req.StartIndex,
                    Take = req.Count,
                    SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                    SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                    NameSearchTerm = _nameFilter.Trim(),
                    IsPublicSearchTerm = onlyOngoing
                };

                string jsonData = JsonConvert.SerializeObject(groupListQueryPageObject);
                await vm.RefreshAsync(() => groupListLeaderboardPortal.FetchAsync(jsonData, ""));
                _totalCount = (await readOnlyGroupListLeaderboardsTotalCountPortal.FetchAsync(jsonData)).TotalCount;

                //var criteria = new GroupListQueryPageObjectCriteria(groupListQueryPageObject);
                //await vm.RefreshAsync(() => grouptListPortal.FetchAsync(criteria));
                StateHasChanged();
                if (vm.Model != null)
                {
                    return GridItemsProviderResult.From(
                        items: vm.Model.ToList(),
                        totalItemCount: _totalCount);
                }
                else
                {
                    return GridItemsProviderResult.From<GroupLeaderboard>(
                        items: [],
                        totalItemCount: 0);
                }
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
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
    }
}
