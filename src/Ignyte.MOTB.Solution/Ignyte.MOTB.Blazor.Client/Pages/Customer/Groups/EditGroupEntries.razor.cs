using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class EditGroupEntries : CustomComponentBase
    {

        [Parameter] public Guid? GroupKey { get; set; }
        [Parameter] public EventCallback<TournamentToTeamDTO> OnDeleteClick { get; set; }
        
        private const int TimerValue = 300;
        private readonly DebounceFilterString _nameOrTournamentNameDebounceString = new();

        private string BracketName => string.IsNullOrEmpty(_nameOrTournamentNameDebounceString.Filter) ? Localizer["Table_BracketName"] : $"{Localizer["Table_BracketName"]} (F)";

        private string TournamentName => string.IsNullOrEmpty(_nameOrTournamentNameDebounceString.Filter) ? Localizer["Table_TournamentName"] : $"{Localizer["Table_TournamentName"]} (F)";

        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<Entry> _entryListGrid = new();
        private GridItemsProvider<Entry>? _entryListProvider;
        private GridItemsProviderResult<Entry> _entryListResult;
        private int _totalCount = 0;
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private void NameOrTournamentClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_nameOrTournamentNameDebounceString.Filter == (string)e.Value) return;

            _nameOrTournamentNameDebounceString.Timer?.Dispose();
            _nameOrTournamentNameDebounceString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _nameOrTournamentNameDebounceString.Filter = (string)e.Value;
                    await _entryListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var mainEntryListQueryPageObject = new EntryListQueryPageObject()
                    {
                        UserIdSearchTerm = await GetUserId(),
                        GroupKeySearchTerm = GroupKey,
                        NameOrTournamentNameSearchTerm = _nameOrTournamentNameDebounceString.Filter,
                        UseNameOrTournamentNameSearchTerm = true
                    };
                    string mainJsonData = JsonConvert.SerializeObject(mainEntryListQueryPageObject);
                    await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(mainJsonData, ""));

                    vmEntryList.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"{Localizer["Error_InitializationFailed"]}: {ex.Message}");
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
                        GroupKeySearchTerm = GroupKey,
                        UserIdSearchTerm = await GetUserId(),
                        NameOrTournamentNameSearchTerm = _nameOrTournamentNameDebounceString.Filter,
                        UseNameOrTournamentNameSearchTerm = true
                    };

                    string jsonData = JsonConvert.SerializeObject(entryListQueryPageObject);
                    await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyEntryListTotalCount.FetchAsync(jsonData)).TotalCount;

                    if (vmEntryList.Model != null)
                    {
                        _entryListResult = GridItemsProviderResult.From(
                            items: vmEntryList.Model.ToList(),
                            totalItemCount: _totalCount);
                    }
                    else
                    {
                        _entryListResult = GridItemsProviderResult.From(
                            items: (List<Entry>)[],
                            totalItemCount: 0);
                    }

                    StateHasChanged();
                    return _entryListResult;
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"{Localizer["Error_DataFetchFailed"]}: {ex.Message}");
                    // Optionally log the error
                    _entryListResult = GridItemsProviderResult.From<Entry>(
                        items: (List<Entry>)[],
                        totalItemCount: 0);

                    StateHasChanged();
                    return _entryListResult;
                }
            };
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
                        await OnDeleteClick.InvokeAsync();
                        TNS.ShowSuccess($"Successfully deleted entry");
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmEntry.ViewModelErrorText);
                        TNS.ShowError($"{Localizer["Error_DeleteFailed"]} : . {vmEntry.ViewModelErrorText}");
                    }
                }
                else
                {
                    Logger.LogError("Delete failed. Element not in list");
                    TNS.ShowError($"{Localizer["Error_DeleteFailed"]}. Element not in list");
                }

            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError($"{Localizer["Error_DeleteFailed"]}: {ex.Message}");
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
        private bool IsEditAllowed(Entry? entry)
        {
            return entry is { IsEntryValidForEdit: not null } && entry.IsEntryValidForEdit.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryKey"></param>
        /// <param name="entryType"></param>
        /// <returns></returns>
        private Task DetailsEntry(Guid entryKey, string entryType)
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
                    NavigationManagerInstance.NavigateTo($"/customer/randomPickEntry/{entryKey}");
                    break;

            }

            return Task.CompletedTask;
        }
    }
}
