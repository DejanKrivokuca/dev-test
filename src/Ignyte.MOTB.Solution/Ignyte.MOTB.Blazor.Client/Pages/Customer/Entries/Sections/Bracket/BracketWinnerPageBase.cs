using Microsoft.AspNetCore.Components;

using Ignyte.TournamentBracket;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData;
using Ignyte.TournamentBracket.Blazor;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.AddressDataTree;

using System;
using Telerik.SvgIcons;


namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections.Brackets
{
    public abstract class BracketWinnerPageBase : ComponentBase
    {


        [Inject]
        protected Csla.Blazor.ViewModel<Game> gameVM { get; set; } = default!;
        [Inject]
        protected Csla.IDataPortal<Game> gamePortal { get; set; } = default!;

        

        [Inject]
        protected TournamentBracketService tournamentBracketService { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.State.StateManager StateManager { get; set; } = default!;



        [Parameter]
        public Guid BracketKey { get; set; }

        [Parameter]
        public required List<Game> Games { get; set; }

        [Parameter]
        public int BracketSize { get; set; }

        [Parameter]
        public Dictionary<Enum, EventCallback<object?>> EventsCallbacks { get; set; } = new Dictionary<Enum, EventCallback<object?>>();

        protected TournamentCell? tournamentCell;

        protected bool notFirstRender = false;

        protected Pattern? pattern;
        protected int teamSelectionRoundsCount = 1;
        protected bool isSetNullTeamsByRoundPattern = false;
        protected bool isIgnoreWinners = false;

        protected override async Task OnInitializedAsync()
        {
            await GamesInitialSetup();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                notFirstRender = true;
                await tournamentBracketService.EnsureJsLoadedAsync();
                StateHasChanged();
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        protected async Task GamesInitialSetup()
        {
            await SetPatternAndTournamentCellCount(BracketSize);

            await CheckAndAddNonexistentGamesInDb(pattern!);


            FillTournamentFormDb();

            CheckAndFillTeamPreviousGameKeysInDB();
        }

        protected virtual void FillTournamentFormDb()
        {
            for (int i = 0; i < tournamentCell!.ChildCells.Count; i++)
            {
                FillRoundByNumber((RoundCell)tournamentCell.ChildCells[i], i + 1, Games);
            }
        }

        protected void FillRoundByNumber(RoundCell roundCell, int roundNumber, List<Game> gamesOfTournament)
        {
            // Game list prepearing
            List<Game> dbGamesOfRound = gamesOfTournament.Where(f => f.RoundNumber == roundNumber).ToList();
            dbGamesOfRound.Sort((x, y) => x.GameNumber.CompareTo(y.GameNumber));

            List<int?> roundPattern = pattern![roundNumber - 1];

            if (dbGamesOfRound.Count == GetNotNullPatternCount(roundPattern))
            {
                // Filling games
                for (int gc = 0, g = 0; gc < roundCell.ChildCells.Count; gc++)
                {
                    // Setting team
                    if (roundPattern[gc] != null)
                    {
                        if (isSetNullTeamsByRoundPattern)
                        {
                            if (roundPattern[gc] == 0 || roundPattern[gc] == 2)
                            {
                                SetTeamToTeamCellFromDb(gc, 0, dbGamesOfRound[g].Team1TTeamKey, dbGamesOfRound[g].Team1Name);
                            }

                            if (roundPattern[gc] == 1 || roundPattern[gc] == 2)
                            {
                                SetTeamToTeamCellFromDb(gc, 1, dbGamesOfRound[g].Team2TTeamKey, dbGamesOfRound[g].Team2Name);
                            }
                        }
                        else
                        {
                            SetTeamToTeamCellFromDb(gc, 0, dbGamesOfRound[g].Team1TTeamKey, dbGamesOfRound[g].Team1Name);
                            SetTeamToTeamCellFromDb(gc, 1, dbGamesOfRound[g].Team2TTeamKey, dbGamesOfRound[g].Team2Name);
                        }

                        var game = Games.First(x => x.Key.Equals(dbGamesOfRound[g].Key));

                        if (!isIgnoreWinners)
                        {
                            // Setting winner index in gameData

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

                            // Setting winner to next round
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
                        }

                        // Filling games data
                        FillGameData(roundCell.GetGame(gc).Data!, game);

                        // Up gameIndex
                        g++;

                    }
                    else
                    {
                        roundCell.SetChildCell(gc, new NullableHierarchyCell());
                    }
                }
            }
            else
            {
                throw new Exception($"The number of games in round in the database ({dbGamesOfRound.Count}) does not match the expected number of games by the bracket ({roundCell.ChildCells.Count})");
            }

            int GetNotNullPatternCount(List<int?> roundPattern)
            {
                int i = 0;

                foreach (int? value in roundPattern)
                {
                    if (value != null)
                    {
                        i++;
                    }
                }

                return i;
            }

            void SetTeamToTeamCellFromDb(int gameCellIndex, int teamCellIndex, Guid? TeamTKey, String? teamName)
            {
                if (roundCell.GetGame(gameCellIndex).ChildCells[teamCellIndex].IsHierarchyCellNullable())
                {
                    // Team name

                    if (TeamTKey != null)
                    {
                        roundCell.GetGame(gameCellIndex).SetChildCell(teamCellIndex, DbTeamToTeamCell(TeamTKey, teamName));
                    }
                }
            }

            void FillGameData(BracketGameData data, Game game)
            {
                // Key
                data.DatabaseId = (Guid)game.Key!;

                // Setting score
                data.Score[0] = (int)game.Team1Score!;
                data.Score[1] = (int)game.Team2Score!;
            }
        }

        protected List<Game> GetAllGames()
        {
            var result = new List<Game>();
            for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
            {
                for (int g = 0; g < tournamentCell.GetRound(r).ChildCells.Count; g++)
                {
                    foreach (Game game in Games)
                    {
                        if (game.RoundNumber == r + 1)
                        {
                            if (game.GameNumber == g + 1)
                            {
                                if (!tournamentCell.GetRound(r).GetGame(g).ChildCells[0].IsHierarchyCellNullable())
                                {
                                    game.Team1TTeamKey = tournamentCell.GetRound(r).GetGame(g).GetTeam(0).Data!.DatabaseId;
                                    game.Team1Score = tournamentCell.GetRound(r).GetGame(g).Data!.Score[0];
                                }
                                else
                                {
                                    game.Team1TTeamKey = null;
                                    game.Team1Score = 0;
                                }

                                if (!tournamentCell.GetRound(r).GetGame(g).ChildCells[1].IsHierarchyCellNullable())
                                {
                                    game.Team2TTeamKey = tournamentCell.GetRound(r).GetGame(g).GetTeam(1).Data!.DatabaseId;
                                    game.Team2Score = tournamentCell.GetRound(r).GetGame(g).Data!.Score[1];
                                }
                                else
                                {
                                    game.Team2TTeamKey = null;
                                    game.Team2Score = 0;
                                }

                                game.WinnerTTeamKey = GetWinnerId(tournamentCell.GetRound(r).GetGame(g));

                                result.Add(game);
                            }
                        }
                    }
                }
            }


            return result;

            Guid? GetWinnerId(GameCell gameCell)
            {
                if (gameCell.Data!.WinnerIndex == -1)
                {
                    return null;
                }
                else
                {
                    return gameCell.GetTeam(gameCell.Data.WinnerIndex).Data!.DatabaseId;
                }
            }
        }

        protected TeamCell DbTeamToTeamCell(Guid? teamKey, String? teamName)
        {
            BracketTeamData teamData = new BracketTeamData()
            {
                DatabaseId = (Guid)teamKey!,
                TeamName = teamName ?? string.Empty
            };

            return new TeamCell(teamData);
        }

        protected async Task CheckAndAddNonexistentGamesInDb(Pattern pattern)
        {
            for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
            {
                for (int g = 0; g < tournamentCell.GetRound(r).ChildCells.Count; g++)
                {
                    if (pattern[r][g] != null)
                    {
                        List<Game> gamesOfRound = Games.Where(f => f.RoundNumber == r + 1).ToList();
                        gamesOfRound = gamesOfRound.Where(f => f.GameNumber == g + 1).ToList();

                        if (gamesOfRound.Count == 0)
                        {
                            var game = await gameVM.RefreshAsync(() => gamePortal.CreateAsync());

                            game.Key = Guid.NewGuid();
                            game.TBracketKey = BracketKey;
                            game.RoundNumber = r + 1;
                            game.GameNumber = g + 1;
                            game.DateTimeStart = DateTime.Now;

                            Games.Add(game);
                        }
                        else if (gamesOfRound.Count > 1)
                        {
                            throw new Exception("Multiple games with matching game and round numbers for the current bracket were found in the database");
                        }
                    }
                }
            }
        }

        protected void CheckAndFillTeamPreviousGameKeysInDB()
        {
            for (int r = 1; r < tournamentCell!.ChildCells.Count; r++)
            {
                for (int g = 0; g < tournamentCell.GetRound(r).ChildCells.Count; g++)
                {
                    // Setting current game model
                    Guid currentKey = tournamentCell.GetRound(r).GetGame(g).Data!.DatabaseId;
                    var game = Games.First(x => x.Key == currentKey);

                    if (game != null && tournamentCell.GetRound(r).ChildCells[g] is not NullableHierarchyCell)
                    {
                        Address previousAddress;

                        // Setting previous key 1
                        previousAddress = GetGameCellAddressForWinnerInPreviousRound(new Address() { r, g, 0 });

                        if (tournamentCell.GetRound(previousAddress[0]).ChildCells[previousAddress[1]] is not NullableHierarchyCell)
                        {
                            game.Team1PreviousTGameKey = tournamentCell.GetRound(previousAddress[0]).GetGame(previousAddress[1]).Data!.DatabaseId;
                        }


                        // Setting previous key 2
                        previousAddress = GetGameCellAddressForWinnerInPreviousRound(new Address() { r, g, 1 });

                        if (tournamentCell.GetRound(previousAddress[0]).ChildCells[previousAddress[1]] is not NullableHierarchyCell)
                        {
                            game.Team2PreviousTGameKey = tournamentCell.GetRound(previousAddress[0]).GetGame(previousAddress[1]).Data!.DatabaseId;
                        }

                    }
                }
            }
        }

        protected async Task<Pattern> SetPatternAndTournamentCellCount(int bracketSize)
        {
            pattern = new Pattern();

            if (bracketSize == 16)
            {
                tournamentCell = new TournamentCell(StandardGameCountInTournamentEnum.EightGames);

                pattern.Add(new List<int?>() { 2, 2, 2, 2, 2, 2, 2, 2 });
                pattern.Add(new List<int?>() { 2, 2, 2, 2 });
                pattern.Add(new List<int?>() { 2, 2 });
                pattern.Add(new List<int?>() { 2 });

            }
            else if (bracketSize == 12)
            {
                teamSelectionRoundsCount = 2;

                tournamentCell = new TournamentCell(StandardGameCountInTournamentEnum.EightGames);

                pattern.Add(new List<int?>() { 2, null, null, 2, 2, null, null, 2 });
                pattern.Add(new List<int?>() { 1, 0, 1, 0 });
                pattern.Add(new List<int?>() { 2, 2 });
                pattern.Add(new List<int?>() { 2 });
            }
            else if (bracketSize == 64)
            {
                tournamentCell = new TournamentCell(StandardGameCountInTournamentEnum.ThirtyTwoGames);

                pattern.Add(new List<int?>() { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 });
                pattern.Add(new List<int?>() { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 });
                pattern.Add(new List<int?>() { 2, 2, 2, 2, 2, 2, 2, 2 });
                pattern.Add(new List<int?>() { 2, 2, 2, 2 });
                pattern.Add(new List<int?>() { 2, 2 });
                pattern.Add(new List<int?>() { 2 });

            }
            else
            {
                throw new NotImplementedException($"Support for size {bracketSize} brackets is not implemented");
            }

            return await Task.FromResult(pattern);
        }

        public Address GetGameCellAddressForWinnerInPreviousRound(Address teamAddress)
        {
            if (teamAddress[2] % 2 == 0)
            {
                return new Address { teamAddress[0] - 1, teamAddress[1] * 2 };
            }
            else
            {
                return new Address { teamAddress[0] - 1, teamAddress[1] * 2 + 1 };
            }
        }

        public class Pattern : List<List<int?>>
        {
            public Pattern() { }
        }
    }
}
