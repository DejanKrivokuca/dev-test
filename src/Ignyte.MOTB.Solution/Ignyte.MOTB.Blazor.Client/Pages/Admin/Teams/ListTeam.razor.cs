using Csla;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.Teams;
using Ignyte.MOTB.DataAccess.Teams.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Teams
{
    public partial class ListTeam : ComponentBase
    {
        [Parameter] public bool AsComponent { get; set; } = false;
        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerShortName;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<Team> _teamListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _nameFilter = string.Empty;
        private string _shortNameFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string ShortName => string.IsNullOrEmpty(_shortNameFilter) ? "Short name" : "Short name (F)";

        GridItemsProvider<Team>? _teamListProvider;

        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        public ListTeam()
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
                    await (_teamListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void ShortNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_shortNameFilter == (string)e.Value) return;

            _timerShortName?.Dispose();
            _timerShortName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _shortNameFilter = (string)e.Value;
                    await (_teamListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteTeam(Guid? key)
        {
            try
            {
                if (key == null) return;
                vm.Model.Remove(vm.Model.First(p => p.Key == key));
                await vm.Model.SaveAndMergeAsync();
                StateHasChanged();
                await _teamListGrid.RefreshDataAsync();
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
                        _teamListGrid.RefreshDataAsync();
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

                var mainTeamListQueryPageObject = new TeamListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainTeamListQueryPageObject);
                await vm.RefreshAsync(() => teamListPortal.FetchAsync(mainJsonData, ""));

                if (successSave)
                {
                    NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully saved team"));
                }

                _teamListProvider = async req =>
                {
                    try
                    {
                        var teamListQueryPageObject = new TeamListQueryPageObject()
                        {
                            Skip = req.StartIndex,
                            Take = req.Count,
                            SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                            SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                            NameSearchTerm = _nameFilter.Trim(),
                            ShortNameSearchTerm = _shortNameFilter.Trim(),
                        };

                        string jsonData = JsonConvert.SerializeObject(teamListQueryPageObject);
                        await vm.RefreshAsync(() => teamListPortal.FetchAsync(jsonData, ""));
                        _totalCount = (await readOnlyTeamListTotalCount.FetchAsync(jsonData)).TotalCount;

                        // var criteria = teamListQueryPageObject != null ? new TeamListQueryPageObjectCriteria(teamListQueryPageObject) : new TeamListQueryPageObjectCriteria(new TeamListQueryPageObject());
                        // await vm.RefreshAsync(() => teamListPortal.FetchAsync(criteria));
                        // _totalCount = (await teamListTotalCountPortal.FetchAsync(criteria)).TotalCount;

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
                                items: (List<Team>) [],
                                totalItemCount: 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Data fetch failed.");
                        _errorMessage = $"Data fetch failed: {ex.Message}";
                        // Optionally log the error
                        return GridItemsProviderResult.From<Team>(
                            items: (List<Team>) [],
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
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private async Task GoToPageAsync(int pageIndex)
        {
            await _pagination.SetCurrentPageIndexAsync(pageIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private string? PageButtonClass(int pageIndex)
            => _pagination.CurrentPageIndex == pageIndex ? "current" : null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private string? AriaCurrentValue(int pageIndex)
            => _pagination.CurrentPageIndex == pageIndex ? "page" : null;
    }
}

