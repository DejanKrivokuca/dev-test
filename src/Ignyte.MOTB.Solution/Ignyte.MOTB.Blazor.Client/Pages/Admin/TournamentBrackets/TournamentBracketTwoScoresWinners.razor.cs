using Csla.Blazor;
using Ignyte.MOTB.BusinessLayer.Brackets;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Microsoft.AspNetCore.Components;
using BracketDto = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets;

public partial class TournamentBracketTwoScoresWinners : CustomComponentBase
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

    private bool IsInteractive { get; set; }
    private string _renderMode = "unknown";

    private BracketData? CurrentBracketData { get; set; }
    private Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components.Bracket _bracketReference = new Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components.Bracket();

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

            await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(_tournament.MasterTBracketKey));
            var tournamentTeams = await tournamentToTeamListPortal.FetchAsync(Key);

            CurrentBracketData = new BracketData
            {
                BracketKey = _tournament.MasterTBracketKey,
                BracketType = BracketService.GetBracketType(_tournament.BracketSize),
                Games = gameListVM.Model.Select(g => new BracketDto.Game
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
                Teams = tournamentTeams.Select(tt => new Team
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
    }

    private int GetBracketSize()
    {
        return _tournament?.BracketSize ?? 0;
    }

    private void GoToTournament()
    {
        if (Key == Guid.Empty) return;
        NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackettwo/create/{Key}");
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

            await UpdateGamesInDB(dict, CurrentBracketData);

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
    private async Task UpdateGamesInDB(Dictionary<(int RoundNumber, int GameNumber), Guid?> dict, BracketData currentBracketData)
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
                gameVM.Model.Team1Score = gameBracketData.Team1Score;
                gameVM.Model.Team2Score = gameBracketData.Team2Score;
                gameVM.Model.WinnerTTeamKey = gameBracketData.WinnerTTeamKey;
                gameVM.Model.DateTimeStart = DateTime.Now;

                await gameVM.SaveAsync();
            }
        }
    }
}