using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.FantasyEntries;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries
{
    public partial class ListEntry : CustomComponentBase
    {
        private const int TimerValue = 300;

        private readonly DebounceFilterString _nameDebounceFilterString = new DebounceFilterString();
        private readonly DebounceFilterString _groupNameDebounceFilterString = new DebounceFilterString();
        private readonly DebounceFilterString _tournamentNameDebounceFilterString = new DebounceFilterString();

        private string _typeFilter = string.Empty;

        private string _onlyOngoing = "All";

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<BusinessLayer.Entries.Entry> _entryListGrid = new();
        public bool IsInteractive { get; set; }

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameDebounceFilterString.Filter) ? Localizer["Table_EntryName"] : $"{Localizer["Table_EntryName"]} (F)";
        private string GroupName => string.IsNullOrEmpty(_groupNameDebounceFilterString.Filter) ? Localizer["Table_GroupName"] : $"{Localizer["Table_GroupName"]} (F)";
        private string TournamentName => string.IsNullOrEmpty(_tournamentNameDebounceFilterString.Filter) ? Localizer["Table_TournamentName"] : $"{Localizer["Table_TournamentName"]} (F)";
        private string Type => string.IsNullOrEmpty(_typeFilter) ? Localizer["Table_Type"] : $"{Localizer["Table_Type"]} (F)";

        private GridItemsProvider<Entry>? _entryListProvider;
        private readonly Dictionary<string, bool> _entryEditStates = new();
        private readonly Dictionary<Guid, List<string>> _winnerListDictionary = new();

        private bool _showCompletedEntries = false;

        // For winners modal
        private bool _isWinnersModalVisible;
        private string? _modalEntryName;
        private List<string> _modalExtraWinners = new();

        // For delete confirmation
        private bool _isDeleteConfirmVisible;
        private Entry? _entryToDelete;
        private bool _confirmDelete;
        private bool _deleteDisabled = true;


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
            if (_nameDebounceFilterString.Filter == (string)e.Value) return;

            _nameDebounceFilterString.Timer?.Dispose();
            _nameDebounceFilterString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _nameDebounceFilterString.Filter = (string)e.Value;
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
            if (_groupNameDebounceFilterString.Filter == (string)e.Value) return;

            _groupNameDebounceFilterString.Timer?.Dispose();
            _groupNameDebounceFilterString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _groupNameDebounceFilterString.Filter = (string)e.Value;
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
            if (_tournamentNameDebounceFilterString.Filter == (string)e.Value) return;

            _tournamentNameDebounceFilterString.Timer?.Dispose();
            _tournamentNameDebounceFilterString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _tournamentNameDebounceFilterString.Filter = (string)e.Value;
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
            }
            else
            {
                _typeFilter = string.Empty;
            }

            await InvokeAsync(async () =>
            {
                await _entryListGrid.RefreshDataAsync();
            });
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
                _onlyOngoing = e.Value?.ToString() ?? string.Empty;
            }
            else
            {
                _onlyOngoing = string.Empty;
            }

            await InvokeAsync(async () =>
            {
                await _entryListGrid.RefreshDataAsync();
            });
        }
        
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupType"></param>
        /// <returns></returns>

        private async Task GroupTypeChanged(string? groupType)
        {
            _onlyOngoing = groupType ?? Constants.Group.Type.All;
            await InvokeAsync(async () =>
            {
                await _entryListGrid.RefreshDataAsync();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameType"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task GameTypeChanged(string? gameType)
        {
            _typeFilter = gameType ?? string.Empty;
            await InvokeAsync(async () =>
            {
                await _entryListGrid.RefreshDataAsync();
            });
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
                    var mainEntryListQueryPageObject = new EntryListQueryPageObject()
                    {
                        UserIdSearchTerm = await GetUserId(),
                        ShowOnlyCurrentEntrySearchTerm = !_showCompletedEntries
                    };

                    string mainJsonData = JsonConvert.SerializeObject(mainEntryListQueryPageObject);
                    await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(mainJsonData, ""));
                    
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

        /// <summary>
        /// 
        /// </summary>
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
                        NameSearchTerm = _nameDebounceFilterString.Filter.Trim(),
                        GroupNameSearchTerm = _groupNameDebounceFilterString.Filter.Trim(),
                        TournamentNameSearchTerm = _tournamentNameDebounceFilterString.Filter.Trim(),
                        IsPublicSearchTerm = _onlyOngoing,
                        TypeSearchTerm = _typeFilter.Trim(),
                        UserIdSearchTerm = await GetUserId(),
                        ShowOnlyCurrentEntrySearchTerm = !_showCompletedEntries
                    };

                    string jsonData = JsonConvert.SerializeObject(entryListQueryPageObject);
                    await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyEntryListTotalCount.FetchAsync(jsonData)).TotalCount;

                    StateHasChanged();
                    await PrecomputeEditStates();

                    if (vmEntryList.Model != null)
                    {
                        return GridItemsProviderResult.From(
                            items: vmEntryList.Model.ToList(),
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
                    TNS.ShowError($"Data fetch failed: {ex.Message}");
                    // Optionally log the error
                    return GridItemsProviderResult.From<Entry>(
                        items: (List<Entry>) [],
                        totalItemCount: 0);
                }
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task ShowCompletedEntriesClicked()
        {
            await _entryListGrid.RefreshDataAsync();
            await InvokeAsync(StateHasChanged);
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryName"></param>
        /// <param name="winnerList"></param>
        private void OpenWinnersModal(string? entryName, string[] winnerList)
        {
                
            if (winnerList.Length > 1)
            {
                _modalEntryName = entryName;
                _modalExtraWinners = winnerList.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
            }
            else
            {
                _modalEntryName = entryName;
                _modalExtraWinners = new();
            }

            _isWinnersModalVisible = true;
            StateHasChanged();


        }

        /// <summary>
        /// 
        /// </summary>
        private void CloseWinnersModal()
        {
            _isWinnersModalVisible = false;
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

        private void ConfirmDeleteEntry(Entry? entry)
        {
            if (entry == null) return;
            _entryToDelete = entry;
            _confirmDelete = false;
            _deleteDisabled = true;
            _isDeleteConfirmVisible = true;
        }

        private void OnDeleteRadioChange(ChangeEventArgs e)
        {
            _confirmDelete = e.Value?.ToString() == "true";
            _deleteDisabled = !_confirmDelete;
        }

        private void CancelDelete()
        {
            _isDeleteConfirmVisible = false;
            _entryToDelete = null;
        }

        private async Task ConfirmDelete()
        {
            _isDeleteConfirmVisible = false;
            await DeleteEntry(_entryToDelete);
            _entryToDelete = null;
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

                    if(vmEntry.Exception == null)
                    {
                        TNS.ShowSuccess($"Successfully deleted entry");
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmEntry.ViewModelErrorText);
                        TNS.ShowError($"Delete failed. {vmEntry.ViewModelErrorText}");
                    }
                }
                else
                {
                    Logger.LogError("Delete failed. Element not in list");
                    TNS.ShowError($"Delete failed. Element not in list");
                }

            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError($"Delete failed: {ex.Message}");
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
        /// <param name="entry"></param>
        /// <returns></returns>
        private async Task<bool> ShouldEnableEditForEntry(Entry entry)
        {
            return (entry.TIdentityUserId == await GetUserId());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task PrecomputeEditStates()
        {
            // Iterate over your entries and precompute edit states
            foreach (var entry in vmEntryList.Model) // Assuming you have a list of entries
            {
                _entryEditStates[entry.Key.ToString()] = await ShouldEnableEditForEntry(entry);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private bool IsEditLocked(Entry entry)
        {
            // Return true if the entry should be disabled, false otherwise
            var retVal = !_entryEditStates.TryGetValue(entry.Key.ToString(), out var isEnabled) || !isEnabled;
            return retVal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private bool IsEditAllowed(Entry? entry)
        {
            var retVal = entry is { IsEntryValidForEdit: not null } && entry.IsEntryValidForEdit.Value;
            //if (entry != null) Logger.LogInformation("Group name: {GroupName}, members count: {GroupMembersCount}", entry.GroupName, entry.GroupMembersCount);
            return retVal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private Task EditEntry(Entry entry)
        {
            return CommonEntry(entry);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private Task DetailsEntry(Entry entry)
        {
            NavigationManagerInstance.NavigateTo($"/customer/entryview/{entry.Key}");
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
                    NavigationManagerInstance.NavigateTo($"/customer/traditionalEntry/{entry.Key}");
                    break;
                case "Fantasy":
                    NavigationManagerInstance.NavigateTo($"/customer/fantasyEntry/{entry.Key}");
                    break;
                case "RandomPick":
                    NavigationManagerInstance.NavigateTo($"/customer/randomPickEntry/{entry.Key}");
                    break;

            }

            return Task.CompletedTask;
        }
    }
}

