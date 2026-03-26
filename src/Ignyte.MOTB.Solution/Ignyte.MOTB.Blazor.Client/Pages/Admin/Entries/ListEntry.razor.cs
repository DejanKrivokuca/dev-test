using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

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
        private readonly Dictionary<string, bool> _entryEditStates = new();
        private bool IsInteractive { get; set; }

        private string _nameFilter = string.Empty;
        private string _typeFilter = string.Empty;
        private string _userNameFilter = string.Empty;
        private string _groupNameFilter = string.Empty;
        private string _tournamentNameFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? Localizer["Table_Name"] : $"{Localizer["Table_Name"]} (F)";
        private string Type => string.IsNullOrEmpty(_typeFilter) ? Localizer["Table_Type"] : $"{Localizer["Table_Type"]} (F)";
        private string Username => string.IsNullOrEmpty(_userNameFilter) ? Localizer["Table_Username"] : $"{Localizer["Table_Username"]} (F)";
        private string TournamentName => string.IsNullOrEmpty(_tournamentNameFilter) ? Localizer["Table_TournamentName"] : $"{Localizer["Table_TournamentName"]} (F)";
        private string GroupName => string.IsNullOrEmpty(_groupNameFilter) ? Localizer["Table_GroupName"] : $"{Localizer["Table_GroupName"]} (F)";

        GridItemsProvider<Entry>? _entryListProvider;
        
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
        /// <param name="e"></param>
        /// <returns></returns>
        private async Task EntryTypeFilterChanged(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                var selectedType = e.Value?.ToString() ?? string.Empty;
                switch (selectedType)
                {
                    case Constants.Entry.Type.Traditional:
                    case Constants.Entry.Type.Fantasy:
                    case Constants.Entry.Type.RandomPick:
                        _typeFilter = selectedType;
                        break;
                    default:
                        _typeFilter = string.Empty;
                        break;

                }
                await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
            }
            else
            {
                _typeFilter = string.Empty;
                await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private async Task DeleteEntry(Entry? entry)
        {
            try
            {
                if (entry == null) return;

                await vmEntry.RefreshAsync(() => entryPortal.FetchAsync(entry.Key));

                if (vmEntry.Model != null)
                {
                    vmEntry.Model.Delete();
                    await vmEntry.SaveAsync();

                    if (vmEntry.Exception == null)
                    {
                        TNS.ShowSuccess(Localizer["Success_EntryDeleted"]);
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmEntry.ViewModelErrorText);
                        TNS.ShowError(Localizer["Error_EntryDeleteFailed", vmEntry.ViewModelErrorText]);
                    }
                }
                else
                {
                    Logger.LogError("Delete failed. Element not in list");
                    TNS.ShowError(Localizer["Error_EntryDeleteNotInList"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError(Localizer["Error_EntryDeleteFailedWithException", ex.Message]);
            }
            finally
            {
                StateHasChanged();
                await _entryListGrid.RefreshDataAsync();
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
                    var today = DateOnly.FromDateTime(DateTime.Now);
                    _fromDateTimeEntered = today.AddYears(-1);
                    _toDateTimeEntered = today.AddDays(1);
                    _fromDateTimeUpdated = today.AddYears(-1);
                    _toDateTimeUpdated = today.AddDays(1);

                    var mainEntryListQueryPageObject = new EntryListQueryPageObject();
                    string mainJsonData = JsonConvert.SerializeObject(mainEntryListQueryPageObject);
                    await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(mainJsonData, ""));
                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError(Localizer["Error_InitializationFailedWithMessage", ex.Message]);
            }
        }

        private void DefineItemsProviderLambda()
        {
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
                        FromDateTimeEnteredSearchTerm = _fromDateTimeEntered,
                        ToDateTimeEnteredSearchTerm = _toDateTimeEntered,
                        FromDateTimeUpdatedSearchTerm = _fromDateTimeUpdated,
                        ToDateTimeUpdatedSearchTerm = _toDateTimeUpdated,
                        UserIdSearchTerm = Guid.Empty,
                        NameOrUsernameSearchTerm = "",
                        UseNameOrUsernameSearchTerm = false
                    };

                    string jsonData = JsonConvert.SerializeObject(entryListQueryPageObject);
                    await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyEntryListTotalCount.FetchAsync(jsonData)).TotalCount;

                    StateHasChanged();

                    if (vmEntryList.Model != null)
                    {
                        return GridItemsProviderResult.From(
                            items: vmEntryList.Model.ToList(),
                            totalItemCount: _totalCount);
                    }
                    else
                    {
                        return GridItemsProviderResult.From(
                            items: (List<Entry>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError(Localizer["Error_DataFetchFailedWithMessage", ex.Message]);
                    return GridItemsProviderResult.From<Entry>(
                        items: (List<Entry>)[],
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
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private bool IsEditAllowed(Entry? entry)
        {
            var retVal = entry is { IsEntryValidForEdit: not null } && entry.IsEntryValidForEdit.Value;
            if (entry != null)
                Logger.LogInformation("Group name: {GroupName}, members count: {GroupMembersCount}", entry.GroupName,
                    entry.GroupMembersCount);
            return retVal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private Task DetailsEntry(Entry entry)
        {
            NavigationManagerInstance.NavigateTo($"/administrator/entryview/{entry.Key}");
            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private Task CommonEntry(Entry entry)
        {
            switch (entry.Type)
            {
                case "Traditional":
                    NavigationManagerInstance.NavigateTo($"/administrator/detailsTraditionalEntry/{entry.Key}");
                    break;
                case "Fantasy":
                    NavigationManagerInstance.NavigateTo($"/administrator/detailsFantasyEntry/{entry.Key}");
                    break;
                case "RandomPick":
                    NavigationManagerInstance.NavigateTo($"/administrator/detailsRandomPickEntry/{entry.Key}");
                    break;

            }

            return Task.CompletedTask;
        }

    }
}

