using Ignyte.MOTB.BusinessLayer.LogViewer;
using Ignyte.MOTB.DataAccess.LogViewer.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.LogViewer
{
    public partial class ListLog : CustomComponentBase
    {
        private const int TimerValue = 300;

        private readonly DebounceFilterString _messageDebounceString = new();
        private readonly DebounceFilterString _userIdDebounceString = new();

        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<LogItem> _logListGrid = new();
        public bool IsInteractive { get; set; }

        private string _renderMode = "unknown";
        private int _totalCount = 0;
        private string _levelFilter = string.Empty;

        private string TimeStampTitle =>
            (_fromDate.HasValue || _toDate.HasValue) ? $"{Localizer["Table_LogTimeStamp"]} (F)" : Localizer["Table_LogTimeStamp"];

        private string LevelTitle =>
            string.IsNullOrEmpty(_levelFilter) ? Localizer["Table_LogLevel"] : $"{Localizer["Table_LogLevel"]} (F)";

        private string MessageTitle =>
            string.IsNullOrEmpty(_messageDebounceString.Filter) ? Localizer["Table_LogMessage"] : $"{Localizer["Table_LogMessage"]} (F)";

        private string UserIdTitle =>
            string.IsNullOrEmpty(_userIdDebounceString.Filter) ? Localizer["Table_LogUserId"] : $"{Localizer["Table_LogUserId"]} (F)";

        private GridItemsProvider<LogItem>? _logListProvider;

        private DateTime? _fromDate;
        private DateTime? FromDate
        {
            get => _fromDate;
            set
            {
                if (_fromDate.Equals(value)) return;
                _fromDate = value;
                _ = FromDateUpdatedChanged();
            }
        }

        private DateTime? _toDate;
        private DateTime? ToDate
        {
            get => _toDate;
            set
            {
                if (_toDate.Equals(value)) return;
                _toDate = value;
                _ = ToDateUpdatedChanged();
            }
        }

        #region Filter methods

        private void MessageFilterClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_messageDebounceString.Filter == (string)e.Value) return;

            _messageDebounceString.Timer?.Dispose();
            _messageDebounceString.Timer = new Timer(async void (_) =>
            {
                try
                {
                    await InvokeAsync(async () =>
                    {
                        _messageDebounceString.Filter = (string)e.Value;
                        await _logListGrid.RefreshDataAsync().ConfigureAwait(false);
                    });
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error in MessageFilterClicked");
                }
                finally
                {
                    _messageDebounceString.Timer?.Dispose();
                    _messageDebounceString.Timer = null;
                }
            }, null, TimerValue, Timeout.Infinite);
        }

        private void UserIdFilterClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_userIdDebounceString.Filter == (string)e.Value) return;

            _userIdDebounceString.Timer?.Dispose();
            _userIdDebounceString.Timer = new Timer(async void (_) =>
            {
                try
                {
                    await InvokeAsync(async () =>
                    {
                        _userIdDebounceString.Filter = (string)e.Value;
                        await _logListGrid.RefreshDataAsync().ConfigureAwait(false);
                    });
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error in UserIdFilterClicked");
                }
                finally
                {
                    _userIdDebounceString.Timer?.Dispose();
                    _userIdDebounceString.Timer = null;
                }
            }, null, TimerValue, Timeout.Infinite);
        }

        private async Task LevelFilterChanged(ChangeEventArgs arg)
        {
            _levelFilter = arg.Value?.ToString() ?? string.Empty;
            await _logListGrid.RefreshDataAsync();
        }

        private async Task FromDateUpdatedChanged()
        {
            if (_toDate < _fromDate)
            {
                _toDate = _fromDate;
            }

            await InvokeAsync(async () =>
            {
                await _logListGrid!.RefreshDataAsync();
                StateHasChanged();
            });
        }

        private async Task ToDateUpdatedChanged()
        {
            if (_toDate < _fromDate)
            {
                _toDate = _fromDate;
            }

            await InvokeAsync(async () =>
            {
                await _logListGrid!.RefreshDataAsync();
                StateHasChanged();
            });
        }

        #endregion

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var mainQuery = new LogListQueryPageObject();
                    var mainJsonData = JsonConvert.SerializeObject(mainQuery);
                    await vm.RefreshAsync(() => logListPortal.FetchAsync(mainJsonData, ""));

                    DefineListProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
            }
        }

        private void DefineListProviderLambda()
        {
            _logListProvider = async req =>
            {
                try
                {
                    var query = new LogListQueryPageObject
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        MessageSearchTerm = _messageDebounceString.Filter,
                        LevelSearchTerm = _levelFilter,
                        UserIdSearchTerm = _userIdDebounceString.Filter,
                        FromDate = _fromDate,
                        ToDate = _toDate,
                    };

                    var jsonData = JsonConvert.SerializeObject(query);
                    await vm.RefreshAsync(() => logListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyLogListTotalCount.FetchAsync(jsonData)).TotalCount;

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
                            items: (List<LogItem>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"Data fetch failed: {ex.Message}");
                    return GridItemsProviderResult.From<LogItem>(
                        items: (List<LogItem>)[],
                        totalItemCount: 0);
                }
            };
        }

        private async Task NewPageSize(int newPageSize)
        {
            await _pagination.SetCurrentPageIndexAsync(0);
            _pagination.ItemsPerPage = newPageSize;
        }

        private LogItem? _selectedLogItem;
        private bool _showDetailsWindow;

        private void ShowLogDetails(LogItem logItem)
        {
            _selectedLogItem = logItem;
            _showDetailsWindow = true;
        }

        private static string Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value[..maxLength] + "...";
        }
    }
}
