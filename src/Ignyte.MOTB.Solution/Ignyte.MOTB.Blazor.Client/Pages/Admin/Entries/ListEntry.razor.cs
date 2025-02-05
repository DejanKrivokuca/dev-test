using Csla;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Entries
{
    public partial class ListEntry : CustomComponentBase
    {
        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerTournamentName;
        private Timer? _timerGroupName;
        private Timer? _timerUsername;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Entries.Entry> _entryListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        private string _nameFilter = string.Empty;
        private string _typeFilter = string.Empty;
        private string _userNameFilter = string.Empty;
        private string _groupNameFilter = string.Empty;
        private string _tournamentNameFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string Type => string.IsNullOrEmpty(_typeFilter) ? "Type" : "Type (F)";
        private string Username => string.IsNullOrEmpty(_userNameFilter) ? "Username" : "Username (F)";
        private string TournamentName => string.IsNullOrEmpty(_tournamentNameFilter) ? "Tournament name" : "Tournament name (F)";
        private string GroupName => string.IsNullOrEmpty(_groupNameFilter) ? "Group name" : "Group name (F)";

        GridItemsProvider<Entry>? _entryListProvider;

        public TelerikNotification? NotificationReference { get; set; }
        
        private DateOnly? _fromDateTimeEntered = DateOnly.FromDateTime(DateTime.Now);
        private DateOnly? FromDateTimeEntered
        {
            get => _fromDateTimeEntered;
            set
            {
                if (_fromDateTimeEntered.Equals(value)) return;

                _fromDateTimeEntered = value;
                _ = FromDateTimeEnteredChanged(_fromDateTimeEntered);
            }
        }

        private DateOnly? _toDateTimeEntered = DateOnly.FromDateTime(DateTime.Now);
        private DateOnly? ToDateTimeEntered
        {
            get => _toDateTimeEntered;
            set
            {
                if (_toDateTimeEntered.Equals(value)) return;

                _toDateTimeEntered = value;
                _ = ToDateTimeEnteredChanged(_toDateTimeEntered);
            }
        }

        private DateOnly? _fromDateTimeUpdated = DateOnly.FromDateTime(DateTime.Now);
        private DateOnly? FromDateTimeUpdated
        {
            get => _fromDateTimeUpdated;
            set
            {
                if (_fromDateTimeUpdated.Equals(value)) return;

                _fromDateTimeUpdated = value;
                _ = FromDateTimeUpdatedChanged(_fromDateTimeUpdated);
            }
        }

        private DateOnly? _toDateTimeUpdated = DateOnly.FromDateTime(DateTime.Now);
        private DateOnly? ToDateTimeUpdated
        {
            get => _toDateTimeUpdated;
            set
            {
                if (_toDateTimeUpdated.Equals(value)) return;

                _toDateTimeUpdated = value;
                _ = ToDateTimeUpdatedChanged(_toDateTimeUpdated);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fromDate"></param>
        private async Task FromDateTimeEnteredChanged(DateOnly? fromDate)
        {
            Logger.LogInformation($"FromDateTimeEnteredChanged fromDate: {fromDate}");
            await InvokeAsync(async () =>
            {
                if (_toDateTimeEntered < _fromDateTimeEntered)
                {
                    _toDateTimeEntered = _fromDateTimeEntered;
                }
                await _entryListGrid!.RefreshDataAsync();
                StateHasChanged();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="upToDate"></param>
        private async Task ToDateTimeEnteredChanged(DateOnly? upToDate)
        {
            Logger.LogInformation($"ToDateTimeEnteredChanged upToDate: {upToDate}");
            await InvokeAsync(async () =>
            {
                if (_toDateTimeEntered < _fromDateTimeEntered)
                {
                    _toDateTimeEntered = _fromDateTimeEntered;
                }
                await _entryListGrid!.RefreshDataAsync();
                StateHasChanged();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="upToDate"></param>
        private async Task FromDateTimeUpdatedChanged(DateOnly? upToDate)
        {
            if (_toDateTimeUpdated < _fromDateTimeUpdated)
            {
                _toDateTimeUpdated = _fromDateTimeUpdated;
            }

            await InvokeAsync(async () =>
            {
                await _entryListGrid!.RefreshDataAsync();
                StateHasChanged();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="upToDate"></param>
        private async Task ToDateTimeUpdatedChanged(DateOnly? upToDate)
        {
            if (_toDateTimeUpdated < _fromDateTimeUpdated)
            {
                _toDateTimeUpdated = _fromDateTimeUpdated;
            }

            await InvokeAsync(async () =>
            {
                await _entryListGrid!.RefreshDataAsync();
                StateHasChanged();
            });

        }

        public ListEntry()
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
                    await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void UsernameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_userNameFilter == (string)e.Value) return;

            _timerUsername?.Dispose();
            _timerUsername = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _userNameFilter = (string)e.Value;
                    await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void GroupNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_groupNameFilter == (string)e.Value) return;

            _timerGroupName?.Dispose();
            _timerGroupName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _groupNameFilter = (string)e.Value;
                    await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void TournamentNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_tournamentNameFilter == (string)e.Value) return;

            _timerTournamentName?.Dispose();
            _timerTournamentName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _tournamentNameFilter = (string)e.Value;
                    await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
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
                        _entryListGrid.RefreshDataAsync();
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

                var today = DateOnly.FromDateTime(DateTime.Now);
                _fromDateTimeEntered = today.AddYears(-1);
                _toDateTimeEntered = today.AddDays(1);
                _fromDateTimeUpdated = today.AddYears(-1);
                _toDateTimeUpdated = today.AddDays(1);

                var mainCriteria = new EntryListQueryPageObjectCriteria(new EntryListQueryPageObject());
                await vm.RefreshAsync(() => entryListPortal.FetchAsync(mainCriteria));

                _entryListProvider = async req =>
                {
                    try
                    {
                        var entryListQueryPageObject = new EntryListQueryPageObject()
                        {
                            Skip = req.StartIndex,
                            Take = req.Count,
                            SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                            SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                            NameSearchTerm = _nameFilter.Trim(),
                            TypeSearchTerm = _typeFilter.Trim(),
                            UsernameSearchTerm = _userNameFilter.Trim(),
                            GroupNameSearchTerm = _groupNameFilter.Trim(),
                            TournamentNameSearchTerm = _tournamentNameFilter.Trim(),
                            FromDateTimeEntered = _fromDateTimeEntered,
                            ToDateTimeEntered = _toDateTimeEntered,
                            FromDateTimeUpdated = _fromDateTimeUpdated,
                            ToDateTimeUpdated = _toDateTimeUpdated,
                            UserIdSearchTerm = Guid.Empty,
                            NameOrUsername = "",
                            UseNameOrUsername = false
                        };

                        string jsonData = JsonConvert.SerializeObject(entryListQueryPageObject);
                        await vm.RefreshAsync(() => entryListPortal.FetchAsync(jsonData, ""));
                        _totalCount = (await readOnlyEntryListTotalCount.FetchAsync(jsonData)).TotalCount;

                        // var criteria = entryListQueryPageObject != null ? new EntryListQueryPageObjectCriteria(entryListQueryPageObject) : new EntryListQueryPageObjectCriteria(new EntryListQueryPageObject());
                        // await vm.RefreshAsync(() => entryListPortal.FetchAsync(criteria));
                        // _totalCount = (await entryListTotalCountPortal.FetchAsync(criteria)).TotalCount;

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
                                items: (List<Entry>) [],
                                totalItemCount: 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Data fetch failed.");
                        _errorMessage = $"Data fetch failed: {ex.Message}";
                        return GridItemsProviderResult.From<Entry>(
                            items: (List<Entry>) [],
                            totalItemCount: 0);
                    }
                };
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                _errorMessage = $"Initialization failed: {ex.Message}";
            }
        }

        private Task EditEntry(Guid entryKey, string entryType)
        {

            switch (entryType)
            {
                case "Traditional":
                    NavigationManagerInstance.NavigateTo($"/customer/traditionalEntry/{entryKey}");
                    break;
                case "Fantasy":
                    NavigationManagerInstance.NavigateTo($"/customer/fantasyEntry/{entryKey}");
                    break;
                case "RandomPick":
                    NavigationManagerInstance.NavigateTo($"/customer/randomPickEntry");
                    break;

            }
            return Task.CompletedTask;
        }

        private async Task EntryTypeFilterChanged(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                var selectedType = e.Value?.ToString() ?? string.Empty;
                switch (selectedType)
                {
                    case "TraditionalEntry":
                    case "FantasyEntry":
                    case "RandomPickEntry":
                        _typeFilter = selectedType;
                        break;
                    default:
                        _typeFilter = string.Empty;
                        break;

                }
                await(_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
            }
            else
            {
                _typeFilter = string.Empty;
                await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
            }
        }
    }
}

