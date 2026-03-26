using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.RandomPickEntries;
using Ignyte.MOTB.RazorComponents.SharedServices;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections
{
    public partial class CreateRandomPickEntry : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public Guid? groupToTournamentId { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        private Guid? officialTournamentToGameTypeKey { get; set; }
        private Tournament? CurrentTournament { get; set; }
        private List<TournamentToTeam> tournamentToTeams { get; set; } = new List<TournamentToTeam>();
        private RandomPickSpinner randomPickSpinner = new RandomPickSpinner();
        private PageOperation _currentOperation = PageOperation.Edit;
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private int _validToDays = -1;

        private Guid _userId;

        private bool? isSaveEntryActionAllowed { get; set; }

        private bool? IsEntryOwner { get; set; } = true;
        private TelerikPopup? PopupRef { get; set; }
        private string officialTournamentURL = string.Empty;

        //private Guid SelectedTeamKey { get; set; }
        //private String? SelectedTeamName { get; set; } = null;

        public TournamentToTeam? SelectedTeam { get; set; }
        private bool _isLeader = false;
        private int _maxSpinCount = 1;

        #region Component Events

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            vm.Saved += async () => await RandomPickEntryViewModel_Saved();


            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                _userId = await GetUserId();
                await GetSubscriptionValidTo();


                if (Key is null)
                {
                    // Create new random pick entry
                    await vm.RefreshAsync(() => randomPickEntryPortal.CreateAsync());
                    _currentOperation = PageOperation.Add;
                    if (groupToTournamentId != null)
                    {
                        await DataLoadForAddOperation();
                        if (!(isSaveEntryActionAllowed ?? false) && (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive))
                        {
                            TNS.ShowError("Entry creation is not allowed.");
                        }
                    }
                }
                else
                {
                    // Update existing random pick entry
                    await vm.RefreshAsync(() => randomPickEntryPortal.FetchAsync(Key));
                    _currentOperation = PageOperation.Edit;
                    await DataLoadForEditOperation(vm.Model);
                }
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
                if (successSave)
                {
                    TNS.ShowSuccess("Successfully saved entry");
                }
            }

            if (Key is not null)
            {
                randomPickSpinner.SpinNotAllowed();
            }

            return Task.CompletedTask;
        }

        #endregion

        #region Actions

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task SaveEntry()
        {
            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        vm.Model.TOfficialTournamentToGameTypeKey = officialTournamentToGameTypeKey ?? Guid.Empty;
                        vm.Model.TGroupToTournamentKey = groupToTournamentId;
                        Guid userId = await GetUserId();
                        vm.Model.TIdentityUserId = userId;
                        vm.Model.CreatedBy = (await GetUserId()).ToString();
                        vm.Model.TTeamKey = SelectedTeam!.TTeamKey;
                        await vm.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vm.Model.LastUpdatedBy = (await GetUserId()).ToString();
                        vm.Model.TTeamKey = SelectedTeam!.TTeamKey;
                        await vm.SaveAsync();
                        break;
                    default:
                        break;
                }

                if (vm.Exception != null)
                {
                    Logger.LogError("Random pick entry save failed: {ErrorObject}", vm.Exception);
                    TNS.ShowError($"Random pick entry save failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Random pick entry save failed: {ErrorObject}", ex);
                TNS.ShowError($"Random pick entry save failed: {ex.Message}");
            }
        }

        public async Task PickForMeAction()
        {
            await randomPickSpinner.PickForMeAsync();
        }
        private string GetSpinnerTypeCSS()
        {
            return randomPickSpinner.UseWheelSpinner() ? "spinner-wheel-wrap" : "spinner-tape-wrap";
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task RandomPickEntryViewModel_Saved()
        {
            switch (_currentOperation)
            {
                case PageOperation.Add:
                case PageOperation.Edit:
                    await NavigateToOfficialTournamentDashboard();
                    break;
                default:
                    break;
            }
        }

        private async Task NavigateToOfficialTournamentDashboard()
        {
            await vm.RefreshAsync(() => randomPickEntryPortal.FetchAsync(vm.Model.Key));
            var groupToTournamentKey = vm.Model.TGroupToTournamentKey;
            var groupToTournament = await groupToTournamentPortal.FetchAsync(groupToTournamentKey);

            await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
            var groupToTournamentURL = vmGroup.Model.IsOfficial ? "/customer/officialtournamentedit/" : "/customer/grouptournamentedit/";

            NavigationManagerInstance.NavigateTo(NavigationManagerInstance.GetUriWithQueryParameters(
                $"{groupToTournamentURL}{vm.Model.TGroupToTournamentKey}",
                new Dictionary<string, object?> { ["successSaveEntry"] = true }));
        }

        private void NavigateToTheSamePageReload()
        {
            NavigationManagerInstance
                               .NavigateTo(
                                   NavigationManagerInstance
                                       .GetUriWithQueryParameters($"/customer/randomPickEntry/{vm.Model.Key}",
                                           new Dictionary<string, object?>
                                           {
                                               ["successSave"] = true
                                           }));
        }

        private async Task RefreshSamePage()
        {
            await vm.RefreshAsync(() => randomPickEntryPortal.FetchAsync(vm.Model.Key));
            TNS.ShowSuccess("Random pick entry is saved.");
            StateHasChanged();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteEntry(Guid? key)
        {
            if (key == null) return;
            vm.Model.Delete();
            await vm.SaveAsync();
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

            // 4.     Anything else is inactive.
            return false;
        }

        /// <summary>
        /// Determines whether the entry content should be shown (active OR expired for readonly view).
        /// </summary>
        private bool ShouldShowEntryContent()
        {
            if (vmGroup?.Model == null) return false;
            return GroupSubscriptionActive() || vmGroup.Model.IsSubscriptionExpired;
        }

        /// <summary>
        /// Determines whether the page should be in read-only mode (subscription expired).
        /// </summary>
        private bool IsReadOnlyMode()
        {
            if (vmGroup?.Model == null) return false;
            return vmGroup.Model.IsSubscriptionExpired;
        }

        /// <summary>
        /// Navigate to subscription payment page with Base64URL token
        /// Used when subscription has expired
        /// </summary>
        private void NavigateToSubscriptionPayment()
        {
            var paymentData = new PaymentSessionData
            {
                Type = PaymentDataType.Subscription,
                Operation = Constants.StripeExtensions.GroupOperations.Edit,
                GroupKey = vmGroup.Model.Key
            };
            var token = PaymentTokenHelper.Encode(paymentData);
            NavigationManagerInstance.NavigateTo($"/customer/stripePayment/Subscription?d={token}");
        }

        #endregion

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        private async Task DataLoadForAddOperation()
        {
            var groupToTournament = await groupToTournamentPortal.FetchAsync(groupToTournamentId);

            var gameTypeKey = groupToTournament.TGameTypeKey;
            var tournamentKey = groupToTournament.TTournamentKey;
            officialTournamentURL = string.Format(UrlService.Customer.BracketViewTemplate, tournamentKey);
            await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
            CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);
            var officialTournamentToGameType = await officialTournamentToGameTypePortal.FetchAsync(gameTypeKey, tournamentKey);
            officialTournamentToGameTypeKey = officialTournamentToGameType.Key;
            _maxSpinCount = CurrentTournament.OfficialRandomPickTournamentMaxSpinCount > 0
                ? CurrentTournament.OfficialRandomPickTournamentMaxSpinCount
                : 1;

            if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vmGroup.Model != null)
            {
                _isLeader = true;
            }

            // Get teams
            tournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey, "MasterBracket")).ToList();
            tournamentToTeams = ReorderTeams(tournamentToTeams);


            // Validate if create action is allowed            
            var ea = await entryActionPortal.CreateAsync();
            ea.TIdentityUserId = await GetUserId();
            ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
            ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameType.Key ?? Guid.Empty;
            ea.ActionName = ActionService.Customer.RandomPickEntry.CreateAction;
            var randomPickEntryAction = await entryActionPortal.FetchAsync(ea);
            this.isSaveEntryActionAllowed = randomPickEntryAction.IsAllowed;

            // Auto-fill entry name
            vm.Model.Name = EntryService.GenerateEntryName(await GetUserName(), randomPickEntryAction.TotalCreatedEntriesForUser, Localizer["Common_Entry"]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="randomPickEntry"></param>
        /// <returns></returns>
        private async Task DataLoadForEditOperation(RandomPickEntry? randomPickEntry)
        {
            if (randomPickEntry != null)
            {
                IsEntryOwner = randomPickEntry.TIdentityUserId == _userId;
                officialTournamentToGameTypeKey = vm.Model.TOfficialTournamentToGameTypeKey;
                var groupToTournament = await groupToTournamentPortal.FetchAsync(randomPickEntry.TGroupToTournamentKey);
                var tournamentKey = groupToTournament.TTournamentKey;
                officialTournamentURL = string.Format(UrlService.Customer.BracketViewTemplate, tournamentKey);
                await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
                CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);
                _maxSpinCount = CurrentTournament.OfficialRandomPickTournamentMaxSpinCount > 0
                    ? CurrentTournament.OfficialRandomPickTournamentMaxSpinCount
                    : 1;

                if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vmGroup.Model != null)
                {
                    _isLeader = true;
                }

                // Get all teams
                tournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey, "MasterBracket")).ToList();
                SelectedTeam = tournamentToTeams.FirstOrDefault(t => t.TTeamKey == randomPickEntry.TTeamKey);

                // Validate if update action is allowed            
                var ea = await entryActionPortal.CreateAsync();
                ea.TIdentityUserId = await GetUserId();
                ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
                ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameTypeKey ?? Guid.Empty;
                ea.ActionName = ActionService.Customer.RandomPickEntry.UpdateAction;
                var randomPickUpdateEntryAction = await entryActionPortal.FetchAsync(ea);
                this.isSaveEntryActionAllowed = randomPickUpdateEntryAction.IsAllowed;
            }
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkedTournament"></param>
        /// <returns></returns>
        private bool EnabledForNewEntry()
        {
            return isSaveEntryActionAllowed ?? false;
        }

        private List<TournamentToTeam> ReorderTeams(List<TournamentToTeam> teams)
        {
            return teams.OrderBy(t => t.Seed).ThenBy(t => t.TeamName).ToList();
        }
        private async Task TeamSelected()
        {
            SelectedTeam = randomPickSpinner!.SelectedTeam;
            await SaveEntry();
        }

        private async Task OpenOfficialBracket()
        {
            await JS.InvokeVoidAsync("openInNewTab", officialTournamentURL);
        }
    }
}
