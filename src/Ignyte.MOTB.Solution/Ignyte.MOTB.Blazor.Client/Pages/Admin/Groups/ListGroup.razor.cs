using Csla;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups
{
    public partial class ListGroup : ComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerShortName;
        private int _totalCount;
        
        string onlyOngoing = "All";
        string onlyOfficial = "All";

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        QuickGrid<Group> _groupListGrid = new();

        private string _errorMessage = string.Empty;
        //public TelerikNotification? NotificationReference { get; set; }
        public bool IsInteractive { get; set; }

        string _nameFilter = string.Empty;
        string _shortNameFilter = string.Empty;

        private string _renderMode = "unknown";

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string ShortName => string.IsNullOrEmpty(_shortNameFilter) ? "Short name" : "Short name (F)";

        GridItemsProvider<Group>? _groupListProvider;
        
        public ListGroup()
        {
        }

        #region Filter methods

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

        #endregion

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

                if (successSave)
                {
                    TNS.ShowSuccess("Successfully saved group");
                }
            }

            return base.OnAfterRenderAsync(firstRender);
        }


        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            var mainGroupListQueryPageObject = new GroupListQueryPageObject();
            string mainJsonData = JsonConvert.SerializeObject(mainGroupListQueryPageObject);
            await vm.RefreshAsync(() => groupListPortal.FetchAsync(mainJsonData, ""));

            DefineItemsProviderLambda();
        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineItemsProviderLambda()
        {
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
                    IsPublicSearchTerm = onlyOngoing,
                    IsOfficialSearchTerm = onlyOfficial
                };

                string jsonData = JsonConvert.SerializeObject(groupListQueryPageObject);
                await vm.RefreshAsync(() => groupListPortal.FetchAsync(jsonData, ""));
                _totalCount = (await readOnlyGroupListTotalCountPortal.FetchAsync(jsonData)).TotalCount;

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
        /// <param name="arg"></param>
        /// <returns></returns>
        private async Task OfficialFilterChanged(ChangeEventArgs arg)
        {
            if (arg.Value != null)
            {
                onlyOfficial = arg.Value?.ToString() ?? string.Empty;
            }
            else
            {
                onlyOfficial = string.Empty;
            }

            await _groupListGrid.RefreshDataAsync();
        }
    }
}
