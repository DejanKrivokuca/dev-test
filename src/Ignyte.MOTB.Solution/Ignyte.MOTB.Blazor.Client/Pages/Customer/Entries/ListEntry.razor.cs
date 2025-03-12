using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries
{
    public partial class ListEntry : CustomComponentBase
    {
        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerType;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Entries.Entry> _entryListGrid = new();
        public bool IsInteractive { get; set; }

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _nameFilter = string.Empty;
        private string _typeFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string Type => string.IsNullOrEmpty(_typeFilter) ? "Game type" : "Game type (F)";

        GridItemsProvider<Entry>? _entryListProvider;
        private readonly Dictionary<string, bool> _entryEditStates = new();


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
        private void TypeClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_typeFilter == (string)e.Value) return;

            _timerType?.Dispose();
            _timerType = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _typeFilter = (string)e.Value;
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
                        _entryListGrid.RefreshDataAsync();
                    }
                }
            }
            return base.OnAfterRenderAsync(firstRender);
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

                var mainEntryListQueryPageObject = new EntryListQueryPageObject()
                {
                    UserIdSearchTerm = await GetUserId()
                };

                string mainJsonData = JsonConvert.SerializeObject(mainEntryListQueryPageObject);
                await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(mainJsonData, ""));

                DefineItemsProviderLambda();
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
                        NameSearchTerm = _nameFilter.Trim(),
                        TypeSearchTerm = _typeFilter.Trim(),
                        UserIdSearchTerm = await GetUserId()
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
        private bool IsEditDisabled(Entry entry)
        {
            // Return true if the entry should be disabled, false otherwise
            var retVal = !_entryEditStates.TryGetValue(entry.Key.ToString(), out var isEnabled) || !isEnabled;
            return retVal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkedTournament"></param>
        /// <returns></returns>
        private bool EnabledForNewEntry(Tournament? checkedTournament)
        {
            return checkedTournament is { IsStarted: false, IsFinished: false };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryKey"></param>
        /// <param name="entryType"></param>
        /// <returns></returns>
        private Task EditEntry(Guid entryKey, string entryType)
        {
            return CommonEntry(entryKey, entryType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryKey"></param>
        /// <param name="entryType"></param>
        /// <returns></returns>
        private Task DetailsEntry(Guid entryKey, string entryType)
        {

            return CommonEntry(entryKey, entryType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryKey"></param>
        /// <param name="entryType"></param>
        /// <returns></returns>
        private Task CommonEntry(Guid entryKey, string entryType)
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
                    case "TraditionalEntry":
                    case "FantasyEntry":
                    case "RandomPickEntry":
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
    }
}

