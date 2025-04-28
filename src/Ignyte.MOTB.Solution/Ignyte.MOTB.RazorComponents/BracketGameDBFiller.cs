using Ignyte.MOTB.RazorComponents.TournamentBracket;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;

namespace Ignyte.MOTB.RazorComponents
{
    public class BracketGameDBFiller
    {
        Csla.IDataPortal<BusinessLayer.Games.GameList> gameListPortal { get; set; }
        Csla.Blazor.ViewModel<BusinessLayer.Games.GameList> gameListVM { get; set; }

        Csla.IDataPortal<BusinessLayer.Games.Game> gamePortal { get; set; }
        Csla.Blazor.ViewModel<BusinessLayer.Games.Game> gameVM { get; set; }

        public BracketGameDBFiller
            (
                Csla.IDataPortal<BusinessLayer.Games.GameList> gameListPortal,
                Csla.Blazor.ViewModel<BusinessLayer.Games.GameList> gameListVM,
                Csla.IDataPortal<BusinessLayer.Games.Game> gamePortal,
                Csla.Blazor.ViewModel<BusinessLayer.Games.Game> gameVM
            )
        {
            this.gameListPortal = gameListPortal;
            this.gameListVM = gameListVM;
            this.gamePortal = gamePortal;
            this.gameVM = gameVM;
        }


        public async Task CheckAndAddNonexistentGamesInDb(Guid bracketKey, BracketTypeEnum bracketType)
        {
            // Fill games
            await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(bracketKey));

            if (bracketType == BracketTypeEnum.Teams4)
            {
                await CheckAndAddGameInDb(0, 2);
                await CheckAndAddGameInDb(1, 1);
            }
            else if (bracketType == BracketTypeEnum.Teams8)
            {
                await CheckAndAddGameInDb(0, 4);
                await CheckAndAddGameInDb(1, 2);
                await CheckAndAddGameInDb(2, 1);
            }
            else if (bracketType == BracketTypeEnum.Teams12)
            {
                await CheckAndAddGameInDb(0, 4);
                await CheckAndAddGameInDb(1, 4);
                await CheckAndAddGameInDb(2, 2);
                await CheckAndAddGameInDb(3, 1);
            }
            else if (bracketType == BracketTypeEnum.Teams16)
            {
                await CheckAndAddGameInDb(0, 8);
                await CheckAndAddGameInDb(1, 4);
                await CheckAndAddGameInDb(2, 2);
                await CheckAndAddGameInDb(3, 1);
            }
            else if (bracketType == BracketTypeEnum.Teams16_8plus4plus4)
            {
                await CheckAndAddGameInDb(0, 4);
                await CheckAndAddGameInDb(1, 4);
                await CheckAndAddGameInDb(2, 4);
                await CheckAndAddGameInDb(3, 2);
                await CheckAndAddGameInDb(4, 1);

            }
            else if (bracketType == BracketTypeEnum.Teams32)
            {
                await CheckAndAddGameInDb(0, 16);
                await CheckAndAddGameInDb(1, 8);
                await CheckAndAddGameInDb(2, 4);
                await CheckAndAddGameInDb(3, 2);
                await CheckAndAddGameInDb(4, 1);
            }
            else if (bracketType == BracketTypeEnum.Teams64)
            {
                await CheckAndAddGameInDb(0, 32);
                await CheckAndAddGameInDb(1, 16);
                await CheckAndAddGameInDb(2, 8);
                await CheckAndAddGameInDb(3, 4);
                await CheckAndAddGameInDb(4, 2);
                await CheckAndAddGameInDb(5, 1);
            }
            else if (bracketType == BracketTypeEnum.Teams128)
            {
                await CheckAndAddGameInDb(0, 64);
                await CheckAndAddGameInDb(1, 32);
                await CheckAndAddGameInDb(2, 16);
                await CheckAndAddGameInDb(3, 8);
                await CheckAndAddGameInDb(4, 4);
                await CheckAndAddGameInDb(5, 2);
                await CheckAndAddGameInDb(6, 1);
            }
            else
            {
                throw new NotImplementedException();
            }

            // Add PreviewsGamesKeys
            await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(bracketKey));

            TournamentCell tournamentCell = TournamentBracketLeftToRightV2.GetPreparedHierarchyTournamentCell(bracketType, true);
            FillKeysInGameCells(tournamentCell);

            for (int r = 1; r < tournamentCell.ChildCells.Count; r++)
            {
                for (int gc = 0, g = 0; gc < tournamentCell.ChildCells[r].ChildCells.Count; gc++)
                {
                    if (!tournamentCell!.ChildCells[r].ChildCells[gc].IsHierarchyCellNullable())
                    {
                        BusinessLayer.Games.Game game = gameListVM.Model.First(game => game!.RoundNumber == r + 1 && game!.GameNumber == g + 1);

                        if (!tournamentCell.ChildCells[r - 1].ChildCells[GetPreviousGameCellIndex1(gc)].IsHierarchyCellNullable())
                        {
                            game!.Team1PreviousTGameKey = tournamentCell.GetRound(r - 1).GetGame(GetPreviousGameCellIndex1(gc)).Data!.DatabaseId;
                        }

                        if (!tournamentCell.ChildCells[r - 1].ChildCells[GetPreviousGameCellIndex2(gc)].IsHierarchyCellNullable())
                        {
                            game!.Team2PreviousTGameKey = tournamentCell.GetRound(r - 1).GetGame(GetPreviousGameCellIndex2(gc)).Data!.DatabaseId;
                        }

                        g++;
                    }
                }
            }

            await gameListVM.SaveAsync();

            #region Methods

            async Task CheckAndAddGameInDb(int roundIndex, int gameCount)
            {
                // Add Game
                for (int g = 0; g < gameCount; g++)
                {
                    BusinessLayer.Games.Game? game = gameListVM.Model.FirstOrDefault(g => g!.RoundNumber == (roundIndex + 1), null);

                    if (game == null)
                    {
                        await gameVM.RefreshAsync(() => gamePortal.CreateAsync());

                        gameVM.Model.Key = Guid.NewGuid();
                        gameVM.Model.TBracketKey = bracketKey;
                        gameVM.Model.RoundNumber = roundIndex + 1;
                        gameVM.Model.GameNumber = g + 1;

                        gameVM.Model.DateTimeStart = DateTime.Now;

                        await gameVM.SaveAsync();
                        game = gameVM.Model;
                    }
                }
            }

            int GetPreviousGameCellIndex1(int gameNumber)
            {
                return ((gameNumber + 1) * 2) - 2;
            }

            int GetPreviousGameCellIndex2(int gameNumber)
            {
                return ((gameNumber + 1) * 2) - 1;
            }

            #endregion
        }

        void FillKeysInGameCells(TournamentCell tournamentCell)
        {
            for (int r = 0; r < tournamentCell.ChildCells.Count; r++)
            {
                for (int gc = 0, gn = 1; gc < tournamentCell.ChildCells[r].ChildCells.Count; gc++)
                {
                    if (!tournamentCell!.ChildCells[r].ChildCells[gc].IsHierarchyCellNullable())
                    {
                        BusinessLayer.Games.Game game = gameListVM.Model.First(game => game!.RoundNumber == r + 1 && game!.GameNumber == gn);

                        tournamentCell.GetRound(r).GetGame(gc).Data!.DatabaseId = (Guid)game!.Key!;

                        gn++;
                    }
                }
            }
        }
    }
}