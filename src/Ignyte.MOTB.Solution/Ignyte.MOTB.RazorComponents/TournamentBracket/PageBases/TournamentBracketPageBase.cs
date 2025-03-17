using Microsoft.AspNetCore.Components;
using Ignyte.TournamentBracket;
using Ignyte.TournamentBracket.Blazor;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Teams;
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.AddressDataTree;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;



namespace Ignyte.MOTB.RazorComponents.TournamentBracket.PageBases
{
    public abstract class TournamentBracketPageBase : ComponentBase
    {
        [Inject]
        protected Csla.Blazor.ViewModel<Tournament> tournamentVM { get; set; } = default!;
        [Inject]
        protected Csla.IDataPortal<Tournament> tournamentPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<GameList> gamesListVM { get; set; } = default!;
        [Inject]
        protected Csla.IDataPortal<GameList> gamesListPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<Game> gameVM { get; set; } = default!;
        [Inject]
        protected Csla.IDataPortal<Game> gamePortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<Team> teamVM { get; set; } = default!;
        [Inject]
        protected Csla.IDataPortal<Team> teamPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<BracketSize> bracketSizeVM { get; set; } = default!;
        [Inject]
        protected Csla.IDataPortal<BracketSize> bracketSizePortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<TournamentToTeamList> tournamentToTeamListVM { get; set; } = default!;
        [Inject]
        protected Csla.IDataPortal<TournamentToTeamList> tournamentToTeamListPortal { get; set; } = default!;

        [Inject]
        protected TournamentBracketService tournamentBracketService { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.State.StateManager StateManager { get; set; } = default!;


        [Parameter]
        public Guid Key { get; set; }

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
            await base.OnInitializedAsync();

            // Every page _must_ initialize the state manager
            await StateManager.InitializeAsync();

            await tournamentVM.RefreshAsync(() => tournamentPortal.FetchAsync(Key));

            await gamesListVM.RefreshAsync(() => gamesListPortal.FetchAsync(tournamentVM.Model.MasterTBracketKey));

            await bracketSizeVM.RefreshAsync(() => bracketSizePortal.FetchAsync(tournamentVM.Model.TBracketSizeKey));
            await SetPatternAndTournamentCellCount(bracketSizeVM.Model.Size);

            await CheckAndAddNonexistentGamesInDb(pattern!);

            await gamesListVM.RefreshAsync(() => gamesListPortal.FetchAsync(tournamentVM.Model.MasterTBracketKey));

            await tournamentToTeamListVM.RefreshAsync(() => tournamentToTeamListPortal.FetchAsync(Key));

            await FillTournamentFormDb();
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

        protected virtual async Task FillTournamentFormDb()
        {
            for (int i = 0; i < tournamentCell!.ChildCells.Count; i++)
            {
                await FillRoundByNumber((RoundCell)tournamentCell.ChildCells[i], i + 1, gamesListVM.Model.ToList());
            }
        }

        protected async Task FillRoundByNumber(RoundCell roundCell, int roundNumber, List<Game> gamesOfTournament)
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
                                await SetTeamToTeamCellFromDb(gc, 0, dbGamesOfRound[g].Team1TTeamKey);
                            }

                            if (roundPattern[gc] == 1 || roundPattern[gc] == 2)
                            {
                                await SetTeamToTeamCellFromDb(gc, 1, dbGamesOfRound[g].Team2TTeamKey);
                            }
                        }
                        else
                        {
                            await SetTeamToTeamCellFromDb(gc, 0, dbGamesOfRound[g].Team1TTeamKey);
                            await SetTeamToTeamCellFromDb(gc, 1, dbGamesOfRound[g].Team2TTeamKey);
                        }

