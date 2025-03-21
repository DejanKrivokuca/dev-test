using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.Games;
using Microsoft.AspNetCore.Components.Web;
using Ignyte.MOTB.BusinessLayer.TraditionalEntries;
using Ignyte.TournamentBracket.Blazor;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.RazorComponents.TournamentBracket.Components;
using BracketDto = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.RazorComponents.TournamentBracket;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections
{
    public partial class CreateTraditionalEntry : CustomComponentBase
    {

        [Inject]
        protected TournamentBracketService tournamentBracketService { get; set; } = default!;

        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public Guid? groupToTournamentId { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        public Guid? officialTournamentToGameTypeKey { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }
        private TelerikPopup? PopupRef { get; set; }


        private PageOperation _currentOperation = PageOperation.Edit;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private Tournament? CurrentTournament { get; set; }
        private List<Game> tournamentGames = new List<Game>();

        private List<TraditionalEntry> traditionalEntries = new List<TraditionalEntry>();
        private bool IsModalLoading;
        private Guid _userId;
        private bool? isCreateActionAllowed { get; set; }

        public bool? IsEntryOwner { get; set; } = true;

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
                if (Key is null)
                {
                    // Create new traditional entry
                    _currentOperation = PageOperation.Add;
                    await traditionalEntryViewModel.RefreshAsync(() => traditionalEntryPortal.CreateAsync());
                    if (groupToTournamentId != null)
                    {
                        await DataLoadForAddOperation(groupToTournamentId);
                        if (!(isCreateActionAllowed ?? false) && (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive))
                        {
                            TNS.ShowError("Maximum number of entries is already created");
                        }
                    }
                }
                else
                {
                    // Update existing traditional entry
                    _currentOperation = PageOperation.Edit;
                    await traditionalEntryViewModel.RefreshAsync(() => traditionalEntryPortal.FetchAsync(Key));
                    await DataLoadForEditOperation(traditionalEntryViewModel.Model);
                    isCreateActionAllowed = true;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await tournamentBracketService.EnsureJsLoadedAsync();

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
                        traditionalEntryViewModel.Model.CreatedBy = await GetUserName();
                        var newGames = getGamesFromBracket(traditionalEntryViewModel.Model);
                        traditionalEntryViewModel.Model.GameList.AddRange(newGames);
                        await traditionalEntryViewModel.SaveAsync();
                        traditionalEntryKey = traditionalEntryViewModel.Model.Key;
                        break;
                    case PageOperation.Edit:
                        traditionalEntryViewModel.Model.LastUpdatedBy = await GetUserName();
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



        public void PickForMe(int weightFactor)
        {
            Console.WriteLine($"Received value: {weightFactor}");
            PopupRef?.Hide();
            //var currentGames = getGamesFromBracket(traditionalEntryViewModel.Model);
            //currentGames.OrderBy(g => g.RoundNumber);
            //var lastRound = currentGames.Select(g => g.RoundNumber).Max();
            //var allWinnersAreSelected = currentGames.All(g => g.WinnerTTeamKey != null);
            //foreach (var game in currentGames)
            //{
            //    // Add winners only for not selected games
            //    // If all winners are selected, select all winners again
            //    if (allWinnersAreSelected || game.WinnerTTeamKey == null)
            //    {
            //        // Chose winner
            //        Random r = new Random();
            //        int rInt = r.Next(1, 3); // random int 1 or 2
            //        var randomGameTeamWinnerKey = rInt == 1 ? game.Team1TTeamKey : game.Team2TTeamKey;
            //        game.WinnerTTeamKey = randomGameTeamWinnerKey;
            //        // Set winner as next round team
            //        var nextRoundTeam1TGame = currentGames.FirstOrDefault(g => g.Team1PreviousTGameKey.Equals(game.Key));
            //        var nextRoundTeam2TGame = currentGames.FirstOrDefault(g => g.Team2PreviousTGameKey.Equals(game.Key));
            //        if (nextRoundTeam1TGame != null && nextRoundTeam2TGame == null)
            //        {
            //            nextRoundTeam1TGame.Team1TTeamKey = randomGameTeamWinnerKey;
            //        }
            //        else if (nextRoundTeam1TGame == null && nextRoundTeam2TGame != null)
            //        {
            //            nextRoundTeam2TGame.Team2TTeamKey = randomGameTeamWinnerKey;
            //        }
            //        else if (nextRoundTeam1TGame == null && nextRoundTeam2TGame == null && game.RoundNumber == lastRound)
            //        {
            //            // no next games for last round
            //        }
            //        else
            //        {
            //            Logger.LogError("Games are not properly setup, game (round,number ) =({RoundNumber}, {GameNumber})", game.RoundNumber, game.GameNumber);
            //            TNS.ShowError($"Games are not properly setup, game (round,number ) =({game.RoundNumber},{game.GameNumber})");
            //        }
            //    }
            //}

            //setGamesToBracket(currentGames);
            //tournamentBracket.Refresh();
        }

        private async Task TraditionalEntryViewModel_Saved()
        {
            switch (_currentOperation)
            {
                case PageOperation.Add:
                    NavigationManagerInstance
                   .NavigateTo(
                       NavigationManagerInstance
                           .GetUriWithQueryParameters($"/customer/traditionalEntry/{traditionalEntryViewModel.Model.Key}",
                               new Dictionary<string, object?>
                               {
                                   ["successSave"] = true
                               }));
                    break;
                case PageOperation.Edit:
                    await traditionalEntryViewModel.RefreshAsync(() => traditionalEntryPortal.FetchAsync(traditionalEntryViewModel.Model.Key));
                    TNS.ShowSuccess("Traditional entry is saved.");
                    StateHasChanged();
                    break;
                default:
                    break;
            }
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
            traditionalEntries = (await traditionalEntryListPortal.FetchAsync(_userId, officialTournamentToGameTypeKey)).OrderBy(entry => entry.Name).ToList();
            IsModalLoading = false;
            await InvokeAsync(() => StateHasChanged());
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
            CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);

            var officialTournamentToGameType = await officialTournamentToGameTypePortal.FetchAsync(gameTypeKey, tournamentKey);
            officialTournamentToGameTypeKey = officialTournamentToGameType.Key;

            // Get Games
            var games = (await gameListPortal.FetchAsync(CurrentTournament.MasterTBracketKey)).ToList();
            BrockeConnectionWithOldBracketAndGames(games);
            if (games != null)
            {
                tournamentGames.AddRange(games);
            }
            // Get Teams
            var tournamentTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey));
            LoadDataTotheBracket(CurrentTournament, tournamentGames, tournamentTeams);

            // Validate if create acttion is allowed            
            var ea = await entryActionPortal.CreateAsync();
            ea.TIdentityUserId = await GetUserId();
            ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
            ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameType.Key ?? Guid.Empty;
            ea.ActionName = ActionService.Customer.TraditionalEntry.CreateAction;
            var traditionalEntryAction = await entryActionPortal.FetchAsync(ea);
            this.isCreateActionAllowed = traditionalEntryAction.IsAllowed;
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
                CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);
                officialTournamentToGameTypeKey = traditionalEntry.TOfficialTournamentToGameTypeKey;

                // Get Games
                var games = (await gameListPortal.FetchAsync(traditionalEntry.TBracketKey)).ToList();
                if (games != null)
                {
                    tournamentGames.AddRange(games);
                }

                // Get Teams
                var tournamentTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey));
                LoadDataTotheBracket(CurrentTournament, tournamentGames, tournamentTeams);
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

        private void LoadDataTotheBracket(Tournament tournament, List<Game> games, TournamentToTeamList tournamentTeams)
        {
            CurrentBracketData = new BracketDto.BracketData()
            {
                BracketKey = tournament.MasterTBracketKey,
                BracketType = BracketDto.BracketService.GetBracketType(tournament.BracketSize),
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
                    GameNumber = g.GameNumber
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
                GameNumber = g.GameNumber
            }
            ));
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkedTournament"></param>
        /// /// <returns></returns>
        private bool EnabledForNewEntry(Tournament? checkedTournament, bool? isAllowed)
        {
            return (checkedTournament is { IsStarted: false, IsFinished: false }) && (isAllowed ?? false);
        }

        string getCssUpdate(BracketDto.BracketData bracketData)
        {
            var result = string.Empty;
            switch (bracketData.BracketType)
            {
                case BracketDto.BracketTypeEnum.Teams64:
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
