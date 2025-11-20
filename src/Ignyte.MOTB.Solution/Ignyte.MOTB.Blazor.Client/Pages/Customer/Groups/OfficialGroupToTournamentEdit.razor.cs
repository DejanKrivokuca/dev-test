using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class OfficialGroupToTournamentEdit : CustomComponentBase
    {

        private const int TimerValue = 300;
        private string groupToTournamentTitle = String.Empty;
        private Timer? _timerNameOrUsername;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Entries.Entry> _entryListGrid = new();
        public bool IsInteractive { get; set; }
        public bool UserOnly { get; set; }

        private string _typeFilter = string.Empty;
        private string _nameOrUsernameFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        public GroupToTournament? CurrentGroupToTournament { get; set; }
        private Tournament? CurrentTournament { get; set; }

        private string Name => string.IsNullOrEmpty(_nameOrUsernameFilter) ? "Name" : "Name (F)";
        private string Type => string.IsNullOrEmpty(_typeFilter) ? "Game type" : "Game type (F)";
        private string Username => string.IsNullOrEmpty(_nameOrUsernameFilter) ? "Username" : "Username (F)";

        GridItemsProvider<Entry>? _entryListProvider;

        public List<Group> listGroups = new List<Group>();

        public Guid? gameTypeKey { get; set; }
        public string? gameTypeName { get; set; }
        public Guid? tournamentKey { get; set; }

        private readonly Dictionary<string, bool> _entryEditStates = new();

        [Parameter]
        public Guid? Key { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public string? success { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSaveEntry { get; set; } = false;

        private bool? isNewEntryCreateActionAllowed { get; set; }
        private bool? isEntryEditActionAllowed { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void NameOrUsernameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_nameOrUsernameFilter == (string)e.Value) return;

            _timerNameOrUsername?.Dispose();
            _timerNameOrUsername = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _nameOrUsernameFilter = (string)e.Value;
                    await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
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
                    var groupToTournament = await groupToTournamentEditPortal.FetchAsync(Key);
                    tournamentKey = groupToTournament?.TTournamentKey;
                    gameTypeKey = groupToTournament?.TGameTypeKey;

                    if (groupToTournament != null)
                    {
                        CurrentGroupToTournament = groupToTournament;
                        CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);
                        groupToTournamentTitle = $"{groupToTournament.Name} {groupToTournament.TournamentName}";

                        await AreCreateAndEditActionsAllowed(groupToTournament);
                    }

                    var gameTypeItem = await gameTypePortal.FetchAsync(gameTypeKey);
                    gameTypeName = gameTypeItem.Name;

                    groupToTournamentViewModel.Saved +=
                        () => NavigationManagerInstance.NavigateTo("/customer/dashboard?success=true");
                    groupToTournamentViewModel.ModelPropertyChanged +=
                        async (s, e) => await InvokeAsync(() => StateHasChanged());

                    UserOnly = false;

                    await LoadEntries(0, 10, "Name", SortDirection.Ascending);
                    OnGridEntriesChanged();

                    await groupToTournamentViewModel.RefreshAsync(() => groupToTournamentEditPortal.FetchAsync(Key));

                    await NotifyWithNavigate();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }
        }

        private async Task NotifyWithNavigate()
        {
            if (success == "true")
            {
                TNS.ShowSuccess("Successfully added Group to Tournament");
            }

            if (successSaveEntry)
            {
                TNS.ShowSuccess("Entry is saved");

            }

            await JSRuntime.InvokeVoidAsync(
                  "window.history.replaceState", null, "",
                  NavigationManagerInstance.Uri.Split('?')[0]);

        }

        private void OnGridEntriesChanged()
        {
            _entryListProvider = async req =>
            {
                try
                {
                    string jsonData = await LoadEntries(req.StartIndex, req.Count, req.GetSortByProperties().FirstOrDefault().PropertyName, req.GetSortByProperties().FirstOrDefault().Direction);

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
                            items: (List<Entry>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"Data fetch failed: {ex.Message}");
                    // Optionally log the error
                    return GridItemsProviderResult.From<Entry>(
                        items: (List<Entry>)[],
                        totalItemCount: 0);
                }
            };
        }

        private async Task<string> LoadEntries(int startIndex, int? count, string sortBy, SortDirection sortDirection)
        {
            var entryListQueryPageObject = new EntryListQueryPageObject()
            {
                Skip = startIndex,
                Take = count,
                SortBy = sortBy,
                SortDirection = sortDirection,
                NameSearchTerm = "",
                TypeSearchTerm = _typeFilter.Trim(),
                TGroupToTournamentKeySearchTerm = Key ?? Guid.Empty,
                UserIdSearchTerm = UserOnly ? await GetUserId() : Guid.Empty,
                NameOrUsernameSearchTerm = _nameOrUsernameFilter,
                UseNameOrUsernameSearchTerm = true
            };

            string jsonData = JsonConvert.SerializeObject(entryListQueryPageObject);
            return jsonData;
        }

        private async Task AreCreateAndEditActionsAllowed(GroupToTournament groupToTournament)
        {
            var gameTypeKey = groupToTournament.TGameTypeKey;
            var tournamentKey = groupToTournament.TTournamentKey;
            var officialTournamentToGameType = await officialTournamentToGameTypePortal.FetchAsync(gameTypeKey, tournamentKey);
            this.isNewEntryCreateActionAllowed = await IsCreateActionAllowed(groupToTournament, gameTypeKey, officialTournamentToGameType);
            this.isEntryEditActionAllowed = await IsEditActionAllowed(groupToTournament, gameTypeKey, officialTournamentToGameType);

        }

        private async Task<bool> IsCreateActionAllowed(GroupToTournament groupToTournament, Guid gameTypeKey, BusinessLayer.OfficialTournamentToGameType.OfficialTournamentToGameType officialTournamentToGameType)
        {
            // Validate if create acttion is allowed            
            var ea = await entryActionPortal.CreateAsync();
            ea.TIdentityUserId = await GetUserId();
            ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
            ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameType.Key ?? Guid.Empty;

            if (gameTypeKey == EntityConstants.GameTypes.Traditional)
            {
                ea.ActionName = ActionService.Customer.TraditionalEntry.CreateAction;
            }
            else if (gameTypeKey == EntityConstants.GameTypes.Fantasy)
            {
                ea.ActionName = ActionService.Customer.FantasyEntry.CreateAction;
            }
            else if (gameTypeKey == EntityConstants.GameTypes.RandomPick)
            {
                ea.ActionName = ActionService.Customer.RandomPickEntry.CreateAction;
            }
            else
            {
                throw new InvalidOperationException($"Game type is not supported id={gameTypeKey}");
            }

            var traditionalEntryAction = await entryActionPortal.FetchAsync(ea);
            return traditionalEntryAction.IsAllowed;
        }

        private async Task<bool> IsEditActionAllowed(GroupToTournament groupToTournament, Guid gameTypeKey, BusinessLayer.OfficialTournamentToGameType.OfficialTournamentToGameType officialTournamentToGameType)
        {
            // Validate if create action is allowed            
            var ea = await entryActionPortal.CreateAsync();
            ea.TIdentityUserId = await GetUserId();
            ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
            ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameType.Key ?? Guid.Empty;

            if (gameTypeKey == EntityConstants.GameTypes.Traditional)
            {
                ea.ActionName = ActionService.Customer.TraditionalEntry.UpdateAction;
            }
            else if (gameTypeKey == EntityConstants.GameTypes.Fantasy)
            {
                ea.ActionName = ActionService.Customer.FantasyEntry.UpdateAction;
            }
            else if (gameTypeKey == EntityConstants.GameTypes.RandomPick)
            {
                ea.ActionName = ActionService.Customer.RandomPickEntry.UpdateAction;
            }
            else
            {
                throw new InvalidOperationException($"Game type is not supported id={gameTypeKey}");
            }

            var traditionalEntryAction = await entryActionPortal.FetchAsync(ea);
            return traditionalEntryAction.IsAllowed;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private async Task<bool> ShouldEnableEditForEntry(Entry entry)
        {
            //return (entry.TIdentityUserId == await GetUserId()) && EnabledForNewEntry(CurrentTournament);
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
                    NavigationManagerInstance.NavigateTo($"/customer/randomPickEntry/{entryKey}");
                    break;

            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkedTournament"></param>
        /// <param name="isAllowed"></param>
        /// <returns></returns>
        private bool EnabledForNewEntry()
        {
            return isNewEntryCreateActionAllowed ?? false;
        }

        private bool EnabledEditForEntry()
        {
            return isEntryEditActionAllowed ?? false;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="state"></param>
        public void AddNotification(string state)
        {
            switch (state)
            {
                case "error":
                    Logger.LogError("Failed to save group");
                    TNS.ShowError("Failed to save group");
                    break;
                case "success":
                    TNS.ShowSuccess("Successfully saved group");
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task MyEntriesChecked()
        {
            UserOnly = true;
            await InvokeAsync(async () =>
            {
                await _entryListGrid.RefreshDataAsync();
                StateHasChanged();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task AllEntriesChecked()
        {
            UserOnly = false;
            await InvokeAsync(async () =>
            {
                await _entryListGrid.RefreshDataAsync();
                StateHasChanged();
            });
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