                        if (!isIgnoreWinners)
                        {
                            // Setting winner index in gameData
                            await gameVM.RefreshAsync(() => gamePortal.FetchAsync(dbGamesOfRound[g].Key));

                            if (gameVM.Model.WinnerTTeamKey == null)
                            {
                                roundCell.GetGame(gc).Data!.WinnerIndex = -1;
                            }
                            else if (!roundCell.GetGame(gc).ChildCells[0].IsHierarchyCellNullable() && gameVM.Model.WinnerTTeamKey == roundCell.GetGame(gc).GetTeam(0).Data!.DatabaseId)
                            {
                                roundCell.GetGame(gc).Data!.WinnerIndex = 0;
                            }
                            else if (!roundCell.GetGame(gc).ChildCells[1].IsHierarchyCellNullable() && gameVM.Model.WinnerTTeamKey == roundCell.GetGame(gc).GetTeam(1).Data!.DatabaseId)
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
                        FillGameData(roundCell.GetGame(gc).Data!);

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

            async Task SetTeamToTeamCellFromDb(int gameCellIndex, int teamCellIndex, Guid? TeamTKey)
            {
                if (roundCell.GetGame(gameCellIndex).ChildCells[teamCellIndex].IsHierarchyCellNullable())
                {
                    if (TeamTKey != null)
                    {
                        await teamVM.RefreshAsync(() => teamPortal.FetchAsync(TeamTKey));
                        roundCell.GetGame(gameCellIndex).SetChildCell(teamCellIndex, DbTeamToTeamCell(teamVM.Model, Get_TournamentToTeam_By_TTeamKey_FromList((Guid)teamVM.Model.Key!)));
                    }
                }
            }

            void FillGameData(BracketGameData data)
            {
                // Key
                data.DatabaseId = (Guid)gameVM.Model.Key!;

                // Setting score
                data.Score[0] = gameVM.Model.Team1Score;
                data.Score[1] = gameVM.Model.Team2Score;
            }
        }

