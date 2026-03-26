using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.FantasyEntries;
using Ignyte.MOTB.RazorComponents.SharedServices;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.OfficialTournamentToGameType;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Telerik.Blazor.Components;


namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections
{
    public partial class CreateFantasyEntry : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public Guid? groupToTournamentId { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        public Guid? officialTournamentToGameTypeKey { get; set; }

        private Tournament? CurrentTournament { get; set; }
        public List<TournamentToTeam> tournamentToTeams { get; set; } = new List<TournamentToTeam>();
        public List<TournamentToTeam> selectedTeams = new List<TournamentToTeam>();
        public int TotalFantasyValue => selectedTeams.Sum(team => team.FantasyValue);


        private decimal fantasyTournamentSalaryCap = -1;

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        private PageOperation _currentOperation = PageOperation.Edit;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private List<FantasyEntry> fantasyEntries = new List<FantasyEntry>();

        private bool IsModalLoading;
        private int _validToDays = -1;

        private Guid _userId;
        private bool? isSaveEntryActionAllowed { get; set; }

        public bool? IsEntryOwner { get; set; } = true;
        private TelerikPopup? PopupRef { get; set; }
        private string officialTournamentURL = string.Empty;
        private bool _isLeader = false;

        #region Component Events

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            vm.Saved += async () => await FantasyEntryViewModel_Saved();


            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                _userId = await GetUserId();
                await GetSubscriptionValidTo();


                if (Key is null)
                {
                    // Create new fantasy entry
                    await vm.RefreshAsync(() => fantasyEntryPortal.CreateAsync());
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
                    // Update existing fantasy entry
                    await vm.RefreshAsync(() => fantasyEntryPortal.FetchAsync(Key));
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
                        vm.Model.TOfficialTournamentToGameTypeKey = officialTournamentToGameTypeKey;
                        vm.Model.TGroupToTournamentKey = groupToTournamentId;
                        Guid userId = await GetUserId();
                        vm.Model.TIdentityUserId = userId;
                        vm.Model.CreatedBy = (await GetUserId()).ToString();
                        vm.Model.FantasyDraftedTeamList.Clear();
                        Logger.LogInformation($"Selected teams count before distinct: {selectedTeams.Count}");
                        selectedTeams = selectedTeams.DistinctBy(t => t.TTeamKey).ToList();
                        Logger.LogInformation($"Selected teams count after distinct: {selectedTeams.Count}");
                        foreach (var team in selectedTeams)
                        {
                            var dtoElement = new FantasyDraftedTeamDTO()
                            {
                                TeamKey = team.TTeamKey,
                                CreatedBy = (await GetUserId()).ToString()
                            };
                            vm.Model.FantasyDraftedTeamList.Add(fantasyDraftedTeamChildPortal.CreateChild(dtoElement));
                        }
                        await vm.SaveAsync();
                        break;
                    case PageOperation.Edit:
                        vm.Model.LastUpdatedBy = (await GetUserId()).ToString();
                        var selectedTeamKeys = selectedTeams.Select(x => x.TTeamKey).ToList();
                        var removedTeamKeys = vm.Model.FantasyDraftedTeamList.Where(t => !selectedTeamKeys.Contains(t.TeamKey)).Select(x => x.TeamKey).ToList();
                        var addedTeamKeys = selectedTeamKeys.Where(key => !vm.Model.FantasyDraftedTeamList.Any(t => t.TeamKey == key)).ToList();
                        foreach (var teamKey in removedTeamKeys)
                        {
                            var teamToRemove = vm.Model.FantasyDraftedTeamList.First(x => x.TeamKey == teamKey);
                            vm.Model.FantasyDraftedTeamList.Remove(teamToRemove);
                        }
                        foreach (var teamKey in addedTeamKeys)
                        {
                            var dtoElement = new FantasyDraftedTeamDTO()
                            {
                                TeamKey = teamKey,
                                FantasyEntryKey = vm.Model.Key ?? Guid.Empty,
                                CreatedBy = (await GetUserId()).ToString()
                            };
                            vm.Model.FantasyDraftedTeamList.Add(fantasyDraftedTeamChildPortal.CreateChild(dtoElement));
                        }
                        await vm.SaveAsync();
                        break;
                    default:
                        break;
                }

                if (vm.Exception != null)
                {
                    Logger.LogError("Fantasy entry save failed: {ErrorObject}", vm.Exception);
                    TNS.ShowError($"Fantasy entry save failed: {vm.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Fantasy entry save failed: {ErrorObject}", ex);
                TNS.ShowError($"Fantasy entry save failed: {ex.Message}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task FantasyEntryViewModel_Saved()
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
            await vm.RefreshAsync(() => fantasyEntryPortal.FetchAsync(vm.Model.Key));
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
                   .GetUriWithQueryParameters($"/customer/fantasyEntry/{vm.Model.Key}",
                       new Dictionary<string, object?>
                       {
                           ["successSave"] = true
                       }));
        }

        private async Task RefreshSamePage()
        {
            await vm.RefreshAsync(() => fantasyEntryPortal.FetchAsync(vm.Model.Key));
            TNS.ShowSuccess("Fantasy entry is saved.");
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

        #region PickForMe

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private Task PickForMe(MouseEventArgs arg)
        {
            //List<TournamentToTeam> selectedElements = SelectRandomElementsOptimized(tournamentToTeams, fantasyTournamentSalaryCap);
            //selectedTeams.AddRange(selectedElements);

            selectedTeams = AddRandomElementsUpToBudget(tournamentToTeams, selectedTeams, fantasyTournamentSalaryCap);
            selectedTeams = ReorderTeams(selectedTeams);

            TNS.ShowInfo("Pick For Me selected");
            return Task.CompletedTask;
        }

        /// <summary>
        /// Adds random elements to an existing list as long as the sum of their FantasyValue does not exceed FantasySalaryCup.
        /// </summary>
        /// <param name="allElements">The original list of all elements.</param>
        /// <param name="existingSelected">The existing list of selected elements.</param>
        /// <param name="fantasySalaryCup">The maximum allowed sum of FantasyValue.</param>
        /// <returns>The updated list of selected elements.</returns>
        public static List<TournamentToTeam> AddRandomElementsUpToBudget(
            List<TournamentToTeam> allElements,
            List<TournamentToTeam> existingSelected,
            decimal fantasySalaryCup)
        {
            // Create a copy of the existing selected list to avoid modifying the original
            var selected = new List<TournamentToTeam>(existingSelected);
            var initialSelectedCount = selected.Count;
            decimal total = selected.Sum(e => e.FantasyValue);

            // Create a list of remaining elements (those not already selected)
            var remaining = allElements.Except(selected).ToList();

            Random rand = new Random();
            bool canAddMore = true;

            CreateListPickForMe(fantasySalaryCup, canAddMore, remaining, rand, total, selected);

            if (initialSelectedCount == selected.Count)
            {
                selected.Clear();
                total = 0;
                remaining = allElements.ToList();
                rand = new Random();
                canAddMore = true;
                CreateListPickForMe(fantasySalaryCup, canAddMore, remaining, rand, total, selected);
            }

            return selected;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="fantasySalaryCup"></param>
        /// <param name="canAddMore"></param>
        /// <param name="remaining"></param>
        /// <param name="rand"></param>
        /// <param name="total"></param>
        /// <param name="selected"></param>
        private static void CreateListPickForMe(decimal fantasySalaryCup, bool canAddMore, List<TournamentToTeam> remaining, Random rand,
            decimal total, List<TournamentToTeam> selected)
        {
            while (canAddMore && remaining.Count > 0)
            {
                // Shuffle the remaining elements
                var shuffled = remaining.OrderBy(e => rand.Next()).ToList();
                canAddMore = false;

                foreach (var elem in shuffled)
                {
                    if (total + elem.FantasyValue <= fantasySalaryCup)
                    {
                        selected.Add(elem);
                        total += elem.FantasyValue;
                        remaining.Remove(elem);
                        canAddMore = true; // We can try again
                    }
                }
            }
        }

        private void PickForMe(int percentageOfFavoritesToBeSelected)
        {
            if (percentageOfFavoritesToBeSelected is < 0 or > 100)
            {
                PopupRef?.Hide();
                throw new ArgumentOutOfRangeException(nameof(percentageOfFavoritesToBeSelected), "Percetage of favorites must be between 0 and 100.");
            }

            selectedTeams = AddUnderdogVsFavoritesTeamsUpToBudget(tournamentToTeams, selectedTeams, fantasyTournamentSalaryCap, percentageOfFavoritesToBeSelected);
            selectedTeams = ReorderTeams(selectedTeams);
            PopupRef?.Hide();

            TNS.ShowInfo("Pick For Me selected");
        }

        /// <summary>
        /// Adds random elements to an existing list as long as the sum of their FantasyValue does not exceed FantasySalaryCup.
        /// </summary>
        /// <param name="teamsAll">The original list of all elements.</param>
        /// <param name="teamsExistingSelected">The existing list of selected elements.</param>
        /// <param name="fantasySalaryCup">The maximum allowed sum of FantasyValue.</param>
        /// <param name="percentageOfFavoritesToBeSelected">percentage of teams that will be favorites</param>
        /// <returns>The updated list of selected elements.</returns>
        public List<TournamentToTeam> AddUnderdogVsFavoritesTeamsUpToBudget(
            List<TournamentToTeam> teamsAll,
            List<TournamentToTeam> teamsExistingSelected,
            decimal fantasySalaryCup,
            int percentageOfFavoritesToBeSelected)
        {
            // Create a copy of the existing selected list to avoid modifying the original
            var teamsSelected = new List<TournamentToTeam>(teamsExistingSelected);
            var initialSelectedCount = teamsSelected.Count;
            decimal total = teamsSelected.Sum(e => e.FantasyValue);

            // Create a list of remaining elements (those not already selected)
            var teamsRemaining = teamsAll.Except(teamsSelected).ToList();

            Random rand = new Random();
            bool canAddMore = true;

            CreateListPickForMeUnderdogsVsFavorites(teamsAll, teamsSelected, teamsRemaining, fantasySalaryCup, canAddMore, rand, total, percentageOfFavoritesToBeSelected);

            // Reset and pick new list of teams
            if (initialSelectedCount == teamsSelected.Count)
            {
                teamsSelected.Clear();
                total = 0;
                teamsRemaining = teamsAll.ToList();
                rand = new Random();
                canAddMore = true;
                CreateListPickForMeUnderdogsVsFavorites(teamsAll, teamsSelected, teamsRemaining, fantasySalaryCup, canAddMore, rand, total, percentageOfFavoritesToBeSelected);
            }

            return teamsSelected;
        }

        private void CreateListPickForMeUnderdogsVsFavorites(List<TournamentToTeam> teamsAll,
            List<TournamentToTeam> teamSelected, List<TournamentToTeam> teamsRemaining,
            decimal fantasySalaryCup, bool canAddMore, Random rand,
            decimal total, int favoritesPercentageSelected)
        {
            // Q1: Is selected team underdog or favorite?
            // Selected team is favorite if its seed is bigger than average seed
            // Selected team is favorite if its seed is bigger than seed of half teams in the list
            var averageSeed = (decimal)teamsAll.Sum(t => t.Seed) / teamsAll.Count();

            try
            {
                while (canAddMore && teamsRemaining.Count > 0)
                {
                    decimal favoritesPercentage = FavoritesPercentageCalculate(teamSelected, averageSeed);

                    // Select underdog or favorite teams
                    var selectTeamFromFavorites = ShouldTeamBeSelectedFromFavorites(favoritesPercentage, favoritesPercentageSelected);

                    var teamsAvailable = selectTeamFromFavorites ? teamsRemaining.Where(t => t.Seed < averageSeed) : teamsRemaining.Where(t => t.Seed > averageSeed);
                    // Remove teams that are over budget
                    teamsAvailable = teamsAvailable.Where(t => total + t.FantasyValue <= fantasySalaryCup);
                    // Shuffle the remaining elements
                    teamsAvailable = teamsAvailable.OrderBy(e => rand.Next()).ToList();
                    var elem = teamsAvailable.FirstOrDefault();
                    canAddMore = false;
                    if (elem != null)
                    {
                        // Add new team to the list
                        if (total + elem.FantasyValue <= fantasySalaryCup)
                        {
                            teamSelected.Add(elem);
                            total += elem.FantasyValue;
                            teamsRemaining.Remove(elem);
                            canAddMore = true; // We can try again
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Pick for me failed {ErrorObject}", ex);
                TNS.ShowError($"Pick for me failed: {ex.Message}");
            }
        }

        /// <summary>
        /// This method is neede to cover corner cases, none or all favorites
        /// </summary>
        /// <param name="favoritesPercentage"></param>
        /// <param name="favoritesPercentageSelected"></param>
        /// <returns></returns>
        private bool ShouldTeamBeSelectedFromFavorites(decimal favoritesPercentage, int favoritesPercentageSelected)
        {
            var result = false;
            if (favoritesPercentageSelected == 0)
            {
                result = false;
            }
            else if (favoritesPercentageSelected == 100)
            {
                result = true;
            }
            else
            {
                result = favoritesPercentage < favoritesPercentageSelected;
            }
            return result;
        }

        private decimal FavoritesPercentageCalculate(List<TournamentToTeam> teamSelected, decimal averageSeed)
        {
            var favoritesCount = 0;
            foreach (var team in teamSelected)
            {
                var isFavorite = team.Seed < averageSeed;
                if (isFavorite)
                {
                    favoritesCount++;
                }
            }
            decimal favoritesPercentage = teamSelected.Count() > 0 ? (decimal)favoritesCount / teamSelected.Count() * 100 : 0;
            return favoritesPercentage;
        }

        #endregion

        #region CopyExistingEntry

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private async Task CopyExistingEntry(MouseEventArgs arg)
        {
            IsModalLoading = true;

            if (Key != null)
            {
                fantasyEntries = (await fantasyEntryListPortal.FetchAsync(_userId, officialTournamentToGameTypeKey))
                    .Where(entry => entry.Key != Key)
                    .OrderBy(entry => entry.Name)
                    .ToList();
            }
            else
            {
                fantasyEntries = (await fantasyEntryListPortal.FetchAsync(_userId, officialTournamentToGameTypeKey))
                    .OrderBy(entry => entry.Name)
                    .ToList();
            }


            IsModalLoading = false;
            StateHasChanged();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fantasyEntry"></param>
        private void SelectFantasyEntry(FantasyEntry fantasyEntry)
        {
            selectedTeams.Clear();
            fantasyEntry.FantasyDraftedTeamList.ToList().ForEach(x =>
            {
                var team = tournamentToTeams.FirstOrDefault(t => t.TTeamKey == x.TeamKey);
                if (team != null)
                {
                    selectedTeams.Add(team);
                }
            });
            selectedTeams = ReorderTeams(selectedTeams);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fantasyEntry"></param>
        /// <param name="teamText"></param>
        /// <param name="teamsValue"></param>
        /// <returns></returns>
        private int TeamsCountAndValues(FantasyEntry fantasyEntry, out string teamText, out int teamsValue)
        {
            var teamsCount = fantasyEntry.FantasyDraftedTeamList.Count;
            teamText = teamsCount == 1 ? "team" : "teams";

            teamsValue = 0;
            foreach (var team in fantasyEntry.FantasyDraftedTeamList)
            {
                var selectedTeam = tournamentToTeams.FirstOrDefault(x => x.TTeamKey == team.TeamKey);
                if (selectedTeam != null)
                {
                    teamsValue += selectedTeam.FantasyValue;
                }
            }

            return teamsCount;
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
            officialTournamentURL = string.Format(UrlService.Customer.BracketViewTemplate,tournamentKey);
            await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
            CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);
            var officialTournamentToGameType = await officialTournamentToGameTypePortal.FetchAsync(gameTypeKey, tournamentKey);
            officialTournamentToGameTypeKey = officialTournamentToGameType.Key;

            if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vmGroup.Model != null)
            {
                _isLeader = true;
            }

            // Get teams
            tournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey, "MasterBracket")).ToList();
            tournamentToTeams = ReorderTeams(tournamentToTeams);

            fantasyTournamentSalaryCap = (await officialTournamentToGameTypePortal.FetchAsync(officialTournamentToGameTypeKey)).FantasySalaryCup ?? -1;

            // Validate if create action is allowed            
            var ea = await entryActionPortal.CreateAsync();
            ea.TIdentityUserId = await GetUserId();
            ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
            ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameType.Key ?? Guid.Empty;
            ea.ActionName = ActionService.Customer.FantasyEntry.CreateAction;
            var fantasyCreateEntryAction = await entryActionPortal.FetchAsync(ea);
            this.isSaveEntryActionAllowed = fantasyCreateEntryAction.IsAllowed;

            // Auto-fill entry name
            vm.Model.Name = EntryService.GenerateEntryName(await GetUserName(), fantasyCreateEntryAction.TotalCreatedEntriesForUser, Localizer["Common_Entry"]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fantasyEntry"></param>
        /// <returns></returns>
        private async Task DataLoadForEditOperation(FantasyEntry? fantasyEntry)
        {
            if (fantasyEntry != null)
            {
                IsEntryOwner = fantasyEntry.TIdentityUserId == _userId;
                officialTournamentToGameTypeKey = vm.Model.TOfficialTournamentToGameTypeKey;
                var groupToTournament = await groupToTournamentPortal.FetchAsync(fantasyEntry.TGroupToTournamentKey);
                var tournamentKey = groupToTournament.TTournamentKey;
                officialTournamentURL = string.Format(UrlService.Customer.BracketViewTemplate, tournamentKey);
                await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
                CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);

                if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vmGroup.Model != null)
                {
                    _isLeader = true;
                }

                // Get all teams
                tournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey, "MasterBracket")).ToList();
                tournamentToTeams = ReorderTeams(tournamentToTeams);
                var currentlySelectedTeamKeys = fantasyEntry.FantasyDraftedTeamList.Select(x => x.TeamKey).ToList();

                // Get currently selected teams
                selectedTeams = tournamentToTeams.Where(x => currentlySelectedTeamKeys.Contains(x.TTeamKey)).ToList();

                fantasyTournamentSalaryCap =
                    (await officialTournamentToGameTypePortal.FetchAsync(vm.Model.TOfficialTournamentToGameTypeKey))
                    .FantasySalaryCup ?? -1;

                // Validate if update action is allowed            
                var ea = await entryActionPortal.CreateAsync();
                ea.TIdentityUserId = await GetUserId();
                ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
                ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameTypeKey ?? Guid.Empty;
                ea.ActionName = ActionService.Customer.FantasyEntry.UpdateAction;
                var fantasyUpdateEntryAction = await entryActionPortal.FetchAsync(ea);
                this.isSaveEntryActionAllowed = fantasyUpdateEntryAction.IsAllowed;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        private void AddTeam(TournamentToTeam tournamentToTeam)
        {
            if (!selectedTeams.Contains(tournamentToTeam))
            {
                var currentTotalFantasyValue = selectedTeams.Sum(team => team.FantasyValue);

                if (currentTotalFantasyValue + tournamentToTeam.FantasyValue > fantasyTournamentSalaryCap)
                {
                    Logger.LogWarning("Fantasy value limit exceeded");
                    TNS.ShowError("Fantasy value limit exceeded");
                    return;
                }

                selectedTeams.Add(tournamentToTeam);
                selectedTeams = ReorderTeams(selectedTeams);
            }
        }

        private void AddRemoveTeam(TournamentToTeam tournamentToTeam) 
        {
            if (!selectedTeams.Contains(tournamentToTeam))
            {
                // Add team
                var currentTotalFantasyValue = selectedTeams.Sum(team => team.FantasyValue);

                if (currentTotalFantasyValue + tournamentToTeam.FantasyValue > fantasyTournamentSalaryCap)
                {
                    Logger.LogWarning("Fantasy value limit exceeded");
                    TNS.ShowError("Fantasy value limit exceeded");
                    return;
                }

                selectedTeams.Add(tournamentToTeam);
                selectedTeams = ReorderTeams(selectedTeams);
            }
            else 
            {
                // Remove team
                selectedTeams.Remove(tournamentToTeam);
                selectedTeams = ReorderTeams(selectedTeams);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        private void RemoveTeam(TournamentToTeam tournamentToTeam)
        {
            selectedTeams.Remove(tournamentToTeam);
            selectedTeams = ReorderTeams(selectedTeams);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Task RemoveAllTeams()
        {
            selectedTeams.Clear();
            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        /// <returns></returns>
        private string IsTeamSelectedClass(TournamentToTeam tournamentToTeam)
        {
            if (selectedTeams.Contains(tournamentToTeam))
            {
                return "btn btn-success btn-circle btn-select-remove-team";
            }
            else
            {
                return "btn btn-outline-primary btn-circle btn-select-remove-team border-2";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        /// <returns></returns>
        private string IsTeamSelectedIClass(TournamentToTeam tournamentToTeam)
        {
            if (selectedTeams.Contains(tournamentToTeam))
            {
                return "fa-sharp fa-solid fa-check fa-xl ico-selected";
            }
            else
            {
                return "fa-sharp fa-solid fa-plus fa-xl ico-add";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool EnabledForNewEntry()
        {
            return isSaveEntryActionAllowed != null && isSaveEntryActionAllowed.Value;
        }

        private List<TournamentToTeam> ReorderTeams(List<TournamentToTeam> teams)
        {
            return teams.OrderBy(t => t.Seed).ThenBy(t => t.TeamName).ToList();
        }

        private async Task OpenOfficialBracket() { 
            await JS.InvokeVoidAsync("openInNewTab", officialTournamentURL);
        }
    }
}
