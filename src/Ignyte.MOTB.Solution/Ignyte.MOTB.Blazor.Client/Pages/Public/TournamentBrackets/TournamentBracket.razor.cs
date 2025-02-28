using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.VersionTwo;
using Microsoft.AspNetCore.Components;
using VersionTwo = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.VersionTwo;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.TournamentBrackets
{

    public partial class TournamentBracket : CustomComponentBase
    {
        [Inject]
        protected Csla.IDataPortal<GameList> gameListPortal { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<Tournament> tournamentPortal { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<TournamentToTeamList> tournamentToTeamListPortal { get; set; } = default!;

        [Parameter]
        public Guid? Key { get; set; }

        VersionTwo.BracketData? CurrentBracketData;

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            await base.OnInitializedAsync();

            await vm.RefreshAsync(() => groupJoinOfficialPortal.FetchAsync(Key));

            var tournament = await tournamentPortal.FetchAsync(Key);
            var games = (await gameListPortal.FetchAsync(tournament.MasterTBracketKey)).ToList();
            var tournamentTeams = (await tournamentToTeamListPortal.FetchAsync(Key));

            CurrentBracketData = new VersionTwo.BracketData()
            {
                BracketKey = tournament.MasterTBracketKey,
                BracketSize = tournament.BracketSize,
                Games = games.Select(g => new VersionTwo.Game()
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
                Teams = tournamentTeams.Select(tt => new VersionTwo.Team()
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

        string getCssUpdate(BracketData bracketData)
        {
            var result = string.Empty;
            switch (bracketData.BracketSize)
            {
                case 64:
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
