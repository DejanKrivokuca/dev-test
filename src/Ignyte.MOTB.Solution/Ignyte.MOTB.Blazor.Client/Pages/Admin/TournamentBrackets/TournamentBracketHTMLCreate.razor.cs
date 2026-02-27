using Csla.Blazor;

using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Brackets;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Games.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using iSolutions.TournamentBracket.SharedClasses;

using Microsoft.AspNetCore.Components;

using Newtonsoft.Json;
using BracketData = iSolutions.TournamentBracket.SharedClasses.BracketData;
using Constants = Ignyte.MOTB.RazorComponents.SharedClasses.Constants;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets;

public partial class TournamentBracketHTMLCreate : CustomComponentBase
{
    [Inject] protected Csla.IDataPortal<GameList> gameListPortal { get; set; } = default!;
    [Inject] protected ViewModel<GameList> gameListVM { get; set; } = default!;
    [Inject] protected Csla.IDataPortal<Tournament> tournamentPortal { get; set; } = default!;
    [Inject] protected Csla.IDataPortal<TournamentToTeamList> tournamentToTeamListPortal { get; set; } = default!;
    [Inject] protected Csla.IDataPortal<BusinessLayer.Games.Game> gamePortal { get; set; } = default!;
    [Inject] protected ViewModel<BusinessLayer.Games.Game> gameVM { get; set; } = default!;
    [Inject] protected Csla.IDataPortal<Bracket> bracketPortal { get; set; } = default!;
    [Inject] protected ViewModel<Bracket> bracketViewModel { get; set; } = default!;

    [Parameter] public Guid? Key { get; set; }

    private Tournament? _tournament;

    private bool _bracketSizeNotValid = true;
    private bool IsInteractive { get; set; }
    private string _renderMode = "unknown";

    private BracketData? CurrentBracketData { get; set; }
    private iSolutions.TournamentBracket.Components.Bracket _bracketReference = new iSolutions.TournamentBracket.Components.Bracket();

