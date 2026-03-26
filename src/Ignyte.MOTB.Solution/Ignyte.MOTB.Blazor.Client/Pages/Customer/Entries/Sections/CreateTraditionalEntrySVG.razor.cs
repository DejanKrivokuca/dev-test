using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedServices;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.Games;
using Microsoft.AspNetCore.Components.Web;
using Ignyte.MOTB.BusinessLayer.TraditionalEntries;
using Ignyte.TournamentBracket.Blazor;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.RazorComponents.TournamentBracket.Boxes;
using BracketDto = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.RazorComponents.TournamentBracket;
using Telerik.Blazor.Components;
using Ignyte.MOTB.BusinessLayer.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections
{
    public partial class CreateTraditionalEntrySVG : CustomComponentBase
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

        public Guid? officialTournamentToGameTypeKey { get; set; }

        private TelerikPopup? PopupRef { get; set; }


        private PageOperation _currentOperation = PageOperation.Edit;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private Tournament? CurrentTournament { get; set; }
        private List<Game> tournamentGames = new List<Game>();

        private List<TraditionalEntry> traditionalEntries = new List<TraditionalEntry>();
        private bool IsModalLoading;
        private Guid _userId;
        private bool? isSaveEntryActionAllowed { get; set; }

        public bool? IsEntryOwner { get; set; } = true;
        private int _validToDays = -1;
        private bool _isLeader = false;

        TournamentBracketLeftToRightV2 tournamentBracket = new TournamentBracketLeftToRightV2();

        TeamBoxInputSettings teamBoxInputSettings { get; set; } = new TeamBoxInputSettings()
        {
            OnTeamBoxClickBehavior = TeamBoxInputSettings.OnTeamBoxClickBehaviorEnum.AutomaticWinnerControl,
            IsScoreChangeble = false,
            IsSeedChangeble = false
        };

        BracketDto.BracketData? CurrentBracketData;

        #region Component Events

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            traditionalEntryViewModel.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            traditionalEntryViewModel.Saved += async () => await TraditionalEntryViewModel_Saved();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                _userId = await GetUserId();
                await GetSubscriptionValidTo();

                if (Key is null)
                {
                    // Create new traditional entry
                    _currentOperation = PageOperation.Add;
                    await traditionalEntryViewModel.RefreshAsync(() => traditionalEntryPortal.CreateAsync());
                    if (groupToTournamentId != null)
                    {
                        await DataLoadForAddOperation(groupToTournamentId);
                        if (!(isSaveEntryActionAllowed ?? false) && (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive))
                        {
                            TNS.ShowError("Entry creation is not allowed.");
                        }
                    }
                }
                else
                {
                    // Update existing traditional entry
                    _currentOperation = PageOperation.Edit;
                    await traditionalEntryViewModel.RefreshAsync(() => traditionalEntryPortal.FetchAsync(Key));
                    await DataLoadForEditOperation(traditionalEntryViewModel.Model);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                if (successSave)
                {
                    TNS.ShowSuccess("Successfully saved entry");
                }
            }
        }

        #endregion

        #region Actions
        public async Task SaveEntry()
        {
            Guid? traditionalEntryKey = Guid.Empty;
            try
            {
                switch (_currentOperation)
                {
                    case PageOperation.Add:
                        traditionalEntryViewModel.Model.TOfficialTournamentToGameTypeKey = officialTournamentToGameTypeKey;
                        traditionalEntryViewModel.Model.TGroupToTournamentKey = groupToTournamentId;
                        Guid userId = await GetUserId();
                        traditionalEntryViewModel.Model.TIdentityUserId = userId;
                        traditionalEntryViewModel.Model.CreatedBy = (await GetUserId()).ToString();
                        var newGames = getGamesFromBracket(traditionalEntryViewModel.Model);
                        traditionalEntryViewModel.Model.GameList.AddRange(newGames);
                        await traditionalEntryViewModel.SaveAsync();
                        traditionalEntryKey = traditionalEntryViewModel.Model.Key;
                        break;
                    case PageOperation.Edit:
                        traditionalEntryViewModel.Model.LastUpdatedBy = (await GetUserId()).ToString();
                        var oldGames = getGamesFromBracket(traditionalEntryViewModel.Model);
                        traditionalEntryViewModel.Model.GameList.Clear();
                        traditionalEntryViewModel.Model.GameList.AddRange(oldGames);
                        await traditionalEntryViewModel.SaveAsync();
                        traditionalEntryKey = traditionalEntryViewModel.Model.Key;
                        break;
                    default:
                        break;
                }

                if (traditionalEntryViewModel.Exception != null)
                {
                    Logger.LogError("Traditional entry save failed: {ErrorObject}", traditionalEntryViewModel.Exception);
                    TNS.ShowError($"Traditional entry save failed: {traditionalEntryViewModel.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Traditional entry save failed: {ErrorObject}", ex.Message);
                TNS.ShowError($"Traditional entry save failed: {ex.Message}");
            }
        }




        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task TraditionalEntryViewModel_Saved()
        {
            switch (_currentOperation)
            {
                case PageOperation.Add:
                case PageOperation.Edit:
                    await NavigateToGroupTournamentDashboard();
                    break;
                default:
                    break;
            }
        }

        private async Task NavigateToGroupTournamentDashboard()
        {
            await traditionalEntryViewModel.RefreshAsync(() => traditionalEntryPortal.FetchAsync(traditionalEntryViewModel.Model.Key));
            var groupToTournamentKey = traditionalEntryViewModel.Model.TGroupToTournamentKey;
            var groupToTournament = await groupToTournamentPortal.FetchAsync(groupToTournamentKey);

            await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
            var groupToTournamentURL = vmGroup.Model.IsOfficial ? "/customer/officialtournamentedit/" : "/customer/grouptournamentedit/";

            NavigationManagerInstance.NavigateTo(NavigationManagerInstance.GetUriWithQueryParameters(
                $"{groupToTournamentURL}{traditionalEntryViewModel.Model.TGroupToTournamentKey}",
                new Dictionary<string, object?> { ["successSaveEntry"] = true }));
        }

        private void NavigateToTheSamePageReload()
        {
            NavigationManagerInstance
           .NavigateTo(
               NavigationManagerInstance
                   .GetUriWithQueryParameters($"/customer/traditionalEntry/{traditionalEntryViewModel.Model.Key}",
                       new Dictionary<string, object?>
                       {
                           ["successSave"] = true
                       }));
        }

        private async Task RefreshSamePage()
        {
            await traditionalEntryViewModel.RefreshAsync(() => traditionalEntryPortal.FetchAsync(traditionalEntryViewModel.Model.Key));
            TNS.ShowSuccess("Traditional entry is saved.");
            ResetUI();
            StateHasChanged();
        }


        public async Task DeleteEntry(Guid? key)
        {
            if (key == null) return;
            traditionalEntryViewModel.Model.Delete();
            await traditionalEntryViewModel.SaveAsync();
        }

        private async Task CopyExistingEntry(MouseEventArgs arg)
        {
            IsModalLoading = true;
            if (Key != null)
            {
                traditionalEntries = (await traditionalEntryListPortal.FetchAsync(_userId, officialTournamentToGameTypeKey))
                    .Where(entry => entry.Key != Key)
                    .OrderBy(entry => entry.Name)
                    .ToList();
            }
            else
            {
                traditionalEntries = (await traditionalEntryListPortal.FetchAsync(_userId, officialTournamentToGameTypeKey))
                    .OrderBy(entry => entry.Name)
                    .ToList();
            }

            IsModalLoading = false;
            ResetUI();
            await InvokeAsync(() => StateHasChanged());
        }

        private void ResetUI()
        {
            PopupRef?.Hide();
        }

        private async Task SelectTraditionalEntry(TraditionalEntry traditionalEntry)
        {
            var gamesToLoad = (await gameListPortal.FetchAsync(traditionalEntry.TBracketKey)).ToList();

            var currentGames = getGamesFromBracket(traditionalEntryViewModel.Model);
            currentGames.OrderBy(g => g.RoundNumber);

            foreach (var game in currentGames)
            {
                var gameToLoad = gamesToLoad.FirstOrDefault(g =>
                    g.RoundNumber == game.RoundNumber && g.GameNumber == game.GameNumber);

                game.Team1TTeamKey = gameToLoad?.Team1TTeamKey;
                game.Team2TTeamKey = gameToLoad?.Team2TTeamKey;
                game.WinnerTTeamKey = gameToLoad?.WinnerTTeamKey;
            }

            setGamesToBracket(currentGames);
            tournamentBracket.Refresh();
            TNS.ShowInfo("Existing Traditional Entry loaded");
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

        #region Pick for me strategies

        /// <summary>
        /// Method that selects the winners in a bracket by randomly determining, for each round,
        /// a percentage of matches in which the team with the better seed wins, where weightFactor
        /// is a value between 0 and 100.
        /// </summary>
        /// <param name="weightFactor">
        /// A value between 0 and 100 that determines the percentage of matches in each round
        /// in which the team with the better seed will win. For example, weightFactor = 70 means
        /// that in 70% of the matches the team with the lower numerical seed value will win.
        /// </param>
        public void PickForMeWeightedByRound(int weightFactor)
        {
            if (weightFactor is < 0 or > 100)
            {
                PopupRef?.Hide();
                throw new ArgumentOutOfRangeException(nameof(weightFactor), "weightFactor must be between 0 and 100.");
            }

            try
            {
                var currentGames = getGamesFromBracket(traditionalEntryViewModel.Model);
                var lastRound = currentGames.Select(g => g.RoundNumber).Max();
                var allWinnersAreSelected = currentGames.All(g => g.WinnerTTeamKey != null);
                var teamsInTournament = getTeamsFromBracket();

                // Group matches by rounds
                var rounds = currentGames.GroupBy(g => g.RoundNumber).OrderBy(grp => grp.Key); ;

                // Initialize Random once, not for every round/match
                Random r = new Random();

                foreach (var roundGroup in rounds)
                {
                    var gamesInRound = roundGroup.ToList();
                    int totalGames = gamesInRound.Count;

                    // Determine how many matches the team with the better seed should win
                    int numBetterWins = (int)Math.Round((weightFactor / 100.0) * totalGames);

                    // Shuffle the matches to randomly decide which ones will result in a "better seed win"
                    var shuffledGames = gamesInRound.OrderBy(x => r.Next()).ToList();

                    // Go through the matches in that round
                    for (int i = 0; i < totalGames; i++)
                    {
                        var game = shuffledGames[i];

                        // If all winners are already selected or the winner is not set for this match
                        if (allWinnersAreSelected || game.WinnerTTeamKey == null)
                        {
                            Guid? winningTeamKey;

                            var gameTeam1 = teamsInTournament.FirstOrDefault(item => item.Key.Equals(game.Team1TTeamKey));
                            var gameTeam2 = teamsInTournament.FirstOrDefault(item => item.Key.Equals(game.Team2TTeamKey));
                            if (gameTeam1 == null || gameTeam2 == null) continue;

                            // If the seeds are equal, choose randomly
                            if (gameTeam1.Seed == gameTeam2.Seed)
                            {
                                int rInt = r.Next(1, 3); // 1 or 2
                                winningTeamKey = (rInt == 1) ? game.Team1TTeamKey : game.Team2TTeamKey;
                            }
                            else
                            {
                                bool team1IsBetter = gameTeam1.Seed < gameTeam2.Seed; // A smaller number means a better seed

                                // The first numBetterWins matches from shuffledGames get a win for the team with the better seed
                                if (i < numBetterWins)
                                {
                                    winningTeamKey = team1IsBetter ? game.Team1TTeamKey : game.Team2TTeamKey;
                                }
                                else
                                {
                                    // The remaining matches: assign the win to the team with the worse seed
                                    winningTeamKey = team1IsBetter ? game.Team2TTeamKey : game.Team1TTeamKey;
                                }
                            }

                            game.WinnerTTeamKey = winningTeamKey;

                            // Set the winner in the next round if there's a corresponding match
                            var nextRoundTeam1TGame =
                                currentGames.FirstOrDefault(g => g.Team1PreviousTGameKey.Equals(game.Key));
                            var nextRoundTeam2TGame =
                                currentGames.FirstOrDefault(g => g.Team2PreviousTGameKey.Equals(game.Key));
                            if (nextRoundTeam1TGame != null && nextRoundTeam2TGame == null)
                            {
                                nextRoundTeam1TGame.Team1TTeamKey = winningTeamKey;
                            }
                            else if (nextRoundTeam1TGame == null && nextRoundTeam2TGame != null)
                            {
                                nextRoundTeam2TGame.Team2TTeamKey = winningTeamKey;
                            }
                            else if (nextRoundTeam1TGame == null && nextRoundTeam2TGame == null &&
                                     game.RoundNumber == lastRound)
                            {
                                // There are no more matches for the last round
                            }
                            else
                            {
                                Logger.LogError(
                                    "Games are not properly set up, game (round,number) =({RoundNumber}, {GameNumber})",
                                    game.RoundNumber, game.GameNumber);
                                TNS.ShowError(
                                    $"Games are not properly set up, game (round,number) =({game.RoundNumber},{game.GameNumber})");
                            }
                        }
                    }
                }

                setGamesToBracket(currentGames);
                tournamentBracket.Refresh();
            }
            catch (Exception ex)
            {
                Logger.LogError("Problem creating Bracket: {ExceptionObject}", ex);
                TNS.ShowError($"Problem creating Bracket: {ex.Message}");
            }
            finally
            {
                PopupRef?.Hide();
            }
        }

        public void PickForMeRandom()
        {
            var currentGames = getGamesFromBracket(traditionalEntryViewModel.Model);

            var lastRound = currentGames.Select(g => g.RoundNumber).Max();
            var allWinnersAreSelected = currentGames.All(g => g.WinnerTTeamKey != null);
            foreach (var game in currentGames)
            {
                // Add winners only for not selected games
                // If all winners are selected, select all winners again
                if (allWinnersAreSelected || game.WinnerTTeamKey == null)
                {
                    // Chose winner
                    Random r = new Random();
                    int rInt = r.Next(1, 3); // random int 1 or 2
                    var randomGameTeamWinnerKey = rInt == 1 ? game.Team1TTeamKey : game.Team2TTeamKey;
                    game.WinnerTTeamKey = randomGameTeamWinnerKey;
                    // Set winner as next round team
                    var nextRoundTeam1TGame = currentGames.FirstOrDefault(g => g.Team1PreviousTGameKey.Equals(game.Key));
                    var nextRoundTeam2TGame = currentGames.FirstOrDefault(g => g.Team2PreviousTGameKey.Equals(game.Key));
                    if (nextRoundTeam1TGame != null && nextRoundTeam2TGame == null)
                    {
                        nextRoundTeam1TGame.Team1TTeamKey = randomGameTeamWinnerKey;
                    }
                    else if (nextRoundTeam1TGame == null && nextRoundTeam2TGame != null)
                    {
                        nextRoundTeam2TGame.Team2TTeamKey = randomGameTeamWinnerKey;
                    }
                    else if (nextRoundTeam1TGame == null && nextRoundTeam2TGame == null && game.RoundNumber == lastRound)
                    {
                        // no next games for last round
                    }
                    else
                    {
                        Logger.LogError("Games are not properly setup, game (round,number ) =({RoundNumber}, {GameNumber})", game.RoundNumber, game.GameNumber);
                        TNS.ShowError($"Games are not properly setup, game (round,number ) =({game.RoundNumber},{game.GameNumber})");
                    }
                }
            }

            setGamesToBracket(currentGames);
            tournamentBracket.Refresh();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupToTournamentKey"></param>
        /// <returns></returns>
        private async Task DataLoadForAddOperation(Guid? groupToTournamentKey)
        {
            var groupToTournament = await groupToTournamentPortal.FetchAsync(groupToTournamentKey);
            var gameTypeKey = groupToTournament.TGameTypeKey;
            var tournamentKey = groupToTournament.TTournamentKey;
            await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
            CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);

            var officialTournamentToGameType = await officialTournamentToGameTypePortal.FetchAsync(gameTypeKey, tournamentKey);
            officialTournamentToGameTypeKey = officialTournamentToGameType.Key;

            if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vmGroup.Model != null)
            {
                _isLeader = true;
            }

            // Get Games
            var games = (await gameListPortal.FetchAsync(CurrentTournament.MasterTBracketKey)).ToList();
            BrockeConnectionWithOldBracketAndGames(games);
            if (games != null)
            {
                tournamentGames.AddRange(games);
            }
            // Get Teams
            var tournamentTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey));
            LoadDataToTheBracket(CurrentTournament, tournamentGames, tournamentTeams);

            // Validate if create acttion is allowed            
            var ea = await entryActionPortal.CreateAsync();
            ea.TIdentityUserId = await GetUserId();
            ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
            ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameType.Key ?? Guid.Empty;
            ea.ActionName = ActionService.Customer.TraditionalEntry.CreateAction;
            var traditionalEntryAction = await entryActionPortal.FetchAsync(ea);
            this.isSaveEntryActionAllowed = traditionalEntryAction.IsAllowed;

            // Auto-fill entry name
            traditionalEntryViewModel.Model.Name = EntryService.GenerateEntryName(await GetUserName(), traditionalEntryAction.TotalCreatedEntriesForUser, Localizer["Common_Entry"]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="traditionalEntry"></param>
        /// <returns></returns>
        private async Task DataLoadForEditOperation(TraditionalEntry? traditionalEntry)
        {
            if (traditionalEntry != null)
            {
                IsEntryOwner = traditionalEntry.TIdentityUserId == _userId;
                var groupToTournament =
                    await groupToTournamentPortal.FetchAsync(traditionalEntry.TGroupToTournamentKey);
                var tournamentKey = groupToTournament.TTournamentKey;
                await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
                CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);
                officialTournamentToGameTypeKey = traditionalEntry.TOfficialTournamentToGameTypeKey;

                if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vmGroup.Model != null)
                {
                    _isLeader = true;
                }

                // Get Games
                var games = (await gameListPortal.FetchAsync(traditionalEntry.TBracketKey)).ToList();
                if (games != null)
                {
                    tournamentGames.AddRange(games);
                }

                // Get Teams
                var tournamentTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey));
                LoadDataToTheBracket(CurrentTournament, tournamentGames, tournamentTeams);

                // Validate if update action is allowed            
                var ea = await entryActionPortal.CreateAsync();
                ea.TIdentityUserId = await GetUserId();
                ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
                ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameTypeKey ?? Guid.Empty;
                ea.ActionName = ActionService.Customer.TraditionalEntry.UpdateAction;
                var traditionalEntryAction = await entryActionPortal.FetchAsync(ea);
                this.isSaveEntryActionAllowed = traditionalEntryAction.IsAllowed;
            }
        }

        private void BrockeConnectionWithOldBracketAndGames(List<Game> games)
        {
            // Broke conneciton between master bracket and the games. 
            // Change game keys
            Dictionary<Guid, Guid> gameNewIds = new Dictionary<Guid, Guid>();
            foreach (var game in games)
            {
                game.TBracketKey = Guid.Empty;
                var currentGameKey = game.Key ?? Guid.Empty;
                var currentGameTeam1PreviousTGameKey = game.Team1PreviousTGameKey ?? Guid.Empty;
                var currentGameTeam2PreviousTGameKey = game.Team2PreviousTGameKey ?? Guid.Empty;

                // Generate new game keys
                if (!gameNewIds.ContainsKey(currentGameKey) && (currentGameKey != Guid.Empty))
                {
                    gameNewIds.Add(currentGameKey, Guid.NewGuid());
                }

                if (!gameNewIds.ContainsKey(currentGameTeam1PreviousTGameKey) && (currentGameTeam1PreviousTGameKey != Guid.Empty))
                {
                    gameNewIds.Add(currentGameTeam1PreviousTGameKey, Guid.NewGuid());
                }

                if (!gameNewIds.ContainsKey(currentGameTeam2PreviousTGameKey) && (currentGameTeam2PreviousTGameKey != Guid.Empty))
                {
                    gameNewIds.Add(currentGameTeam2PreviousTGameKey, Guid.NewGuid());
                }

                // Set new game keys
                if (currentGameKey != Guid.Empty)
                {
                    game.Key = gameNewIds[currentGameKey];
                }
                if (currentGameTeam1PreviousTGameKey != Guid.Empty)
                {
                    game.Team1PreviousTGameKey = gameNewIds[currentGameTeam1PreviousTGameKey];
                }
                if (currentGameTeam2PreviousTGameKey != Guid.Empty)
                {
                    game.Team2PreviousTGameKey = gameNewIds[currentGameTeam2PreviousTGameKey];
                }
            }
        }

        private void LoadDataToTheBracket(Tournament tournament, List<Game> games, TournamentToTeamList tournamentTeams)
        {
            CurrentBracketData = new BracketDto.BracketData()
            {
                BracketKey = tournament.MasterTBracketKey,
                BracketType = BracketDto.BracketService.GetBracketType(tournament.BracketSize),
                ShowTeamRecords = tournament.OfficialTraditionalTournamentShowTeamRecords,
                Games = games.Select(g => new BracketDto.Game()
                {
                    Key = g.Key ?? Guid.Empty,
                    Team1TTeamKey = g.Team1TTeamKey,
                    Team2TTeamKey = g.Team2TTeamKey,
                    Team1PreviousTGameKey = g.Team1PreviousTGameKey,
                    Team2PreviousTGameKey = g.Team2PreviousTGameKey,
                    WinnerTTeamKey = g.WinnerTTeamKey,
                    Team1Score = g.Team1Score,
                    Team2Score = g.Team2Score,
                    RoundNumber = g.RoundNumber,
                    GameNumber = g.GameNumber,
                    DateTimeStart = g.DateTimeStart
                }).ToList(),
                Teams = tournamentTeams.Select(tt => new BracketDto.Team()
                {
                    Key = tt.TTeamKey,
                    Name = tt.TeamName,
                    ShortName = tt.TeamShortName,
                    Seed = tt.Seed,
                    OverallRecord = tt.OverallRecord,
                    ConferenceRecord = tt.ConferenceRecord
                }).ToList()
            };
        }

        #region Bracket data communication
        private List<Game> getGamesFromBracket(TraditionalEntry traditionalEntry)
        {
            var result = new List<Game>();
            if (CurrentBracketData != null)
            {
                foreach (var bracketGame in CurrentBracketData.Games)
                {
                    var game = transformGameFromBracket(bracketGame, traditionalEntry);
                    result.Add(game);
                }
            }
            else
            {
                result = new List<Game>();
            }

            result = result.OrderBy(x => x.RoundNumber).ToList();

            return result;
        }

        private List<BracketDto.Team> getTeamsFromBracket()
        {
            var result = new List<BracketDto.Team>();
            if (CurrentBracketData != null)
            {
                result = CurrentBracketData.Teams;
            }
            else
            {
                result = new List<BracketDto.Team>();
            }
            return result;
        }

        private Game transformGameFromBracket(BracketDto.Game game, TraditionalEntry traditionalEntry)
        {
            GameDTO gameDTO = new GameDTO();
            gameDTO.Key = game.Key;
            if (traditionalEntry.TBracketKey != Guid.Empty)
            {
                gameDTO.TBracketKey = traditionalEntry.TBracketKey;
            }
            gameDTO.Team1TTeamKey = game.Team1TTeamKey;
            gameDTO.Team2TTeamKey = game.Team2TTeamKey;
            gameDTO.Team1PreviousTGameKey = game.Team1PreviousTGameKey;
            gameDTO.Team2PreviousTGameKey = game.Team2PreviousTGameKey;
            gameDTO.WinnerTTeamKey = game.WinnerTTeamKey;
            gameDTO.Team1Score = game.Team1Score;
            gameDTO.Team2Score = game.Team2Score;
            gameDTO.RoundNumber = game.RoundNumber;
            gameDTO.GameNumber = game.GameNumber;
            gameDTO.DateTimeStart = game.DateTimeStart;

            var result = gameChildPortal.CreateChild(gameDTO);

            return result;
        }

        private void setGamesToBracket(List<Game> games)
        {

            CurrentBracketData!.Games.Clear();
            CurrentBracketData!.Games.AddRange(games.Select(g => new BracketDto.Game()
            {
                Key = g.Key ?? Guid.Empty,
                Team1TTeamKey = g.Team1TTeamKey,
                Team2TTeamKey = g.Team2TTeamKey,
                Team1PreviousTGameKey = g.Team1PreviousTGameKey,
                Team2PreviousTGameKey = g.Team2PreviousTGameKey,
                WinnerTTeamKey = g.WinnerTTeamKey,
                Team1Score = g.Team1Score,
                Team2Score = g.Team2Score,
                RoundNumber = g.RoundNumber,
                GameNumber = g.GameNumber,
                DateTimeStart = g.DateTimeStart
            }
            ));
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkedTournament"></param>
        /// /// <returns></returns>
        private bool EnabledForNewEntry()
        {
            return isSaveEntryActionAllowed ?? false;
        }

        string getCssUpdate(BracketDto.BracketData bracketData)
        {
            var result = string.Empty;
            switch (bracketData.BracketType)
            {
                case BracketDto.BracketTypeEnum.Teams64:
                case BracketDto.BracketTypeEnum.Teams128:
                    result = "tournamentbracket-bracket-scrollable-64";
                    break;
                default:
                    result = "tournamentbracket-bracket-scrollable-down-lg";
                    break;
            }
            return result;
        }
    }
}