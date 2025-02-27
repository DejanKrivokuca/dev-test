using Microsoft.AspNetCore.Components;

using Ignyte.TournamentBracket;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData;
using Ignyte.TournamentBracket.Blazor;
using Ignyte.AddressDataTree;

using System;
using Telerik.SvgIcons;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.VersionTwo;


namespace Ignyte.MOTB.Blazor.Client.Pages.Public.TournamentBrackets.Bracket
{
    public abstract class PublicBracketBase : ComponentBase
    {

        [Inject]
        protected TournamentBracketService tournamentBracketService { get; set; } = default!;

        [Parameter]
        public Dictionary<Enum, EventCallback<object?>> EventsCallbacks { get; set; } = new Dictionary<Enum, EventCallback<object?>>();

        [Parameter]
        public BracketData? BracketData { get; set; }

        protected TournamentCell? tournamentCell;
        protected Pattern? pattern;

        protected bool firstRender = true;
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
                this.firstRender = false;
                await tournamentBracketService.EnsureJsLoadedAsync();
                StateHasChanged();
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        protected async Task GamesInitialSetup()
        {
            await SetPatternAndTournamentCellCount(BracketData!.BracketSize);
            FillTournamentFormDb();
            CheckAndFillTeamPreviousGameKeysInDB();
        }

        protected virtual void FillTournamentFormDb()
        {
            for (int i = 0; i < tournamentCell!.ChildCells.Count; i++)
            {
                FillRoundByNumber((RoundCell)tournamentCell.ChildCells[i], i + 1, BracketData!.Games);
            }
        }

        private string GetTeamName(Guid? teamKey)
        {
            return BracketData!.Teams.FirstOrDefault(t => t.Key == teamKey)!.Name ?? string.Empty;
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
                                SetTeamToTeamCellFromDb(gc, 0, BracketData!.Teams.First(t => t.Key == dbGamesOfRound[g].Team1TTeamKey));
                            }

                            if (roundPattern[gc] == 1 || roundPattern[gc] == 2)
                            {
                                SetTeamToTeamCellFromDb(gc, 1, BracketData!.Teams.First(t => t.Key == dbGamesOfRound[g].Team2TTeamKey));
                            }
                        }
                        else
                        {
                            SetTeamToTeamCellFromDb(gc, 0, BracketData!.Teams.First(t => t.Key == dbGamesOfRound[g].Team1TTeamKey));
                            SetTeamToTeamCellFromDb(gc, 1, BracketData!.Teams.First(t => t.Key == dbGamesOfRound[g].Team2TTeamKey));
                        }

                        var game = BracketData!.Games.First(x => x.Key.Equals(dbGamesOfRound[g].Key));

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

            void SetTeamToTeamCellFromDb(int gameCellIndex, int teamCellIndex, Team team)
            {
                if (roundCell.GetGame(gameCellIndex).ChildCells[teamCellIndex].IsHierarchyCellNullable())
                {
                    // Team name

                    if (team != null)
                    {
                        roundCell.GetGame(gameCellIndex).SetChildCell(teamCellIndex, DbTeamToTeamCell(team));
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
                    foreach (Game game in BracketData!.Games)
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

        protected TeamCell DbTeamToTeamCell(Team team)
        {
            BracketTeamData teamData = new BracketTeamData()
            {
                DatabaseId = team.Key!,
                TeamName = team.Name,
                Seed = team.Seed
            };

            return new TeamCell(teamData);
        }

        protected void CheckAndFillTeamPreviousGameKeysInDB()
        {
            for (int r = 1; r < tournamentCell!.ChildCells.Count; r++)
            {
                for (int g = 0; g < tournamentCell.GetRound(r).ChildCells.Count; g++)
                {
                    // Setting current game model
                    Guid currentKey = tournamentCell.GetRound(r).GetGame(g).Data!.DatabaseId;
                    var game = BracketData!.Games.First(x => x.Key == currentKey);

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
