using Csla;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.PaymentRecords
{
    public partial class ListPaymentRecord : ComponentBase
    {		
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successDelete { get; set; } = false;
        
        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerValue;
        private Timer? _timerDescription;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.PaymentRecords.PaymentRecord> _paymentRecordListGrid = new();
        public bool IsInteractive { get; set; }

        private string _nameFilter = string.Empty;
        private string _valueFilter = string.Empty;
        private string _descriptionFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string Value => string.IsNullOrEmpty(_valueFilter) ? "Value" : "Value (F)";
        private string Description => string.IsNullOrEmpty(_descriptionFilter) ? "Description" : "Description (F)";

        GridItemsProvider<PaymentRecord>? _paymentRecordListProvider;

        public ListPaymentRecord(){}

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
                    await (_paymentRecordListGrid.RefreshDataAsync()).ConfigureAwait(false);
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
                    await (_paymentRecordListGrid.RefreshDataAsync()).ConfigureAwait(false);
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
                    await (_paymentRecordListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeletePaymentRecord(Guid? key)
        {
            try
            {
                if (key == null) return;
                vm.Model.Remove(vm.Model.First(p => p.Key == key));
                await vm.Model.SaveAndMergeAsync();
                StateHasChanged();
                await _paymentRecordListGrid.RefreshDataAsync();
                TNS.ShowSuccess($"PaymentRecord is deleted.");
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
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var mainPaymentRecordListQueryPageObject = new PaymentRecordListQueryPageObject();
                    var mainJsonData = JsonConvert.SerializeObject(mainPaymentRecordListQueryPageObject);
                    await vm.RefreshAsync(() => paymentRecordListPortal.FetchAsync(mainJsonData, ""));

                    DefineListProviderLambda();
                }

                if (successSave)
                {
                    TNS.ShowSuccess("Successfully saved paymentRecords");
                }

                if (successDelete)
                {
                    TNS.ShowSuccess("Successfully deleted paymentRecords");
                }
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
        private void DefineListProviderLambda()
        {
            _paymentRecordListProvider = async req =>
            {
                try
                {
                    var paymentRecordListQueryPageObject = new PaymentRecordListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        NameSearchTerm = _nameFilter.Trim(),
                        ValueSearchTerm = _valueFilter.Trim(),
                        DescriptionSearchTerm = _descriptionFilter.Trim()
                    };

                    var jsonData = JsonConvert.SerializeObject(paymentRecordListQueryPageObject);
                    await vm.RefreshAsync(() => paymentRecordListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyPaymentRecordListTotalCount.FetchAsync(jsonData)).TotalCount;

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
                            items: (List<PaymentRecord>) [],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"Data fetch failed: {ex.Message}");
                    // Optionally log the error
                    return GridItemsProviderResult.From<PaymentRecord>(
                        items: (List<PaymentRecord>) [],
                        totalItemCount: 0);
                }
            };
        }
    }
}