        protected async Task SaveTournamentInDb()
        {
            // Score
            for (int r = 0; r < tournamentCell!.ChildCells.Count; r++)
            {
                for (int g = 0; g < tournamentCell.GetRound(r).ChildCells.Count; g++)
                {
                    foreach (Game game in gamesListVM.Model)
                    {
                        if (game.RoundNumber == r + 1)
                        {
                            if (game.GameNumber == g + 1)
                            {
                                await gameVM.RefreshAsync(() => gamePortal.FetchAsync(game.Key));

                                if (!tournamentCell.GetRound(r).GetGame(g).ChildCells[0].IsHierarchyCellNullable())
                                {
                                    gameVM.Model.Team1TTeamKey = tournamentCell.GetRound(r).GetGame(g).GetTeam(0).Data!.DatabaseId;

                                    // Score
                                    int? score = tournamentCell.GetRound(r).GetGame(g).Data!.Score[0];
                                    if(score != null)
                                    {
                                        gameVM.Model.Team1Score = score;
                                    }
                                    else
                                    {
                                        gameVM.Model.Team1Score = 0;
                                    }
                                }
                                else
                                {
                                    gameVM.Model.Team1TTeamKey = null;
                                    gameVM.Model.Team1Score = 0;
                                }

                                if (!tournamentCell.GetRound(r).GetGame(g).ChildCells[1].IsHierarchyCellNullable())
                                {
                                    gameVM.Model.Team2TTeamKey = tournamentCell.GetRound(r).GetGame(g).GetTeam(1).Data!.DatabaseId;
                                    
                                    // Score
                                    int? score = tournamentCell.GetRound(r).GetGame(g).Data!.Score[1];
                                    if (score != null)
                                    {
                                        gameVM.Model.Team2Score = score;
                                    }
                                    else
                                    {
                                        gameVM.Model.Team2Score = 0;
                                    }
                                }
                                else
                                {
                                    gameVM.Model.Team2TTeamKey = null;
                                    gameVM.Model.Team2Score = 0;
                                }

                                gameVM.Model.WinnerTTeamKey = GetWinnerId(tournamentCell.GetRound(r).GetGame(g));

                                await gameVM.SaveAsync();
                            }
                        }
                    }
                }
            }

            // Seed
            List<TeamCell> teamCells = tournamentCell.GetAllTeams();
            foreach (TeamCell teamCell in teamCells)
            {
                Get_TournamentToTeam_By_TTeamKey_FromList(teamCell.Data!.DatabaseId).Seed = teamCell.Data!.Seed;
            }

            await tournamentToTeamListVM.SaveAsync();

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

        protected TournamentToTeam Get_TournamentToTeam_By_TTeamKey_FromList(Guid teamKey)
        {
            for (int i = 0; i < tournamentToTeamListVM.Model.Count; i++)
            {
                if (tournamentToTeamListVM.Model[i].TTeamKey == teamKey)
                {
                    return tournamentToTeamListVM.Model[i];
                }
            }

            throw new Exception("Key mismatch." +
                                "\r\nUnable to find TournamentToTeam by TTeamKey in the list by TournamentToTeamList." +
                                $"\r\nTournamentKey: {Key}." +
                                $"\r\nTTeamKey: {teamKey}." );
        }

        protected TeamCell DbTeamToTeamCell(Team team, TournamentToTeam tournamentToTeam)
        {
            BracketTeamData teamData = new BracketTeamData()
            {
                DatabaseId = (Guid)team.Key!,
                TeamName = team.Name,
                Seed = tournamentToTeam.Seed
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
                        List<Game> dbGamesOfRound = gamesListVM.Model.Where(f => f.RoundNumber == r + 1).ToList();
                        dbGamesOfRound = dbGamesOfRound.Where(f => f.GameNumber == g + 1).ToList();

                        if (dbGamesOfRound.Count == 0)
                        {
                            await gameVM.RefreshAsync(() => gamePortal.CreateAsync());

                            gameVM.Model.Key = Guid.NewGuid();
                            gameVM.Model.TBracketKey = tournamentVM.Model.MasterTBracketKey;
                            gameVM.Model.RoundNumber = r + 1;
                            gameVM.Model.GameNumber = g + 1;

                            gameVM.Model.DateTimeStart = DateTime.Now;

                            await gameVM.SaveAsync();
                        }
                        else if (dbGamesOfRound.Count > 1)
                        {
                            throw new Exception("Multiple games with matching game and round numbers for the current bracket were found in the database");
                        }
                    }
                }
            }
        }

        protected async Task CheckAndFillTeamPreviousGameKeysInDB()
        {
            for (int r = 1; r < tournamentCell!.ChildCells.Count; r++)
            {
                for (int g = 0; g < tournamentCell.GetRound(r).ChildCells.Count; g++)
                {
                    // Setting current game model
                    Guid currentKey = tournamentCell.GetRound(r).GetGame(g).Data!.DatabaseId;
                    await gameVM.RefreshAsync(() => gamePortal.FetchAsync(currentKey));

                    if (gameVM.Model != null && tournamentCell.GetRound(r).ChildCells[g] is not NullableHierarchyCell)
                    {
                        Address previousAddress;

                        // Setting previous key 1
                        previousAddress = GetGameCellAddressForWinnerInPreviousRound(new Address() { r, g, 0 });

                        if (tournamentCell.GetRound(previousAddress[0]).ChildCells[previousAddress[1]] is not NullableHierarchyCell)
                        {
                            gameVM.Model.Team1PreviousTGameKey = tournamentCell.GetRound(previousAddress[0]).GetGame(previousAddress[1]).Data!.DatabaseId;
                        }


                        // Setting previous key 2
                        previousAddress = GetGameCellAddressForWinnerInPreviousRound(new Address() { r, g, 1 });

                        if (tournamentCell.GetRound(previousAddress[0]).ChildCells[previousAddress[1]] is not NullableHierarchyCell)
                        {
                            gameVM.Model.Team2PreviousTGameKey = tournamentCell.GetRound(previousAddress[0]).GetGame(previousAddress[1]).Data!.DatabaseId;
                        }

                        // Save
                        await gameVM.SaveAsync();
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
            public Pattern() 
            { }
        }
    }
}