    protected override async Task OnInitializedAsync()
    {
        // Every page _must_ initialize the state manager
        await StateManagerInstance.InitializeAsync();

        var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
        _renderMode = localRenderMode.ToString();

        if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
        {
            IsInteractive = true;

            _tournament = await tournamentPortal.FetchAsync(Key);
            _bracketSizeNotValid = !IsPowerOfTwo(_tournament.BracketSize);
            if (_bracketSizeNotValid) TNS.ShowError("Bracket size must be a power of two (e.g., 2, 4, 8, 16, 32, etc.).");
            await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(_tournament.MasterTBracketKey));
            var tournamentTeams = await tournamentToTeamListPortal.FetchAsync(Key);

            CurrentBracketData = new BracketData()
            {
                BracketKey = _tournament.MasterTBracketKey,
                BracketType = BracketSizeToType.GetBracketType(_tournament.BracketSize),
                ShowTeamRecords = _tournament.OfficialTraditionalTournamentShowTeamRecords,
                Games = gameListVM.Model.Select(g => new iSolutions.TournamentBracket.Models.Game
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
                Teams = tournamentTeams.Select(tt => new iSolutions.TournamentBracket.Models.Team
                {
                    Key = tt.TTeamKey,
                    Name = tt.TeamName,
                    ShortName = tt.TeamShortName,
                    Seed = tt.Seed,
                    OverallRecord = tt.OverallRecord,
                    ConferenceRecord = tt.ConferenceRecord,
                    Icon = UrlService.GetTeamLogoUrl(tt.TeamIcon)
                }).ToList()
            };
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private int GetBracketSize()
    {
        return _tournament?.BracketSize ?? 0;
    }

    private bool IsPowerOfTwo(int? number)
    {
        if (number == null) return false;
        return number.Value > 0 && ((number.Value & (number.Value - 1)) == 0);
    }

    /// <summary>
    /// 
    /// </summary>
    private void GoToTournament()
    {
        if (Key == Guid.Empty) return;
        NavigationManagerInstance.NavigateTo($"/administrator/edittournament/{Key}");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private async Task SaveBracket()
    {
        // ValueTuple
        var dict = new Dictionary<(int RoundNumber, int GameNumber), Guid?>();
        if (CurrentBracketData == null)
        {
            TNS.ShowError("Bracket data is null. Please ensure the bracket is properly initialized.");
            return;
        }

        if (_tournament != null)
        {
            await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(CurrentBracketData.BracketKey));
            foreach (var game in gameListVM.Model)
            {
                dict[(game.RoundNumber, game.GameNumber)] = game.Key;
            }
            var noGames = gameListVM.Model is { Count: 0 };

            await InsertUpdateGamesInDB(dict, CurrentBracketData);

            if (noGames)
            {
                await ConnectGamesParentChild(dict, CurrentBracketData);
            }

            TNS.ShowSuccess($"Bracket is saved.");
        }
        else
        {
            TNS.ShowError("Tournament data not found.");
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dict"></param>
    /// <param name="currentBracketData"></param>
    /// <returns></returns>
    private async Task ConnectGamesParentChild(Dictionary<(int RoundNumber, int GameNumber), Guid?> dict, iSolutions.TournamentBracket.SharedClasses.BracketData currentBracketData)
    {
        var sortedCollection = dict.OrderByDescending(x => x.Key.RoundNumber).ThenBy(y => y.Key.GameNumber);

        foreach (var (key, gameKey) in sortedCollection)
        {
            if (gameKey == null) continue;
            await gameVM.RefreshAsync(() => gamePortal.FetchAsync(gameKey.Value));

            if (gameVM.Model.Team1PreviousTGameKey != null && gameVM.Model.Team2PreviousTGameKey != null) continue;

            var team1PreviousTGameKey = key.RoundNumber > 1 ? dict[(key.RoundNumber - 1, key.GameNumber * 2 - 1)] : null;
            var team2PreviousTGameKey = key.RoundNumber > 1 ? dict[(key.RoundNumber - 1, key.GameNumber * 2)] : null;

            gameVM.Model.Team1PreviousTGameKey = team1PreviousTGameKey;
            gameVM.Model.Team2PreviousTGameKey = team2PreviousTGameKey;
            await gameVM.SaveAsync();

            var game = currentBracketData.Games.FirstOrDefault(g => g.Key == gameKey);

            if (game == null) continue;

            game.Team1PreviousTGameKey = team1PreviousTGameKey;
            game.Team2PreviousTGameKey = team2PreviousTGameKey;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dict"></param>
    /// <param name="currentBracketData"></param>
    /// <returns></returns>
    private async Task InsertUpdateGamesInDB(Dictionary<(int RoundNumber, int GameNumber), Guid?> dict, iSolutions.TournamentBracket.SharedClasses.BracketData currentBracketData)
    {
        foreach (var gameBracketData in currentBracketData.Games)
        {
            var existingGame = gameListVM.Model?.FirstOrDefault(game =>
                game.TBracketKey == currentBracketData.BracketKey &&
                game.GameNumber == gameBracketData.GameNumber &&
                game.RoundNumber == gameBracketData.RoundNumber);

            if (existingGame != null)
            {
                await gameVM.RefreshAsync(() => gamePortal.FetchAsync(existingGame.Key));

                gameVM.Model.Team1TTeamKey = gameBracketData.Team1TTeamKey;
                gameVM.Model.Team2TTeamKey = gameBracketData.Team2TTeamKey;
                gameVM.Model.Team1PreviousTGameKey = gameBracketData.Team1PreviousTGameKey;
                gameVM.Model.Team2PreviousTGameKey = gameBracketData.Team2PreviousTGameKey;
                gameVM.Model.WinnerTTeamKey = gameBracketData.WinnerTTeamKey;
                gameVM.Model.Team1Score = gameBracketData.Team1Score;
                gameVM.Model.Team2Score = gameBracketData.Team2Score;
                gameVM.Model.DateTimeStart = DateTime.Now;

                await gameVM.SaveAsync();
            }
            else
            {
                await gameVM.RefreshAsync(() => gamePortal.CreateAsync());
                gameVM.Model.TBracketKey = currentBracketData.BracketKey;
                gameVM.Model.RoundNumber = gameBracketData.RoundNumber;
                gameVM.Model.GameNumber = gameBracketData.GameNumber;
                gameVM.Model.Team1TTeamKey = gameBracketData.Team1TTeamKey;
                gameVM.Model.Team2TTeamKey = gameBracketData.Team2TTeamKey;
                gameVM.Model.DateTimeStart = DateTime.Now;

                await gameVM.SaveAsync();

                var countryListQueryPageObject = new GameListQueryPageObject()
                {
                    Skip = 0,
                    Take = int.MaxValue,
                    MasterBracketKeySearchTerm = currentBracketData.BracketKey,
                    RoundNumberSearchTerm = gameBracketData.RoundNumber,
                    GameNumberSearchTerm = gameBracketData.GameNumber
                };

                var jsonData = JsonConvert.SerializeObject(countryListQueryPageObject);
                await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(jsonData, ""));

                if (gameListVM.Model != null)
                {
                    dict[(gameBracketData.RoundNumber, gameBracketData.GameNumber)] = gameListVM.Model[0].Key;
                }
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="bracketMode"></param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    private void GoToTournamentBracketHTML(Guid? key, BracketMode bracketMode)
    {
        if (key == null) return;

        switch (bracketMode)
        {
            case BracketMode.Create:
                NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/create/{key}");
                break;
            case BracketMode.Edit:
                NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/edit/{key}");
                break;
            case BracketMode.View:
                NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/view/{key}");
                break;
            case BracketMode.ScoresWinners:
                NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/scoreswinners/{key}");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(bracketMode), bracketMode, null);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    private void GoToPickWinners()
    {
        if (Key == Guid.Empty) return;
        NavigationManagerInstance.NavigateTo($"/administrator/tournamentbracket/winnerselection/{Key}");
    }
}