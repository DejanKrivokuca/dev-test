using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.BusinessLayer.Brackets;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracket.Boxes;
using BracketDto = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Csla.Blazor;
using Ignyte.MOTB.RazorComponents;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets
{
    public partial class TournamentBracketTeamSelection : CustomComponentBase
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
        protected Csla.Blazor.ViewModel<BusinessLayer.Games.Game> gameVM { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<TournamentToTeamList> tournamentToTeamListPortal { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<Bracket> bracketPortal { get; set; } = default!;
        [Inject]
        protected ViewModel<Bracket> bracketViewModel { get; set; } = default!;

        [Parameter]
        public Guid? Key { get; set; }

        BracketData? CurrentBracketData;

        TeamBoxInputSettings teamBoxInputSettings { get; set; } = new TeamBoxInputSettings()
        {
            OnTeamBoxClickBehavior = TeamBoxInputSettings.OnTeamBoxClickBehaviorEnum.OpenDropDownListForWinnerChose,
            IsScoreChangeble = false,
            IsSeedChangeble = false
        };

        string tournamentName = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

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
                    Icon = UrlService.GetTeamLogoUrl(tt.TeamIcon)
                }).ToList()
            };
        }

        async Task SaveBracket()
        {
            if (CurrentBracketData != null)
            {
                if (IsAllTeamBoxFill())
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
                        TNS.ShowSuccess($"Initial position of teams is saved.");
                    }
                    else
                    {
                        TNS.ShowError($"Unable to save.");

                    }
                }
                else
                {
                    TNS.ShowError($"Unable to save. Please do not leave missing team cells.");

                }
            }
            else
            {
                throw new NullReferenceException("Impossible to save. CurrentBracketData is 'null'");
            }

        }

        private void GoToPickWinners()
        {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/tournamentbracket/winnerselection/{Key}");
        }

        private void GoToTournament()
        {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/edittournament/{Key}");
        }

        bool IsAllTeamBoxFill()
        {
            BracketDto.Game? unfilledGame = CurrentBracketData!.Games.FirstOrDefault(g => g!.Team1TTeamKey == Guid.Empty || g!.Team2TTeamKey == Guid.Empty, null);

            if (unfilledGame == null)
            {
                return true;
            }
            else
            {
                return false;
            }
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
