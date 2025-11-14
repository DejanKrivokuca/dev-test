using Ignyte.MOTB.BusinessLayer.GroupLeaderboards;
using Ignyte.MOTB.DataAccess.GroupLeaderboards.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Leaderboards.Sections
{
    public partial class GroupViewLeaderboards
        : ComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery(Name = "successSave")]
        public bool SuccessSave { get; set; } = false;

        private const int TimerValue = 300;
        private Timer? _timerName;
        private int _totalCount;

        private string _onlyOngoing = "All";

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        private QuickGrid<GroupLeaderboard> _groupListGrid = new();

        private string _nameFilter = string.Empty;

        public bool IsInteractive { get; set; }

        private string _renderMode = "unknown";

        private string Name => string.IsNullOrEmpty(_nameFilter) ? Localizer["Table_Name"] : $"{Localizer["Table_Name"]} (F)";
        private string Players => Localizer["Table_Players"];
        private string AvgPoints => Localizer["Table_AvgPoints"];

        private GridItemsProvider<GroupLeaderboard>? _groupListProvider;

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupType"></param>
        /// <returns></returns>
        private async Task GroupTypeChanged(string? groupType)
        {
            _onlyOngoing = groupType ?? Constants.Group.Type.All;
            await InvokeAsync(async () => { await _groupListGrid.RefreshDataAsync(); });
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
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
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();


                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    var mainGroupListQueryPageObject = new GroupListLeaderboardQueryPageObject();

                    string mainJsonData = JsonConvert.SerializeObject(mainGroupListQueryPageObject);
                    await vm.RefreshAsync(() => groupListLeaderboardPortal.FetchAsync(mainJsonData, ""));

                    if (SuccessSave)
                    {
                        TNS.ShowSuccess(Localizer["Success_GroupSaved"]);
                    }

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

        /// <summary>
        /// 
        /// </summary>
        private void DefineItemsProviderLambda()
        {
            _groupListProvider = async req =>
            {
                try
                {
                    var groupListQueryPageObject = new GroupListLeaderboardQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        NameSearchTerm = _nameFilter.Trim(),
                        IsPublicSearchTerm = _onlyOngoing
                    };

                    string jsonData = JsonConvert.SerializeObject(groupListQueryPageObject);
                    await vm.RefreshAsync(() => groupListLeaderboardPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyGroupListLeaderboardsTotalCountPortal.FetchAsync(jsonData)).TotalCount;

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
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"{Localizer["Error_DataFetchFailed"]}: {ex.Message}");
                    // Optionally log the error
                    return GridItemsProviderResult.From<GroupLeaderboard>(
                        items: (List<GroupLeaderboard>)[],
                        totalItemCount: 0);
                }
            };
        }
    }
}
