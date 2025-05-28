using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.BusinessLayer.TraditionalEntries;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket;
using Ignyte.MOTB.RazorComponents.TournamentBracket.Boxes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using BracketDto = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Entries.Sections
{
    public partial class DetailsTraditionalEntry : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public Guid? groupToTournamentId { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        public Guid? officialTournamentToGameTypeKey { get; set; }

        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private Tournament? CurrentTournament { get; set; }
        private List<Game> tournamentGames = new List<Game>();

        private Guid _userId;

        public bool? IsEntryOwner { get; set; } = true;
        private int _validToDays = -1;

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

            traditionalEntryViewModel.ModelPropertyChanged +=
                async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                _userId = await GetUserId();
                await GetSubscriptionValidTo();
                
                await traditionalEntryViewModel.RefreshAsync(() => traditionalEntryPortal.FetchAsync(Key));
                await DataLoadForEditOperation(traditionalEntryViewModel.Model);
            }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Try to fetch valid to days for subscription
        /// </summary>
        /// <returns></returns>
        private async Task GetSubscriptionValidTo()
        {
            var paymentRecordListQueryPageObject = new PaymentRecordListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                SortBy = "DateTimePurchased",
                SortDirection = SortDirection.Descending,
                UserIdSearchTerm = vmGroup.Model?.LeaderTIdentityUserId ?? Guid.Empty,
                GroupIdSearchTerm = vmGroup.Model?.Key ?? Guid.Empty
            };

            string jsonData = JsonConvert.SerializeObject(paymentRecordListQueryPageObject);
            await vmPaymentRecordList.RefreshAsync(() => paymentRecordListPortal.FetchAsync(jsonData, ""));

            if (vmPaymentRecordList?.Model.Count > 0)
            {
                var subscriptionValidTo = vmPaymentRecordList?.Model[0].SubscriptionValidTo;
                Logger.LogInformation("SubscriptionValidTo: {SubscriptionValidTo}", subscriptionValidTo);
                if (subscriptionValidTo != null)
                {
                    _validToDays = (subscriptionValidTo.Value - DateTime.Now).Days;
                }
            }
        }


        /// <summary>
        /// Determines whether the group is considered “subscription–active”.
        /// </summary>
        private bool GroupSubscriptionActive()
        {
            // 1.     Fail fast if the view-model or its Model is missing.
            if (vmGroup?.Model == null)
                return false;

            // 2.     Public groups are always treated as active.
            if (vmGroup.Model.IsPublic == true)
                return true;

            // 3-A.Free tier – owner may add up to MaxFreePlayers without paying.
            if (vmGroup.Model.NumberOfMembers <= GroupMaxFreeMembers)
                return true;

            // 3-B. Private groups: subscription must be active *and* not expired.
            //         ( _validToDays >= 0  ➜ still within the paid period )
            if (vmGroup.Model.IsSubscriptionActive && _validToDays >= 0)
                return true;

            // 3-B. Private groups: subscription must be active *and* not expired.
            //         ( _validToDays >= 0  ➜ still within the paid period )
            if (vmGroup.Model.IsExtendedSubscriptionActive && _validToDays >= 0)
                return true;

            // 4.     Anything else is inactive.
            return false;
        }

        #endregion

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
                await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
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
                LoadDataToTheBracket(CurrentTournament, tournamentGames, tournamentTeams);
            }
        }

        private void LoadDataToTheBracket(Tournament tournament, List<Game> games, TournamentToTeamList tournamentTeams)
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
                    GameNumber = g.GameNumber,
                    DateTimeStart = g.DateTimeStart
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
            gameDTO.DateTimeStart = game.DateTimeStart;

            var result = gameChildPortal.CreateChild(gameDTO);

            return result;
        }
        #endregion
        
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
