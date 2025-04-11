using Microsoft.AspNetCore.Components;

using Ignyte.AddressDataTree;
using Ignyte.TournamentBracket;
using Ignyte.TournamentBracket.Blazor;

using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using InBracket = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;
using BracketDto = Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracket.Components;

using BuisnessLayer = Ignyte.MOTB.BusinessLayer;
using Ignyte.MOTB.DataAccess.Brackets;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket
{
    public partial class TournamentBracketLeftToRightV2 : ComponentBase
    {
        [Inject]
        protected TournamentBracketService tournamentBracketService { get; set; } = default!;

        #region Parameters

        #region Mandatory

        [Parameter]
        public Dictionary<Enum, EventCallback<object?>> EventsCallbacks { get; set; } = new Dictionary<Enum, EventCallback<object?>>();

        [Parameter]
        public Dictionary<Enum, object> Extensions { get; set; } = new Dictionary<Enum, object>();

        [Parameter, EditorRequired]
        public BracketDto.BracketData? BracketData { get; set; }

        #endregion

        /// <summary>
        /// Defines the interactive behavior of TeamBox.<br/>
        /// If any of the values ​​is "true", the predefined behavior will be active.
        /// </summary>
        [Parameter]
        public TeamBoxInputSettings TeamBoxInputSettings { get; set; } = new TeamBoxInputSettings();
        BracketDropdownList<BracketDto.Team>? DropdownList { get; set; } = null;

        List<BracketDto.Team>? DropdownListTeams { get; set; } = null;

        [Parameter]
        public bool ShowOnlyFirstTeamPositions { get; set; } = false;

        #endregion

        #region Variables

        protected TournamentCell? tournamentCell;

        protected bool firstRender = true;
        
        protected bool isSetNewTeamCellsForFirstSellPositions = false;

        #endregion

        #region Methods

        #region Initialization

        protected override void OnInitialized()
        {
            if (BracketData != null)
            {
                Extensions.Add(TeamBoxExtensionsEnum.InputSettings, TeamBoxInputSettings);

                if(TeamBoxInputSettings.OnTeamBoxClickBehavior == TeamBoxInputSettings.OnTeamBoxClickBehaviorEnum.None)
                { 
                    // empty
                }
                else if (TeamBoxInputSettings.OnTeamBoxClickBehavior == TeamBoxInputSettings.OnTeamBoxClickBehaviorEnum.AutomaticWinnerControl)
                {
                    EventsCallbacks.Add(TeamBoxCallbacksEnum.OnTeamBoxClicked, EventCallback.Factory.Create<object?>(this, (object? arg) => OnTeamBoxClicked_WinnerControl((BoxClickArgs)arg!)));
                }
                else if (TeamBoxInputSettings.OnTeamBoxClickBehavior == TeamBoxInputSettings.OnTeamBoxClickBehaviorEnum.OpenDropDownListForWinnerChose)
                {
                    DropdownList = new BracketDropdownList<BracketDto.Team>();
                    EventsCallbacks.Add(TeamBoxCallbacksEnum.OnTeamBoxClicked, EventCallback.Factory.Create<object?>(this, (object? arg) => OpenDropdownList((BoxClickArgs)arg!)));
                    DropdownListTeams = GetTeamsList();
                    isSetNewTeamCellsForFirstSellPositions = true;
                }
                else
                {
                    throw new NotImplementedException($"{TeamBoxInputSettings.OnTeamBoxClickBehavior.ToString()} is not implemented");
                }

                if (TeamBoxInputSettings.IsSeedChangeble)
                {
                    EventsCallbacks.Add(TeamBoxCallbacksEnum.OnSeedInput, EventCallback.Factory.Create<object?>(this, (object? arg) => OnSeedInput()));
                }

                if (TeamBoxInputSettings.IsScoreChangeble)
                {
                    EventsCallbacks.Add(TeamBoxCallbacksEnum.OnScoreInput, EventCallback.Factory.Create<object?>(this, (object? arg) => OnScoreInput((ScoreInputArgs)arg!)));
                }

                tournamentCell = GetPreparedHierarchyTournamentCell(BracketData!.BracketType, isSetNewTeamCellsForFirstSellPositions);
                FillTournamentFormDb();
            }
            else
            {
                throw new Exception("The data set to the bracket is 'null'");
            }

            List<BracketDto.Team> GetTeamsList()
            {
                return BracketData.Teams.OrderBy(item => item.ShortName).ToList();   
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                this.firstRender = false;
                await tournamentBracketService.EnsureJsLoadedAsync();
                StateHasChanged();
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        public static TournamentCell GetPreparedHierarchyTournamentCell(BracketDto.BracketTypeEnum bracketType, bool isSetNewTeamCellsForFirstCellPositions)
        {
            TournamentCell tournamentCell;

            // Set bracket hierarchy
            if (bracketType == BracketDto.BracketTypeEnum.Teams4)
            {
                tournamentCell = new TournamentCell();
                
                #region Round 1

                tournamentCell.AddChildCell(new RoundCell());

                tournamentCell.ChildCells[0].AddChildCell(new GameCell());
                tournamentCell.ChildCells[0].AddChildCell(new GameCell());

                tournamentCell.ChildCells[0].ChildCells[0].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[0].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[1].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[1].AddChildCell(new TeamCell());

                #endregion

                #region Round 2

                tournamentCell.AddChildCell(new RoundCell());

                tournamentCell.ChildCells[1].AddChildCell(new GameCell());

                tournamentCell.ChildCells[1].ChildCells[0].AddChildCell(new NullableHierarchyCell());
                tournamentCell.ChildCells[1].ChildCells[0].AddChildCell(new NullableHierarchyCell());

                #endregion

                SetFistPositionsOfTeamsForClassicTournaments(tournamentCell);
            }
            else if (bracketType == BracketDto.BracketTypeEnum.Teams8)
            {
                tournamentCell = new TournamentCell();

                #region round 1
                tournamentCell.AddChildCell(new RoundCell());

                tournamentCell.ChildCells[0].AddChildCell(new GameCell());
                tournamentCell.ChildCells[0].AddChildCell(new GameCell());
                tournamentCell.ChildCells[0].AddChildCell(new GameCell());
                tournamentCell.ChildCells[0].AddChildCell(new GameCell());

                tournamentCell.ChildCells[0].ChildCells[0].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[0].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[1].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[1].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[2].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[2].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[3].AddChildCell(new TeamCell());
                tournamentCell.ChildCells[0].ChildCells[3].AddChildCell(new TeamCell());
                #endregion

                #region round 2
                tournamentCell.AddChildCell(new RoundCell());

                tournamentCell.ChildCells[1].AddChildCell(new GameCell());
                tournamentCell.ChildCells[1].AddChildCell(new GameCell());

                tournamentCell.ChildCells[1].ChildCells[0].AddChildCell(new NullableHierarchyCell());
                tournamentCell.ChildCells[1].ChildCells[0].AddChildCell(new NullableHierarchyCell());
                tournamentCell.ChildCells[1].ChildCells[1].AddChildCell(new NullableHierarchyCell());
                tournamentCell.ChildCells[1].ChildCells[1].AddChildCell(new NullableHierarchyCell());

                #endregion

                #region round 3

                tournamentCell.AddChildCell(new RoundCell());

                tournamentCell.ChildCells[2].AddChildCell(new GameCell());

                tournamentCell.ChildCells[2].ChildCells[0].AddChildCell(new NullableHierarchyCell());
                tournamentCell.ChildCells[2].ChildCells[0].AddChildCell(new NullableHierarchyCell());

                #endregion

                SetFistPositionsOfTeamsForClassicTournaments(tournamentCell);
            }
            else if (bracketType == BracketDto.BracketTypeEnum.Teams12)
            {
                tournamentCell = new TournamentCell(StandardGameCountInTournamentEnum.EightGames);

                tournamentCell.Data!.RoundsCountWithTeamSelection = 2;

                tournamentCell.GetRound(0).SetChildCell(1, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(2, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(5, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(6, new NullableHierarchyCell());

                for (int i = 0; i < tournamentCell.GetRound(0).ChildCells.Count; i++)
                {
                    if (!tournamentCell.GetRound(0).ChildCells[i].IsHierarchyCellNullable())
                    {
                        tournamentCell.GetRound(0).GetGame(i).Data!.IsFirstPositionOfTeam1InTournament = true;
                        tournamentCell.GetRound(0).GetGame(i).Data!.IsFirstPositionOfTeam2InTournament = true;
                    }
                }
                
                tournamentCell.GetRound(1).GetGame(0).Data!.IsFirstPositionOfTeam2InTournament = true;
                tournamentCell.GetRound(1).GetGame(1).Data!.IsFirstPositionOfTeam1InTournament = true;
                tournamentCell.GetRound(1).GetGame(2).Data!.IsFirstPositionOfTeam2InTournament = true;
                tournamentCell.GetRound(1).GetGame(3).Data!.IsFirstPositionOfTeam1InTournament = true;
            }
            else if (bracketType == BracketDto.BracketTypeEnum.Teams16)
            {
                tournamentCell = new TournamentCell(StandardGameCountInTournamentEnum.EightGames);
                SetFistPositionsOfTeamsForClassicTournaments(tournamentCell);
            }
            else if (bracketType == BracketDto.BracketTypeEnum.Teams16_8plus4plus4)
            {
                tournamentCell = new TournamentCell(StandardGameCountInTournamentEnum.SixteenGames);

                tournamentCell.Data!.RoundsCountWithTeamSelection = 3;

                // round 1
                tournamentCell.GetRound(0).SetChildCell(1, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(2, new NullableHierarchyCell());            
                tournamentCell.GetRound(0).SetChildCell(3, new NullableHierarchyCell());

                tournamentCell.GetRound(0).SetChildCell(5, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(6, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(7, new NullableHierarchyCell());
                
                tournamentCell.GetRound(0).SetChildCell(9, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(10, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(11, new NullableHierarchyCell());

                tournamentCell.GetRound(0).SetChildCell(13, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(14, new NullableHierarchyCell());
                tournamentCell.GetRound(0).SetChildCell(15, new NullableHierarchyCell());

                //round 2
                tournamentCell.GetRound(1).SetChildCell(1, new NullableHierarchyCell());
                tournamentCell.GetRound(1).SetChildCell(3, new NullableHierarchyCell());
                tournamentCell.GetRound(1).SetChildCell(5, new NullableHierarchyCell());
                tournamentCell.GetRound(1).SetChildCell(7, new NullableHierarchyCell());

                for (int g = 0; g < tournamentCell.GetRound(0).ChildCells.Count; g++)
                {
                    if (!tournamentCell.GetRound(0).ChildCells[g].IsHierarchyCellNullable())
                    {
                        tournamentCell.GetRound(0).GetGame(g).Data!.IsFirstPositionOfTeam1InTournament = true;
                        tournamentCell.GetRound(0).GetGame(g).Data!.IsFirstPositionOfTeam2InTournament = true;
                    }
                }

                for (int r = 1; r < 3; r++)
                {
                    for (int g = 0; g < tournamentCell.GetRound(r).ChildCells.Count; g++)
                    {
                        if (!tournamentCell.GetRound(r).ChildCells[g].IsHierarchyCellNullable())
                        {
                            tournamentCell.GetRound(r).GetGame(g).Data!.IsFirstPositionOfTeam2InTournament = true;
                        }
                    }
                }

            }
            else if (bracketType == BracketDto.BracketTypeEnum.Teams32)
            {
                tournamentCell = new TournamentCell(StandardGameCountInTournamentEnum.SixteenGames);
                SetFistPositionsOfTeamsForClassicTournaments(tournamentCell);
            }
            else if (bracketType == BracketDto.BracketTypeEnum.Teams64)
            {
                tournamentCell = new TournamentCell(StandardGameCountInTournamentEnum.ThirtyTwoGames);
                SetFistPositionsOfTeamsForClassicTournaments(tournamentCell);
            }
            else if (bracketType == BracketDto.BracketTypeEnum.Teams128)
            {
                tournamentCell = new TournamentCell(StandardGameCountInTournamentEnum.SixtyFourGames);
                SetFistPositionsOfTeamsForClassicTournaments(tournamentCell);
            }
            else
            {
                throw new NotImplementedException($"Support for size {bracketType} brackets is not implemented");
            }

            //Set gameNumber's for DB
            for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
            {
                for (int gc = 0, g = 1; gc < tournamentCell.ChildCells[r].ChildCells.Count; gc++)
                {
                    if (!tournamentCell.ChildCells[r].ChildCells[gc].IsHierarchyCellNullable())
                    {
                        tournamentCell!.GetRound(r).GetGame(gc).Data!.DbGameNumber = g;
                        g++;
                    }
                }
            }

            //Set new TeamCells for first positions
            if (isSetNewTeamCellsForFirstCellPositions)
            {
                for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
                {
                    for (int g = 0; g < tournamentCell.ChildCells[r].ChildCells.Count; g++)
                    {
                        if (!tournamentCell.ChildCells[r].ChildCells[g].IsHierarchyCellNullable())
                        {
                            if (tournamentCell.GetRound(r).GetGame(g).Data!.IsFirstPositionOfTeam1InTournament == true)
                            {
                                tournamentCell.ChildCells[r].ChildCells[g].SetChildCell(0, new TeamCell());
                            }

                            if (tournamentCell.GetRound(r).GetGame(g).Data!.IsFirstPositionOfTeam2InTournament == true)
                            {
                                tournamentCell.ChildCells[r].ChildCells[g].SetChildCell(1, new TeamCell());
                            }
                        }
                    }
                }
            }

            return tournamentCell;

            void SetFistPositionsOfTeamsForClassicTournaments(TournamentCell tournamentCell)
            {
                for (int i = 0; i < tournamentCell.GetRound(0).ChildCells.Count; i++)
                {
                    tournamentCell.GetRound(0).GetGame(i).Data!.IsFirstPositionOfTeam1InTournament = true;
                    tournamentCell.GetRound(0).GetGame(i).Data!.IsFirstPositionOfTeam2InTournament = true;
                }
            }
        }

        protected virtual void FillTournamentFormDb()
        {
            for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
            {
                List<BracketDto.Game> dbGamesOfRound = BracketData!.Games.Where(f => f.RoundNumber == (r + 1)).ToList();
                RoundCell roundCell = tournamentCell.GetRound(r);

                for (int gc = 0, g = 0; gc < roundCell.ChildCells.Count; gc++)
                {
                    if (!roundCell.ChildCells[gc].IsHierarchyCellNullable())
                    {
                        if (roundCell.GetGame(gc).Data!.IsFirstPositionOfTeam1InTournament)
                        {
                            BracketDto.Team? team1 = GetTeamInBracketDataByAddressOrNull(new Address() { r, gc, 0 });
                            if (team1 != null)
                            {
                                roundCell.GetGame(gc).SetChildCell(0, DtoTeamToTeamCell(team1));
                            }
                        }

                        if (roundCell.GetGame(gc).Data!.IsFirstPositionOfTeam2InTournament)
                        {
                            BracketDto.Team? team2 = GetTeamInBracketDataByAddressOrNull(new Address() { r, gc, 1 });
                            if (team2 != null)
                            {
                                roundCell.GetGame(gc).SetChildCell(1, DtoTeamToTeamCell(team2));
                            }
                        }

                        if (!ShowOnlyFirstTeamPositions)
                        {
                            // Setting winner index in gameData

                            BracketDto.Game game = GetGameInBracketDataByAddress(new Address() { r, gc });

                            if (game.WinnerTTeamKey == null)
                            {
                                roundCell.GetGame(gc).Data!.WinnerIndex = -1;
                            }
                            else if (!roundCell.GetGame(gc).ChildCells[0].IsHierarchyCellNullable() && game.WinnerTTeamKey == roundCell.GetGame(gc).GetTeam(0).Data!.DatabaseId)
                            {
                                roundCell.GetGame(gc).Data!.WinnerIndex = 0;
                            }
                            else if (!roundCell.GetGame(gc).ChildCells[1].IsHierarchyCellNullable() && game.WinnerTTeamKey == roundCell.GetGame(gc).GetTeam(1).Data!.DatabaseId)
                            {
                                roundCell.GetGame(gc).Data!.WinnerIndex = 1;
                            }

                            // Pushing winner to next round
                            if (roundCell.GetGame(gc).Data!.WinnerIndex == 0)
                            {
                                Address address = roundCell.GetGame(gc).GetTeam(0).RequestMyAddress();
                                tournamentCell!.SetWinnerOnBracketLine(address);
                            }
                            else if (roundCell.GetGame(gc).Data!.WinnerIndex == 1)
                            {
                                Address address = roundCell.GetGame(gc).GetTeam(1).RequestMyAddress();
                                tournamentCell!.SetWinnerOnBracketLine(address);
                            }

                            // Score
                            roundCell.GetGame(gc).Data!.Score[0] = (int)game.Team1Score!;
                            roundCell.GetGame(gc).Data!.Score[1] = (int)game.Team2Score!;
                        }

                        // Up gameIndex
                        g++;
                    }
                }
            }
        }

        protected TeamCell DtoTeamToTeamCell(BracketDto.Team team)
        {
            var fullName = team.Name != string.Empty ? team.Name : "N/A";
            var shortName = team.ShortName != string.Empty ? team.ShortName : "N/A";
            var overallRecord = team.OverallRecord != string.Empty ? team.OverallRecord : "N/A";
            var conferenceRecord = team.ConferenceRecord != string.Empty ? team.ConferenceRecord : "N/A";

            InBracket.BracketTeamData teamData = new InBracket.BracketTeamData()
            {
                DatabaseId = team.Key!,
                TeamName = $"{shortName} ({overallRecord})",
                TeamFullName = fullName,
                TeamShortName = shortName,
                Seed = team.Seed,
                OverallRecord = overallRecord,
                ConferenceRecord = conferenceRecord,
            };

            return new TeamCell(teamData);
        }

        public void Refresh()
        {
            FillTournamentFormDb();
        }

        #endregion

        #region Predefined behaviors

        void OnTeamBoxClicked_WinnerControl(BoxClickArgs args)
        {
            Address address = args.HierarchyCell.RequestMyAddress();

            if (args.HierarchyCell is TeamCell)
            {
                if (tournamentCell!.GetRound(address[0]).GetGame(address[1]).Data!.WinnerIndex != address[2])
                {
                    // Set new winner
                    tournamentCell!.SetWinnerOnBracketLine(address);

                }
                else
                {
                    // Remove winner
                    tournamentCell!.ClearWinnerBracketLine(address);
                }

                UpdateBracketData();
                StateHasChanged();
            }
        }

        void OnScoreInput(ScoreInputArgs data)
        {
            int teamIndex = data.Address[data.Address.Count - 1];
            HierarchyCell gameCell = tournamentCell!.ChildCells[data.Address[0]].ChildCells[data.Address[1]];
            ((GameCell)gameCell).Data!.Score[teamIndex] = data.Value;

            UpdateGameOfBracketData(data.Address);
        }

        void OnSeedInput()
        {
            throw new NotImplementedException();
            //StateHasChanged();
        }

        void SelectTeamInDropdown(BracketDto.Team team)
        {
            if (DropdownList != null)
            {
                if (DropdownList.SelectedAddress != null)
                {
                    Address selectedAddress = DropdownList.SelectedAddress!;

                    tournamentCell!.GetRound(selectedAddress[0]).GetGame(selectedAddress[1]).SetChildCell(selectedAddress[2], DtoTeamToTeamCell(team));

                    BracketDto.Game changedGame = GetGameInBracketDataByAddress(selectedAddress);
                    if (selectedAddress[2] == 0)
                    {
                        changedGame.Team1TTeamKey = team.Key;
                    }
                    else if (selectedAddress[2] == 1)
                    {
                        changedGame.Team2TTeamKey = team.Key;
                    }
                    else
                    {
                        throw new Exception("Incorrect team address");
                    }

                    ClearRepeatingTeamsInRounds(tournamentCell.Data!.RoundsCountWithTeamSelection, team.Key, selectedAddress);

                    DropdownList.Close();

                    StateHasChanged();
                }
                else
                {
                    throw new NullReferenceException("Not returned address of HierarchyCell for dropdown list. Property SelectedAddress is 'null'");
                }
            }
            else
            {
                throw new NullReferenceException("Method SelectTeamInDropdown can not be called with DropdownList is 'null'");
            }

            void ClearRepeatingTeamsInRounds(int roundsCount, Guid teamKey, Address newAddressOfTeam)
            {
                for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
                {
                    for (int g = 0; g < tournamentCell!.GetRound(r).ChildCells.Count; g++)
                    {
                        if (!tournamentCell.GetRound(r).ChildCells[g].IsHierarchyCellNullable())
                        {
                            for (int t = 0; t < tournamentCell.GetRound(r).GetGame(g).ChildCells.Count; t++)
                            {
                                if (!tournamentCell.GetRound(r).GetGame(g).ChildCells[t].IsHierarchyCellNullable())
                                {
                                    if (!Address.IsAddressesMatch(tournamentCell.GetRound(r).GetGame(g).GetTeam(t).RequestMyAddress(), DropdownList.SelectedAddress))
                                    {
                                        if (tournamentCell.GetRound(r).GetGame(g).GetTeam(t).Data!.DatabaseId == teamKey)
                                        {
                                            tournamentCell.GetRound(r).GetGame(g).SetChildCell(t, new TeamCell(new InBracket.BracketTeamData()));
                                            BracketDto.Game changedGame = GetGameInBracketDataByAddress(new Address { r, g });
                                            if (t == 0)
                                            {
                                                changedGame.Team1TTeamKey = Guid.Empty;
                                            }
                                            else if (t == 1)
                                            {
                                                changedGame.Team2TTeamKey = Guid.Empty;
                                            }
                                            else
                                            {
                                                throw new Exception("Incorrect team address");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        void OpenDropdownList(BoxClickArgs args)
        {
            DropdownList!.ItemTemplate = item => item.ShortName;
            DropdownList!.Items = DropdownListTeams!;
            DropdownList!.OnItemSelected = EventCallback.Factory.Create<BracketDto.Team>(this, SelectTeamInDropdown);

            DropdownList!.Open(args);
        }

        #endregion

        void UpdateBracketData()
        {
            for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
            {
                for (int g = 0; g < tournamentCell?.ChildCells[r].ChildCells.Count; g++)
                {
                    Address address = new Address() { r, g };

                    if (!tournamentCell.GetChildByAddress(address).IsHierarchyCellNullable())
                    {
                        UpdateGameOfBracketData(new Address() { r, g });
                    }
                }
            }
        }

        void UpdateGameOfBracketData(Address addressOfUpdatingGameCell)
        {
            BracketDto.Game dtoGame = GetGameInBracketDataByAddress(addressOfUpdatingGameCell);
            GameCell gameCell = tournamentCell!.GetRound(addressOfUpdatingGameCell[0]).GetGame(addressOfUpdatingGameCell[1]);
            
            //Team1
            if (!gameCell.ChildCells[0].IsHierarchyCellNullable())
            {
                dtoGame.Team1TTeamKey = gameCell.GetTeam(0).Data!.DatabaseId;
                dtoGame.Team1Score = gameCell.Data!.Score[0];
            }
            else
            {
                dtoGame.Team1TTeamKey = null;
                dtoGame.Team1Score = 0;
            }

            //Team2
            if (!gameCell.ChildCells[1].IsHierarchyCellNullable())
            {
                dtoGame.Team2TTeamKey = gameCell.GetTeam(1).Data!.DatabaseId;
                dtoGame.Team2Score = gameCell.Data!.Score[1];
            }
            else
            {
                dtoGame.Team2TTeamKey = null;
                dtoGame.Team2Score = 0;
            }
            
            //Winner
            if (gameCell.Data!.WinnerIndex == -1)
            {
                dtoGame.WinnerTTeamKey = null;
            }
            else
            {
                dtoGame.WinnerTTeamKey = gameCell.GetTeam(gameCell.Data!.WinnerIndex).Data!.DatabaseId;
            }

        }

        BracketDto.Game GetGameInBracketDataByAddress(Address address)
        {
            int dbGameNumber = tournamentCell!.GetRound(address[0]).GetGame(address[1]).Data!.DbGameNumber;

            return BracketData!.Games.First(g => g.RoundNumber == (address[0] + 1) && g.GameNumber == dbGameNumber);
        }

        BracketDto.Team? GetTeamInBracketDataByAddressOrNull(Address address)
        {
            BracketDto.Game? gameByAddress = GetGameInBracketDataByAddress(address);

            Guid teamKey = Guid.Empty;
            if (address[2] == 0)
            {
                if (gameByAddress.Team1TTeamKey != null)
                {
                    teamKey = (Guid)gameByAddress.Team1TTeamKey!;
                }
                else
                {
                    return null;
                }
            }
            else if (address[2] == 1)
            {
                if (gameByAddress.Team2TTeamKey != null)
                {
                    teamKey = (Guid)gameByAddress.Team2TTeamKey!;
                }
                else
                {
                    return null;
                }
            }

            if (teamKey != Guid.Empty)
            {
                return BracketData!.Teams.FirstOrDefault(t => t!.Key == teamKey, null);
            }
            else
            {
                return null;
            }
        }
        #endregion
    }
}