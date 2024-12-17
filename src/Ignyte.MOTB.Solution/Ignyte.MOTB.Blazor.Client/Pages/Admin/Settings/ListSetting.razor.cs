using Csla;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.Settings;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Settings
{
    public partial class ListSetting : ComponentBase
    {
        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerValue;
        private Timer? _timerDescription;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Settings.Setting> _settingListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _nameFilter = string.Empty;
        private string _valueFilter = string.Empty;
        private string _descriptionFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string Value => string.IsNullOrEmpty(_valueFilter) ? "Value" : "Value (F)";
        private string Description => string.IsNullOrEmpty(_descriptionFilter) ? "Description" : "Description (F)";

        GridItemsProvider<Setting>? _settingListProvider;

        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        public ListSetting()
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
                    await (_settingListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void ValueClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_valueFilter == (string)e.Value) return;

            _timerValue?.Dispose();
            _timerValue = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _valueFilter = (string)e.Value;
                    await (_settingListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void DescriptionClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_descriptionFilter == (string)e.Value) return;

            _timerDescription?.Dispose();
            _timerDescription = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _descriptionFilter = (string)e.Value;
                    await (_settingListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteSetting(Guid? key)
        {
            try
            {
                if (key == null) return;
                vm.Model.Remove(vm.Model.First(p => p.Key == key));
                await vm.Model.SaveAndMergeAsync();
                StateHasChanged();
                await _settingListGrid.RefreshDataAsync();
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
                        _settingListGrid.RefreshDataAsync();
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

                var mainCriteria = new SettingListQueryPageObjectCriteria(new SettingListQueryPageObject());
                await vm.RefreshAsync(() => settingListPortal.FetchAsync(mainCriteria));

                if (successSave)
                {
                    NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully saved settings"));
                }

                _settingListProvider = async req =>
                {
                    try
                    {
                        var settingListQueryPageObject = new SettingListQueryPageObject()
                        {
                            Skip = req.StartIndex,
                            Take = req.Count,
                            SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                            SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                            NameSearchTerm = _nameFilter.Trim(),
                            ValueSearchTerm = _valueFilter.Trim(),
                            DescriptionSearchTerm = _descriptionFilter.Trim()
                        };

                        string jsonData = JsonConvert.SerializeObject(settingListQueryPageObject);
                        await vm.RefreshAsync(() => settingListPortal.FetchAsync(jsonData, ""));
                        _totalCount = (await readOnlySettingListTotalCount.FetchAsync(jsonData)).TotalCount;

                        // var criteria = settingListQueryPageObject != null ? new SettingListQueryPageObjectCriteria(settingListQueryPageObject) : new SettingListQueryPageObjectCriteria(new SettingListQueryPageObject());
                        // await vm.RefreshAsync(() => settingListPortal.FetchAsync(criteria));
                        // _totalCount = (await settingListTotalCountPortal.FetchAsync(criteria)).TotalCount;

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
                                items: (List<Setting>) [],
                                totalItemCount: 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Data fetch failed.");
                        _errorMessage = $"Data fetch failed: {ex.Message}";
                        // Optionally log the error
                        return GridItemsProviderResult.From<Setting>(
                            items: (List<Setting>) [],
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
