using Microsoft.AspNetCore.Components;

using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;

using BracketDto = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents;
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets
{
    public partial class TournamentBracket : CustomComponentBase
    {
        [Inject]
        protected Csla.IDataPortal<GameList> gameListPortal { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<Tournament> tournamentPortal { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<TournamentToTeamList> tournamentToTeamListPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<GameList> gameListVM { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<BusinessLayer.Games.Game> gamePortal { get; set; } = default!;
        [Inject]
        protected Csla.Blazor.ViewModel<BusinessLayer.Games.Game> gameVM { get; set; } = default!;


        [Parameter]
        public Guid? Key { get; set; }

        BracketDto.BracketData? CurrentBracketData;

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var tournament = await tournamentPortal.FetchAsync(Key);

            var filler = new BracketGameDBFiller(gameListPortal, gameListVM, gamePortal, gameVM);
            await filler.CheckAndAddNonexistentGamesInDb(tournament.MasterTBracketKey, BracketService.GetBracketType(tournament.BracketSize));

            var games = (await gameListPortal.FetchAsync(tournament.MasterTBracketKey)).ToList();
            var tournamentTeams = (await tournamentToTeamListPortal.FetchAsync(Key));

            CurrentBracketData = new BracketDto.BracketData()
            {
                BracketKey = tournament.MasterTBracketKey,
                BracketType = BracketService.GetBracketType(tournament.BracketSize),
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
