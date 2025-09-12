using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.Blazor.Client.Services;

using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.BusinessLayer.Brackets;

using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracket.Boxes;

using BracketDto = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Csla.Blazor;
using Ignyte.MOTB.RazorComponents;
using Ignyte.MOTB.RazorComponents.RenderModeElements;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets
{
    public partial class TournamentBracketWinnerSelection : CustomComponentBase
    {
        [Inject]
        protected Csla.IDataPortal<Tournament> tournamentPortal { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<GameList> gameListPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<GameList> gameListVM { get; set; } = default!;
        [Inject]
        protected Csla.IDataPortal<BusinessLayer.Games.Game> gamePortal { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<TournamentToTeamList> tournamentToTeamListPortal { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<Bracket> bracketPortal { get; set; } = default!;
        [Inject]
        protected ViewModel<Bracket> bracketViewModel { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<BusinessLayer.Games.Game> gameVM { get; set; } = default!;


        [Parameter]
        public Guid? Key { get; set; }

        BracketData? CurrentBracketData;

        TeamBoxInputSettings teamBoxInputSettings { get; set; } = new TeamBoxInputSettings()
        {
            OnTeamBoxClickBehavior = TeamBoxInputSettings.OnTeamBoxClickBehaviorEnum.AutomaticWinnerControl,
            IsScoreChangeble = true,
            IsSeedChangeble = false
        };

        string tournamentName = string.Empty;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                var tournament = await tournamentPortal.FetchAsync(Key);

                var filler = new BracketGameDBFiller(gameListPortal, gameListVM, gamePortal, gameVM);
                await filler.CheckAndAddNonexistentGamesInDb(tournament.MasterTBracketKey, BracketService.GetBracketType(tournament.BracketSize));

                await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(tournament.MasterTBracketKey));
                var tournamentTeams = (await tournamentToTeamListPortal.FetchAsync(Key));

                tournamentName = tournament.Name;

                CurrentBracketData = new BracketDto.BracketData()
                {
                    BracketKey = tournament.MasterTBracketKey,
                    BracketType = BracketService.GetBracketType(tournament.BracketSize),
                    Games = gameListVM.Model.Select(g => new BracketDto.Game()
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
                        ConferenceRecord = tt.ConferenceRecord,
                        Icon = tt.TeamIcon ?? Constants.TeamLogos.Default
                    }).ToList()
                };
            }
        }


        async Task SaveBracket()
        {
            if (CurrentBracketData != null)
            {
                foreach (var dtoGame in CurrentBracketData.Games)
                {
                    BusinessLayer.Games.Game blGame = gameListVM.Model.First(g => g.Key == dtoGame.Key);

                    blGame.Team1TTeamKey = dtoGame.Team1TTeamKey;
                    blGame.Team2TTeamKey = dtoGame.Team2TTeamKey;
                    blGame.Team1PreviousTGameKey = dtoGame.Team1PreviousTGameKey;
                    blGame.Team2PreviousTGameKey = dtoGame.Team2PreviousTGameKey;
                    blGame.WinnerTTeamKey = dtoGame.WinnerTTeamKey;
                    blGame.Team1Score = dtoGame.Team1Score;
                    blGame.Team2Score = dtoGame.Team2Score;
                    blGame.RoundNumber = dtoGame.RoundNumber;
                    blGame.GameNumber = dtoGame.GameNumber;
                }

                await gameListVM.SaveAsync();

                // Update master bracket
                Tournament tournament = await tournamentPortal.FetchAsync(Key);
                var bracketKey = tournament.MasterTBracketKey;
                await bracketViewModel.RefreshAsync(() => bracketPortal.FetchAsync(bracketKey));
                await bracketViewModel.SaveAsync();

                if (bracketViewModel.Exception == null)
                {
                    TNS.ShowSuccess("Winners are saved");
                }
                else
                {
                    TNS.ShowError("Master bracket calculate points failed");
                }
            }
            else
            {
                throw new NullReferenceException("Impossible to save. CurrentBracketData is 'null'");
            }

        }

        private void GoToInitialBracketPosition()
        {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/tournamentbracket/teamselection/{Key}");
        }

        private void GoToTournament()
        {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/edittournament/{Key}");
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
