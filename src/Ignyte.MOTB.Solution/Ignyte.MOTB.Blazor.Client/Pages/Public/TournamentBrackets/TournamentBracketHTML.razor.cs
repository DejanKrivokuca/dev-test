using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.RazorComponents;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

using iSolSharedClasses = iSolutions.TournamentBracket.SharedClasses;
using iSolModels = iSolutions.TournamentBracket.Models;

using Microsoft.AspNetCore.Components;
using Game = Ignyte.MOTB.BusinessLayer.Games.Game;
using Constants = Ignyte.MOTB.RazorComponents.SharedClasses.Constants;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.TournamentBrackets
{

    public partial class TournamentBracketHTML : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }
        
        [Inject]
        protected Csla.IDataPortal<GameList> gameListPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<GameList> gameListVM { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<Game> gamePortal { get; set; } = default!;
        [Inject]
        protected Csla.Blazor.ViewModel<Game> gameVM { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<TournamentToTeamList> tournamentToTeamListPortal { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<Tournament> tournamentPortal { get; set; } = default!;

        iSolSharedClasses.BracketData? CurrentBracketData;

        private Tournament? _tournament;


        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private bool _isPlayNowModalVisible;

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();
            await base.OnInitializedAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                await vm.RefreshAsync(() => groupJoinOfficialPortal.FetchAsync(Key));

                _tournament = await tournamentPortal.FetchAsync(Key);

                var filler = new BracketGameDBFiller(gameListPortal, gameListVM, gamePortal, gameVM);
                await filler.CheckAndAddNonexistentGamesInDb(_tournament.MasterTBracketKey, BracketService.GetBracketType(_tournament.BracketSize));

                var games = (await gameListPortal.FetchAsync(_tournament.MasterTBracketKey)).ToList();
                var tournamentTeams = (await tournamentToTeamListPortal.FetchAsync(Key));

                CurrentBracketData = new iSolSharedClasses.BracketData()
                {
                    BracketKey = _tournament.MasterTBracketKey,
                    BracketType = iSolSharedClasses.BracketSizeToType.GetBracketType(_tournament.BracketSize),
                    ShowTeamRecords = _tournament.OfficialTraditionalTournamentShowTeamRecords,
                    Games = games.Select(g => new iSolModels.Game()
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
                        ShowScores = g.WinnerTTeamKey != null
                    }).ToList(),
                    Teams = tournamentTeams.Select(tt => new iSolModels.Team()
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

        string GetCssUpdate(iSolSharedClasses.BracketData bracketData)
        {
            var result = string.Empty;
            switch (bracketData.BracketType)
            {
                case iSolSharedClasses.BracketTypeEnum.Teams64:
                case iSolSharedClasses.BracketTypeEnum.Teams128:
                    result = "tournamentbracket-bracket-scrollable-64";
                    break;
                default:
                    result = "tournamentbracket-bracket-scrollable-down-lg";
                    break;
            }
            return result;
        }

        private int GetBracketSize()
        {
            return _tournament?.BracketSize ?? 0;
        }

        private void OpenPlayNowModal()
        {
            _isPlayNowModalVisible = true;
        }
    }
}
