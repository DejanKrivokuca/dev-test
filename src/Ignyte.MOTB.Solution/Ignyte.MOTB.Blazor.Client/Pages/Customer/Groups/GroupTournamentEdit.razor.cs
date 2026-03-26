using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class GroupTournamentEdit : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        [Parameter][SupplyParameterFromQuery(Name = "success")] public bool Success { get; set; } = false;
        [Parameter][SupplyParameterFromQuery(Name = "successSaveEntry")] public bool SuccessSaveEntry { get; set; } = false;

        private const int TimerValue = 300;
        private string groupToTournamentTitle = String.Empty;
        private int _validToDays = -1;
        private bool _scoringStarted = false;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Entries.Entry> _entryListGrid = new();
        public bool IsInteractive { get; set; }
        public bool UserOnly { get; set; }

        public GroupToTournament? CurrentGroupToTournament { get; set; }
        private Tournament? CurrentTournament { get; set; }

        private string _typeFilter = string.Empty;
        private string _renderMode = "unknown";
        private bool _isLeader = false;
        private int _totalCount = 0;

        private readonly DebounceFilterString _nameOrUsernameDebounceString = new DebounceFilterString();

        private string Name => string.IsNullOrEmpty(_nameOrUsernameDebounceString.Filter) ? "Name" : "Name (F)";
        private string Type => string.IsNullOrEmpty(_typeFilter) ? "Game Mode" : "Game Mode (F)";
        private string Username => string.IsNullOrEmpty(_nameOrUsernameDebounceString.Filter) ? "Username" : "Username (F)";

        GridItemsProvider<Entry>? _entryListProvider;

        public List<Group> listGroups = new List<Group>();

        public Guid? gameTypeKey { get; set; }
        public string? gameTypeName { get; set; }
        public Guid? tournamentKey { get; set; }

        private readonly Dictionary<string, bool> _entryEditStates = new();



        private bool? isNewEntryCreateActionAllowed { get; set; }
        private bool? isEntryEditActionAllowed { get; set; }

        private BracketSize? _selectedBracketSize = null;
        private string ActiveTabId { get; set; } = Tabs.Summary;

        private struct Tabs
        {
            public const string Summary = "Summary";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void NameOrUsernameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_nameOrUsernameDebounceString.Filter == (string)e.Value) return;

            _nameOrUsernameDebounceString.Timer?.Dispose();
            _nameOrUsernameDebounceString.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _nameOrUsernameDebounceString.Filter = (string)e.Value;
                    await _entryListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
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

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    var mainEntryListQueryPageObject = new EntryListQueryPageObject();
                    string mainJsonData = JsonConvert.SerializeObject(mainEntryListQueryPageObject);
                    await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(mainJsonData, ""));

                    var groupToTournament = await groupToTournamentEditPortal.FetchAsync(Key);
                    tournamentKey = groupToTournament.TTournamentKey;
                    gameTypeKey = groupToTournament.TGameTypeKey;


                    if (groupToTournament != null)
                    {
                        // Get all group to tournaments for group
                        await vmGroupToTournamentListForGroup.RefreshAsync(() =>
                            groupToTournamentListForGroupPortal.FetchAsync(groupToTournament.TGroupKey));

                        CurrentGroupToTournament = groupToTournament;
                        CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);
                        var masterBracketKey = CurrentTournament?.MasterTBracketKey;
                        if (masterBracketKey != null)
                        {
                            await vmGameList.RefreshAsync(() => gameListPortal.FetchAsync(masterBracketKey));
                            _scoringStarted = vmGameList.Model?.Any(game => game.WinnerTTeamKey != null) ?? false;
                        }
                        groupToTournamentTitle = $"{groupToTournament.Name} {groupToTournament.TournamentName}";
                        await vmGroup.RefreshAsync(() => groupDataPortal.FetchAsync(groupToTournament.TGroupKey));

                        await AreCreateAndEditActionsAllowed(groupToTournament);
                    }

                    var gameTypeItem = await gameTypePortal.FetchAsync(gameTypeKey);
                    gameTypeName = gameTypeItem.Name;

                    groupToTournamentViewModel.ModelPropertyChanged +=
                        async (s, e) => await InvokeAsync(() => StateHasChanged());

                    UserOnly = false;

                    await groupToTournamentViewModel.RefreshAsync(() => groupToTournamentEditPortal.FetchAsync(Key));

                    if (groupToTournamentViewModel.Model.LeaderTIdentityUserId.Equals(await GetUserId()) &&
                        groupToTournamentViewModel.Model != null)
                    {
                        _isLeader = true;
                    }

                    _selectedBracketSize = (await bracketSizePortal.FetchAsync(CurrentTournament?.TBracketSizeKey));

                    await GetSubscriptionValidTo();

                    DefineItemsProviderLambda();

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
            if (Success)
            {
                TNS.ShowSuccess("Successfully added Group to Tournament");
            }

            if (SuccessSaveEntry)
            {
                TNS.ShowSuccess("Entry is saved");
            }

            if (Success || SuccessSaveEntry)
            {
                await JSRuntime.InvokeVoidAsync(
                   "window.history.replaceState", null, "",
                   NavigationManagerInstance.Uri.Split('?')[0]);
            }
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupToTournament"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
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
                throw new InvalidOperationException($"Game mode is not supported id={gameTypeKey}");
            }

            var traditionalEntryAction = await entryActionPortal.FetchAsync(ea);
            return traditionalEntryAction.IsAllowed;
        }

        private async Task<bool> IsEditActionAllowed(GroupToTournament groupToTournament, Guid gameTypeKey, BusinessLayer.OfficialTournamentToGameType.OfficialTournamentToGameType officialTournamentToGameType)
        {
            // Validate if create acttion is allowed            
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
                throw new InvalidOperationException($"Game mode is not supported id={gameTypeKey}");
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
        /// Determines whether the group is considered "subscription–active".
        /// </summary>
        private bool GroupSubscriptionActive()
        {
            // 1.     Fail fast if the view-model or its Model is missing.
            if (vmGroup?.Model == null)
                return false;

            // 1-B. Block if subscription is expired (only applies to subscription-mode groups)
            if (vmGroup.Model.IsSubscriptionExpired)
                return false;

            // 2.     Public groups are always treated as active.
            if (vmGroup.Model.IsPublic == true)
                return true;

            // 3-A.Free tier – owner may add up to MaxFreePlayers without paying.
            if (vmGroup.Model.NumberOfMembers <= GroupMaxFreeMembers)
                return true;

            // 3-B. Private groups: subscription must be active *and* not expired.
            //         ( _validToDays >= 0  ➜ still within the paid period )
            if (vmGroup.Model.IsSubscriptionActive && _validToDays >= 0)
                return true;



            if (vmGroup.Model.NumberOfMembers > GroupMaxFreeMembers &&
                vmGroup.Model!.IsSubscriptionActive is false)
            {
                var paidTournamentList = vmPaymentRecordList.Model
                    .Where(pr => pr.TTournamentKey is not null && pr.PaymentType == PaymentType.OneTimeFee)
                    .Select(pr => pr.TTournamentKey).Distinct().ToList();

                var allTournamentsPaid = false;

                if (paidTournamentList is { Count: > 0 })
                {
                    // 5. If all tournaments in the group are paid, we can invite new members.
                    allTournamentsPaid = vmGroupToTournamentListForGroup.Model
                        .All(gtt => paidTournamentList.Contains(gtt.TTournamentKey));
                }

                if (allTournamentsPaid) return true;
            }

            // 4.     Anything else is inactive.
            return false;
        }

        /// <summary>
        /// Returns true when group is in read-only mode (subscription expired but data visible)
        /// </summary>
        private bool IsReadOnlyMode()
        {
            if (vmGroup?.Model == null) return false;
            return vmGroup.Model.IsSubscriptionExpired;
        }

        /// <summary>
        /// Returns true if group content should be displayed (active OR read-only mode)
        /// </summary>
        private bool ShouldShowContent()
        {
            if (vmGroup?.Model == null) return false;
            // Show content if: subscription active OR subscription expired (read-only)
            return GroupSubscriptionActive() || vmGroup.Model.IsSubscriptionExpired;
        }

        /// <summary>
        /// Try to fetch valid to days for subscription
        /// </summary>
        /// <returns></returns>
        private async Task GetSubscriptionValidTo()
        {
            var paymentRecordListQueryPageObject = new PaymentRecordListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                SortBy = "DateTimePurchased",
                SortDirection = SortDirection.Descending,
                UserIdSearchTerm = vmGroup.Model?.LeaderTIdentityUserId ?? Guid.Empty,
                GroupIdSearchTerm = vmGroup.Model?.Key ?? Guid.Empty
            };

            string jsonData = JsonConvert.SerializeObject(paymentRecordListQueryPageObject);
            await vmPaymentRecordList.RefreshAsync(() => paymentRecordListPortal.FetchAsync(jsonData, ""));

            if (vmPaymentRecordList?.Model.Count > 0)
            {
                var subscriptionValidTo = vmPaymentRecordList?.Model[0].SubscriptionValidTo;
                Logger.LogInformation("SubscriptionValidTo: {SubscriptionValidTo}", subscriptionValidTo);
                if (subscriptionValidTo != null)
                {
                    _validToDays = (subscriptionValidTo.Value - DateTime.Now).Days;
                }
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
                        NameSearchTerm = "",
                        TypeSearchTerm = _typeFilter.Trim(),
                        TGroupToTournamentKeySearchTerm = Key ?? Guid.Empty,
                        UserIdSearchTerm = UserOnly ? await GetUserId() : Guid.Empty,
                        NameOrUsernameSearchTerm = _nameOrUsernameDebounceString.Filter,
                        UseNameOrUsernameSearchTerm = true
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
                            items: (List<Entry>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError("Data fetch failed.");
                    // Optionally log the error
                    return GridItemsProviderResult.From<Entry>(
                        items: (List<Entry>)[],
                        totalItemCount: 0);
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
            NavigationManagerInstance.NavigateTo($"/customer/entryview/{entryKey}");
            return Task.CompletedTask;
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
        /// <returns></returns>
        public async Task ClickSave()
        {
            try
            {
                await groupToTournamentViewModel.SaveAsync();

                if (groupToTournamentViewModel.Exception == null)
                {
                    TNS.ShowSuccess($"{groupToTournamentTitle} successfully saved");

                    await AreCreateAndEditActionsAllowed(groupToTournamentViewModel.Model);
                    StateHasChanged();
                }
                else
                {
                    Logger.LogError("GroupToTournament edit failed: {ErrorObject}", groupToTournamentViewModel.ViewModelErrorText);
                    TNS.ShowError("GroupToTournament edit failed");
                }
            }
            catch
            {
                Logger.LogError("GroupToTournament save failed: {ErrorObject}", groupToTournamentViewModel.ViewModelErrorText);
                TNS.ShowError("GroupToTournament save failed");
            }
        }

        public void ClickCancel()
        {
            ActiveTabId = Tabs.Summary;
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
        /// Handles toggling entries view (user-only or all entries) and refreshes the data grid.
        /// </summary>
        /// <param name="userOnly">If true, show user-only entries; otherwise, show all entries.</param>
        /// <returns></returns>
        private async Task ToggleEntriesView(bool userOnly)
        {
            UserOnly = userOnly;

            try
            {
                await _entryListGrid.RefreshDataAsync();
            }
            catch (Exception ex)
            {
                // Optional: Log or handle exceptions here
                Logger.LogError("GroupToTournament error refreshing data: {ErrorObject}", ex);
                TNS.ShowError("GroupToTournament error refreshing data");
            }
        }

        private string GetPrice()
        {
            var price = groupToTournamentViewModel.Model.EntryPrice * groupToTournamentViewModel.Model.MaxEntriesPerPlayer;

            var result = $"${price:N0}/${groupToTournamentViewModel.Model.EntryPrice:N0}";

            return result;
        }

        private async Task MyEntriesChecked() => await ToggleEntriesView(true);

        private async Task AllEntriesChecked() => await ToggleEntriesView(false);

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
        /// Navigate to subscription payment page with Base64URL token.
        /// Used when subscription has expired and user clicks "Renew Subscription".
        /// </summary>
        private void NavigateToSubscriptionPayment()
        {
            var paymentData = new PaymentSessionData
            {
                Type = PaymentDataType.Subscription,
                Operation = Constants.StripeExtensions.GroupOperations.Edit,
                GroupKey = vmGroup.Model?.Key
            };
            var token = PaymentTokenHelper.Encode(paymentData);
            NavigationManagerInstance.NavigateTo($"/customer/stripePayment/Subscription?d={token}");
        }
    }
}
