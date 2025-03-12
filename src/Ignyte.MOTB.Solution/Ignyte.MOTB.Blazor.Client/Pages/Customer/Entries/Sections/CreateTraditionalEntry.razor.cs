using Csla.Blazor;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.Games;
using Microsoft.AspNetCore.Components.Web;
using Ignyte.MOTB.BusinessLayer.FantasyEntries;
using Ignyte.MOTB.BusinessLayer.TraditionalEntries;
using Microsoft.JSInterop;
using Telerik.SvgIcons;
using Ignyte.MOTB.BusinessLayer.OfficialTournamentToGameType;
using Ignyte.TournamentBracket.Blazor;
using Ignyte.MOTB.BusinessLayer.Service;


namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections
{
    public partial class CreateTraditionalEntry : CustomComponentBase
    {
        [Inject]
        protected Csla.Blazor.ViewModel<Game> gameViewModel { get; set; } = default!;
        [Inject]
        protected Csla.IDataPortal<Game> gamePortal { get; set; } = default!;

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

        private PageOperation _currentOperation = PageOperation.Edit;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private Tournament? CurrentTournament { get; set; }
        private List<Game> tournamentGames = new List<Game>();
        BracketWinnerSelection? bracketWinnerSelection;


        private List<TraditionalEntry> traditionalEntries = new List<TraditionalEntry>();
        private bool IsModalLoading;
        private Guid _userId;
        private bool? isCreateActionAllowed { get; set; }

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

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    if (localRenderMode is RenderModes.ServerInteractive)
                    {
                        StateHasChanged();
                    }
                }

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
                        var newGames = bracketWinnerSelection?.GetBracketGames() ?? new List<Game>();
                        traditionalEntryViewModel.Model.GameList.AddRange(newGames);
                        await traditionalEntryViewModel.SaveAsync();
                        traditionalEntryKey = traditionalEntryViewModel.Model.Key;
                        break;
                    case PageOperation.Edit:
                        traditionalEntryViewModel.Model.LastUpdatedBy = await GetUserName();
                        var oldGames = bracketWinnerSelection?.GetBracketGames() ?? new List<Game>();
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

        public void PickForMe()
        {
            var currentGames = bracketWinnerSelection?.GetBracketGames() ?? new List<Game>();
            currentGames.OrderBy(g => g.RoundNumber);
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

            bracketWinnerSelection?.ReloadGames(currentGames);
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

            var currentGames = bracketWinnerSelection?.GetBracketGames() ?? new List<Game>();
            currentGames.OrderBy(g => g.RoundNumber);

            foreach (var game in currentGames)
            {
                var gameToLoad = gamesToLoad.FirstOrDefault(g =>
                    g.RoundNumber == game.RoundNumber && g.GameNumber == game.GameNumber);

                game.Team1TTeamKey = gameToLoad?.Team1TTeamKey;
                game.Team2TTeamKey = gameToLoad?.Team2TTeamKey;
                game.WinnerTTeamKey = gameToLoad?.WinnerTTeamKey;
            }

            bracketWinnerSelection?.ReloadGames(currentGames);

            TNS.ShowInfo("Existing Traditional Entry loaded");
        }
        #endregion

        #region Bracket setup
        private Guid GetBracketKey()
        {
            Guid bracketKey = Guid.Empty;
            switch (_currentOperation)
            {
                case PageOperation.Add:
                    bracketKey = Guid.Empty;
                    break;
                case PageOperation.Edit:
                    bracketKey = traditionalEntryViewModel.Model.TBracketKey;
                    break;
                default:
                    break;
            }

            return bracketKey;
        }

        private int GetBracketSize()
        {
            return CurrentTournament?.BracketSize ?? 0;
        }

        private List<Game> GetBracketInitialGames()
        {
            return tournamentGames;
        }


        #endregion

        private async Task DataLoadForAddOperation(Guid? groupToTournamentKey)
        {
            var groupToTournament = await groupToTournamentPortal.FetchAsync(groupToTournamentKey);
            var gameTypeKey = groupToTournament.TGameTypeKey;
            var tournamentKey = groupToTournament.TTournamentKey;
            CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);

            var officialTournamentToGameType = await officialTournamentToGameTypePortal.FetchAsync(gameTypeKey, tournamentKey);
            officialTournamentToGameTypeKey = officialTournamentToGameType.Key;

            var games = (await gameListPortal.FetchAsync(CurrentTournament.MasterTBracketKey)).ToList();
            BrockeConnectionWithOldBracketAndGames(games);
            if (games != null)
            {
                tournamentGames.AddRange(games);
            }

            // Validate if create acttion is allowed            
            var ea = await entryActionPortal.CreateAsync();
            ea.TIdentityUserId = await GetUserId();
            ea.TGroupToTournamentKey = groupToTournament.Key ?? Guid.Empty;
            ea.TOfficialTournamentToGameTypeKey = officialTournamentToGameType.Key ?? Guid.Empty;
            ea.ActionName = ActionService.Customer.TraditionalEntry.CreateAction;
            var traditionalEntryAction = await entryActionPortal.FetchAsync(ea);
            this.isCreateActionAllowed = traditionalEntryAction.IsAllowed;
        }

        private async Task DataLoadForEditOperation(TraditionalEntry traditionalEntry)
        {
            if (traditionalEntry != null)
            {
                var groupToTournament =
                    await groupToTournamentPortal.FetchAsync(traditionalEntry.TGroupToTournamentKey);
                var tournamentKey = groupToTournament.TTournamentKey;
                CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);
                officialTournamentToGameTypeKey = traditionalEntry.TOfficialTournamentToGameTypeKey;

                var games = (await gameListPortal.FetchAsync(traditionalEntry.TBracketKey)).ToList();
                if (games != null)
                {
                    tournamentGames.AddRange(games);
                }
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkedTournament"></param>
        /// /// <returns></returns>
        private bool EnabledForNewEntry(Tournament? checkedTournament, bool? isAllowed)
        {
            return (checkedTournament is { IsStarted: false, IsFinished: false }) && (isAllowed ?? false);
        }
    }
}
