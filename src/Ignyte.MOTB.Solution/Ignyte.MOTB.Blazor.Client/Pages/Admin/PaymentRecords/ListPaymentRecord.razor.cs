using System.Globalization;
using Ignyte.MOTB.BusinessLayer.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.PaymentRecords
{
    public partial class ListPaymentRecord : CustomComponentBase
    {		
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successDelete { get; set; } = false;
        
        private const int TimerValue = 300;

        private readonly DebounceFilterString _fullUserNameDebounceString = new DebounceFilterString();
        private readonly DebounceFilterString _groupNameDebounceString = new DebounceFilterString();
        private readonly DebounceFilterString _stripeStatusDebounceString = new DebounceFilterString();
        private readonly DebounceFilterDecimal _stripeAmountDebounceDecimal = new DebounceFilterDecimal();

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<PaymentRecord> _paymentRecordListGrid = new();
        public bool IsInteractive { get; set; }

        private string _renderMode = "unknown";
        private int _totalCount = 0;
        private string _wasSuccess = "All";

        private string FullUserName => string.IsNullOrEmpty(_fullUserNameDebounceString.Filter) ? Localizer["Table_FullUserName"] : $"{Localizer["Table_FullUserName"]} (F)";
        private string GroupName => string.IsNullOrEmpty(_groupNameDebounceString.Filter) ? Localizer["Table_GroupName"] : $"{Localizer["Table_GroupName"]} (F)";
        private string StripeStatus => string.IsNullOrEmpty(_stripeStatusDebounceString.Filter) ? Localizer["Table_StripeStatus"] : $"{Localizer["Table_StripeStatus"]} (F)";
        private string StripeAmount => _stripeAmountDebounceDecimal.Filter <= 0 ? Localizer["Table_StripeAmount"] : $"{Localizer["Table_StripeAmount"]} (F)";
        private string WasSuccess => (string.IsNullOrEmpty(_wasSuccess) || _wasSuccess.Equals("All")) ? Localizer["Table_WasSuccess"] : $"{Localizer["Table_WasSuccess"]} (F)";

        private string DateTimePurchased =>
            _fromDateTimePurchased.Equals(_toDateTimePurchased) ? Localizer["Table_DateTimePurchased"] : $"{Localizer["Table_DateTimePurchased"]} (F)";

        private GridItemsProvider<PaymentRecord>? _paymentRecordListProvider;


        private DateTime? _fromDateTimePurchased;
        private DateTime? FromDateTimePurchased
        {
            get => _fromDateTimePurchased;
            set
            {
                if (_fromDateTimePurchased.Equals(value)) return;

                _fromDateTimePurchased = value;
                _ = FromDateTimeUpdatedChanged(_fromDateTimePurchased);
            }
        }

        private DateTime? _toDateTimePurchased;
        private DateTime? ToDateTimePurchased
        {
            get => _toDateTimePurchased;
            set
            {
                if (_toDateTimePurchased.Equals(value)) return;

                _toDateTimePurchased = value;
                _ = ToDateTimeUpdatedChanged(_toDateTimePurchased);
            }
        }

        #region Filter methods

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void FullUserNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_fullUserNameDebounceString.Filter == (string)e.Value) return;

            _fullUserNameDebounceString.Timer?.Dispose();
            _fullUserNameDebounceString.Timer = new Timer(async void (_) =>
            {
                try
                {
                    await InvokeAsync(async () =>
                    {
                        _fullUserNameDebounceString.Filter = (string)e.Value;
                        await (_paymentRecordListGrid.RefreshDataAsync()).ConfigureAwait(false);
                    });
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error in FullUserNameClicked");
                }
                finally
                {
                    _fullUserNameDebounceString.Timer?.Dispose();
                    _fullUserNameDebounceString.Timer = null;
                }
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void GroupNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_groupNameDebounceString.Filter == (string)e.Value) return;

            _groupNameDebounceString.Timer?.Dispose();
            _groupNameDebounceString.Timer = new Timer(async void (_) =>
            {
                try
                {
                    await InvokeAsync(async () =>
                    {
                        _groupNameDebounceString.Filter = (string)e.Value;
                        await (_paymentRecordListGrid.RefreshDataAsync()).ConfigureAwait(false);
                    });
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error in GroupNameClicked");
                }
                finally
                {
                    _groupNameDebounceString.Timer?.Dispose();
                    _groupNameDebounceString.Timer = null;
                }
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void StripeStatusClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_stripeStatusDebounceString.Filter == (string)e.Value) return;

            _stripeStatusDebounceString.Timer?.Dispose();
            _stripeStatusDebounceString.Timer = new Timer(async void (_) =>
            {
                try
                {
                    await InvokeAsync(async () =>
                    {
                        _stripeStatusDebounceString.Filter = (string)e.Value;
                        await (_paymentRecordListGrid.RefreshDataAsync()).ConfigureAwait(false);
                    });
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error in StripeStatusClicked");
                }
                finally
                {
                    _stripeStatusDebounceString.Timer?.Dispose();
                    _stripeStatusDebounceString.Timer = null;
                }
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void StripeAmountClicked(ChangeEventArgs e)
        {
            if (e?.Value is null) return;

            if (!decimal.TryParse(
                    e.Value.ToString(),                   
                    NumberStyles.Number,                  
                    CultureInfo.CurrentCulture,           
                    out var newValue))
            {
                return;
            }

            if (_stripeAmountDebounceDecimal.Filter == newValue) return;

            _stripeAmountDebounceDecimal.Timer?.Dispose();
            _stripeAmountDebounceDecimal.Timer = new Timer(async void (_) =>
            {
                try
                {
                    await InvokeAsync(async () =>
                    {
                        _stripeAmountDebounceDecimal.Filter = newValue;
                        await (_paymentRecordListGrid.RefreshDataAsync()).ConfigureAwait(false);
                    });
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error in StripeStatusClicked");
                }
                finally
                {
                    _stripeAmountDebounceDecimal.Timer?.Dispose();
                    _stripeAmountDebounceDecimal.Timer = null;
                }
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="upToDate"></param>
        private async Task FromDateTimeUpdatedChanged(DateTime? upToDate)
        {
            if (_toDateTimePurchased < _fromDateTimePurchased)
            {
                _toDateTimePurchased = _fromDateTimePurchased;
            }

            await InvokeAsync(async () =>
            {
                await _paymentRecordListGrid!.RefreshDataAsync();
                StateHasChanged();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="upToDate"></param>
        private async Task ToDateTimeUpdatedChanged(DateTime? upToDate)
        {
            if (_toDateTimePurchased < _fromDateTimePurchased)
            {
                _toDateTimePurchased = _fromDateTimePurchased;
            }

            await InvokeAsync(async () =>
            {
                await _paymentRecordListGrid!.RefreshDataAsync();
                StateHasChanged();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private async Task WasSuccessFilterChanged(ChangeEventArgs arg)
        {
            if (arg.Value != null)
            {
                _wasSuccess = arg.Value?.ToString() ?? string.Empty;
            }
            else
            {
                _wasSuccess = string.Empty;
            }

            await _paymentRecordListGrid.RefreshDataAsync();
        }

        #endregion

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
                        FullUserNameSearchTerm = _fullUserNameDebounceString.Filter,
                        GroupNameSearchTerm = _groupNameDebounceString.Filter,
                        StripeStatusSearchTerm = _stripeStatusDebounceString.Filter,
                        FromDateTimePurchased = _fromDateTimePurchased,
                        ToDateTimePurchased = _toDateTimePurchased,
                        WasSuccessSearchTerm = _wasSuccess,
                        StripeAmountSearchTerm = _stripeAmountDebounceDecimal.Filter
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

