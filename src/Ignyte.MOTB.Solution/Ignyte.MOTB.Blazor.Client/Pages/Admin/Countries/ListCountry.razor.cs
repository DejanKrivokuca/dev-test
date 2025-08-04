using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.Countries;
using Ignyte.MOTB.DataAccess.Countries.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;
using Telerik.Blazor;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Countries
{
    public partial class ListCountry : ComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery]
        public string? success { get; set; }

        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerValue;
        private Timer? _timerDescription;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Countries.Country> _countryListGrid = new();
        public bool IsInteractive { get; set; }

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _nameFilter = string.Empty;
        private string _codeFilter = string.Empty;
        private string _phoneCodeFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string Code => string.IsNullOrEmpty(_codeFilter) ? "Code" : "Code (F)";
        private string PhoneCode => string.IsNullOrEmpty(_phoneCodeFilter) ? "PhoneCode" : "PhoneCode (F)";

        GridItemsProvider<Country>? _countryListProvider;

        public ListCountry()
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
                    await (_countryListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void CodeClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_codeFilter == (string)e.Value) return;

            _timerValue?.Dispose();
            _timerValue = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _codeFilter = (string)e.Value;
                    await (_countryListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void PhoneCodeClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_phoneCodeFilter == (string)e.Value) return;

            _timerDescription?.Dispose();
            _timerDescription = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _phoneCodeFilter = (string)e.Value;
                    await (_countryListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteCountry(Guid? key)
        {
            try
            {
                if (key == null) return;
                vm.Model.Remove(vm.Model.First(p => p.Key == key));
                await vm.Model.SaveAndMergeAsync();
                StateHasChanged();
                await _countryListGrid.RefreshDataAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError($"Delete failed: {ex.Message}");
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
                        _countryListGrid.RefreshDataAsync();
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

                var mainCriteria = new CountryListQueryPageObjectCriteria(new CountryListQueryPageObject());
                await vm.RefreshAsync(() => countryListPortal.FetchAsync(mainCriteria));

                if (success == "true")
                {
                    TNS.ShowSuccess("Country added successfully");
                }

                _countryListProvider = async req =>
                {
                    try
                    {
                        var countryListQueryPageObject = new CountryListQueryPageObject()
                        {
                            Skip = req.StartIndex,
                            Take = req.Count,
                            SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                            SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                            NameSearchTerm = _nameFilter.Trim(),
                            CodeSearchTerm = _codeFilter.Trim(),
                            PhoneCodeSearchTerm = _phoneCodeFilter.Trim()
                        };

                        string jsonData = JsonConvert.SerializeObject(countryListQueryPageObject);
                        await vm.RefreshAsync(() => countryListPortal.FetchAsync(jsonData, ""));
                        _totalCount = (await readOnlyCountryListTotalCount.FetchAsync(jsonData)).TotalCount;

                        // var criteria = countryListQueryPageObject != null ? new CountryListQueryPageObjectCriteria(countryListQueryPageObject) : new CountryListQueryPageObjectCriteria(new CountryListQueryPageObject());
                        // await vm.RefreshAsync(() => countryListPortal.FetchAsync(criteria));
                        // _totalCount = (await countryListTotalCountPortal.FetchAsync(criteria)).TotalCount;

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
                                items: (List<Country>) [],
                                totalItemCount: 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Data fetch failed.");
                        TNS.ShowError($"Data fetch failed: {ex.Message}");
                        // Optionally log the error
                        return GridItemsProviderResult.From<Country>(
                            items: (List<Country>) [],
                            totalItemCount: 0);
                    }
                };
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }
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
