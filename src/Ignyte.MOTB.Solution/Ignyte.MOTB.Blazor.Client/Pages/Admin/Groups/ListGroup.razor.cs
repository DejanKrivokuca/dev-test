using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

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

        private string onlyOngoing = "All";
        private string onlyOfficial = GroupListQueryPageObject.OfficialFilter.All;

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

        private QuickGrid<Group> _groupListGrid = new();

        public bool IsInteractive { get; set; }

        private string _nameFilter = string.Empty;
        private string _shortNameFilter = string.Empty;

        private string _renderMode = "unknown";

        private string Name => string.IsNullOrEmpty(_nameFilter) ? Localizer["Table_Name"] : $"{Localizer["Table_Name"]} (F)";
        private string ShortName => string.IsNullOrEmpty(_shortNameFilter) ? Localizer["Table_ShortName"] : $"{Localizer["Table_ShortName"]} (F)";

        private GridItemsProvider<Group>? _groupListProvider;
        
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


        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupType"></param>
        /// <returns></returns>

        private async Task GroupTypeChanged(string? groupType)
        {
            onlyOngoing = groupType ?? Constants.Group.Type.All;
            await InvokeAsync(async () =>
            {
                await _groupListGrid.RefreshDataAsync();
            });
        }

        #endregion

        private async Task DeleteGroup(Group? group)
        {
            try
            {
                if (group == null) return;

                await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(group.Key));

                if (vmGroup.Model != null)
                {
                    vmGroup.Model.Delete();
                    await vmGroup.SaveAsync();

                    if (vmGroup.Exception == null)
                    {
                        TNS.ShowSuccess(Localizer["Success_GroupDeleted"]);
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmGroup.ViewModelErrorText);
                        TNS.ShowError(Localizer["Error_GroupDeleteFailed", vmGroup.ViewModelErrorText]);
                    }
                }
                else
                {
                    Logger.LogError("Delete failed. Element not in list");
                    TNS.ShowError(Localizer["Error_GroupDeleteNotInList"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError(Localizer["Error_GroupDeleteFailedWithException", ex.Message]);
            }
            finally
            {
                StateHasChanged();
                await _groupListGrid.RefreshDataAsync();
            }
        }

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                var mainGroupListQueryPageObject = new GroupListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainGroupListQueryPageObject);
                await vm.RefreshAsync(() => groupListPortal.FetchAsync(mainJsonData, ""));

                DefineItemsProviderLambda();
            }

            if (successSave)
            {
                TNS.ShowSuccess(Localizer["Success_GroupSaved"]);
            }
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
