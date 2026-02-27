using Csla.Blazor;

using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Brackets;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using iSolutions.TournamentBracket.SharedClasses;
using Microsoft.AspNetCore.Components;
using Constants = Ignyte.MOTB.RazorComponents.SharedClasses.Constants;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets;

public partial class TournamentBracketHTMLView : CustomComponentBase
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

            await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(_tournament.MasterTBracketKey));
            var tournamentTeams = await tournamentToTeamListPortal.FetchAsync(Key);

            CurrentBracketData = new BracketData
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

    private int GetBracketSize()
    {
        return _tournament?.BracketSize ?? 0;
    }

    private void GoToTournament()
    {
        if (Key == Guid.Empty) return;
        NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/create/{Key}");
    }
}