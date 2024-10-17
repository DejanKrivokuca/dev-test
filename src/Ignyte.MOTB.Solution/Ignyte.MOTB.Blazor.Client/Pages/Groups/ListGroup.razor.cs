using Csla;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
namespace Ignyte.MOTB.Blazor.Client.Pages.Groups
{
    public partial class ListGroup : ComponentBase
    {
        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerShortName;
        private int _totalCount;
        public ListGroup()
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
                    await _groupListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        string onlyOngoing = "All";

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        QuickGrid<Group> _groupListGrid = new();

        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }


        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        string _nameFilter = string.Empty;
        string _shortNameFilter = string.Empty;

        private string _renderMode = "unknown";
        // private int _totalCount = 0;
        //*******************************************************************
        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string ShortName => string.IsNullOrEmpty(_shortNameFilter) ? "ShortName" : "ShortName (F)";

        GridItemsProvider<Group>? _groupListProvider;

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
                var localRenderMode = renderModeProvider.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                if (localRenderMode is RenderModeElements.RenderModes.WasmInteractive or RenderModeElements.RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    Logger.LogInformation($"---------------------- Usli u OnAfterRenderAsync za {_renderMode}");
                    Logger.LogInformation($"---------------------- U OnAfterRenderAsync za {vm.ViewModelErrorText}");
                    Logger.LogInformation($"---------------------- U OnAfterRenderAsync za {vm.Exception}");
                    if (localRenderMode is RenderModeElements.RenderModes.ServerInteractive)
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
            // Every page _must_ initialize the state manager
            await StateManager.InitializeAsync();

            var localRenderMode = renderModeProvider.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            var mainCriteria = new GroupListQueryPageObjectCriteria(new GroupListQueryPageObject());
            await vm.RefreshAsync(() => groupListPortal.FetchAsync(mainCriteria));

            _groupListProvider = async req =>
            {
                var groupListQueryPageObject = new GroupListQueryPageObject()
                {
                    Skip = req.StartIndex,
                    Take = req.Count,
                    SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                    SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                    NameSearchTerm = _nameFilter.Trim(),
                    ShortNameSearchTerm = _shortNameFilter.Trim(),
                    IsPublicSearchTerm = onlyOngoing
                };

                string jsonData = JsonConvert.SerializeObject(groupListQueryPageObject);
                await vm.RefreshAsync(() => groupListPortal.FetchAsync(jsonData, ""));
                _totalCount = (await readOnlyGroupListTotalCountPortal.FetchAsync(jsonData)).TotalCount;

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
                    return GridItemsProviderResult.From<Group>(
                        items: [],
                        totalItemCount: 0);
                }
            };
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
    }
}
