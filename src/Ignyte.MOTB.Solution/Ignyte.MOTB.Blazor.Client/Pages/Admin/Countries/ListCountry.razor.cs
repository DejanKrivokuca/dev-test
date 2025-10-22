using Ignyte.MOTB.BusinessLayer.Countries;
using Ignyte.MOTB.DataAccess.Countries.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Ignyte.MOTB.RazorComponents.RenderModeElements;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Countries
{
    public partial class ListCountry : ComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery(Name = "successSave")]
        public bool SuccessSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery(Name = "successDelete")]
        public bool SuccessDelete { get; set; } = false;

        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerValue;
        private Timer? _timerDescription;

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<Country> _countryListGrid = new();
        private bool IsInteractive { get; set; }

        private string _nameFilter = string.Empty;
        private string _codeFilter = string.Empty;
        private string _phoneCodeFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string Code => string.IsNullOrEmpty(_codeFilter) ? "Code" : "Code (F)";
        private string PhoneCode => string.IsNullOrEmpty(_phoneCodeFilter) ? "PhoneCode" : "PhoneCode (F)";

        private GridItemsProvider<Country>? _countryListProvider;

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

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var mainEntryListQueryPageObject = new CountryListQueryPageObject();
                    string mainJsonData = JsonConvert.SerializeObject(mainEntryListQueryPageObject);
                    await vm.RefreshAsync(() => countryListPortal.FetchAsync(mainJsonData,""));

                    if (SuccessSave)
                    {
                        TNS.ShowSuccess("Country added successfully");
                    }

                    if (SuccessDelete)
                    {
                        TNS.ShowSuccess("Country deleted successfully");
                    }

                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }
        }

        private void DefineItemsProviderLambda()
        {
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
