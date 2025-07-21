using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.Games.Model;
using Ignyte.MOTB.DataAccess.Games.Query;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;

using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GameDLGDal : IGameDal
    {
        private readonly ILogger<GameDLGDal> _logger;

        public GameDLGDal(ILogger<GameDLGDal> logger)
        {
            _logger = logger;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<GameDTO> FetchAsync(Guid key)
        {
            var tGame = await TGame.SelectOneAsync(new TGamePrimaryKey(key));
            if (tGame != null)
            {
                var gameDTO = await CreateDTOAsync(tGame);
                return gameDTO;
            }
            else
            {
                throw new DataNotFoundException($"Game with key \"{key}\" not found");
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bracketKey"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<List<GameDTO>> FetchListAsync(Guid bracketKey)
        {
            var gameDTOs = new List<GameDTO>();
            var tGames = await TGame.SelectByFieldAsync("TBracketKey", bracketKey);

            foreach (TGame tGame in tGames)
            {
                if (tGame != null)
                {
                    var gameDTO = await CreateDTOAsync(tGame);
                    gameDTOs.Add(gameDTO);
                }
                else
                {
                    throw new DataNotFoundException($"Game with key \"{tGame.Key}\" not found");
                }
            }

            return gameDTOs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public GameListWithTotalCountModel FetchPaged(GameListQueryPageObject gameListQueryPageObject)
        {
            if (gameListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (gameListQueryPageObject.Take <= 0) return new GameListWithTotalCountModel();

                var predict = CreatePredict(gameListQueryPageObject);
                var dbGameTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(gameListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbGameTotalCount / (int)gameListQueryPageObject.Take);

                var pageSize = gameListQueryPageObject.Take;
                var goToPage = (gameListQueryPageObject.Take + gameListQueryPageObject.Skip) /
                               gameListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGameDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new GameListWithTotalCountModel()
                { TotalCount = dbGameTotalCount, GameList = dbGameDTOList };
            }
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {gameListQueryPageObject.Take}, pageCountParameter: {gameListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {gameListQueryPageObject.Take}, pageCountParameter: {gameListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<GameListWithTotalCountModel> FetchPagedAsync(GameListQueryPageObject gameListQueryPageObject)
        {
            if (gameListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (gameListQueryPageObject.Take <= 0) return new GameListWithTotalCountModel();

                var predict = CreatePredict(gameListQueryPageObject);

                var dbGameTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(gameListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbGameTotalCount / (int)gameListQueryPageObject.Take);

                var pageSize = gameListQueryPageObject.Take;
                var goToPage = (gameListQueryPageObject.Take + gameListQueryPageObject.Skip) /
                               gameListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGameDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new GameListWithTotalCountModel()
                { TotalCount = dbGameTotalCount, GameList = dbGameDTOList };
            }

            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {gameListQueryPageObject.Take}, pageCountParameter: {gameListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {gameListQueryPageObject.Take}, pageCountParameter: {gameListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(GameListQueryPageObject gameListQueryPageObject)
        {
            if (gameListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (gameListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(gameListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {gameListQueryPageObject.Take}, pageCountParameter: {gameListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {gameListQueryPageObject.Take}, pageCountParameter: {gameListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(GameListQueryPageObject gameListQueryPageObject)
        {
            if (gameListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (gameListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(gameListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {gameListQueryPageObject.Take}, pageCountParameter: {gameListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {gameListQueryPageObject.Take}, pageCountParameter: {gameListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameDTO"></param>
        /// <returns></returns>
        public async Task<GameDTO> UpdateAsync(GameDTO gameDTO)
        {
            if (await TGame.ExistsAsync(new TGamePrimaryKey(gameDTO.Key)))
            {
                TGame tGame = await TGame.SelectOneAsync(new TGamePrimaryKey(gameDTO.Key));

                if (tGame != null)
                {
                    var isGameUpdated = IsGameUpdated(tGame, gameDTO);
                    if (isGameUpdated)
                    {
                        // Game should be marked is updated only if there are any change on the properties

                        tGame.TBracketKey = gameDTO.TBracketKey;
                        tGame.Team1TTeamKey = gameDTO.Team1TTeamKey;
                        tGame.Team1PreviousTGameKey = gameDTO.Team1PreviousTGameKey;
                        tGame.Team2TTeamKey = gameDTO.Team2TTeamKey;
                        tGame.Team2PreviousTGameKey = gameDTO.Team2PreviousTGameKey;
                        tGame.WinnerTTeamKey = gameDTO.WinnerTTeamKey;
                        tGame.Team1Score = gameDTO.Team1Score;
                        tGame.Team2Score = gameDTO.Team2Score;
                        tGame.DateTimeStart = gameDTO.DateTimeStart;
                        tGame.RoundNumber = gameDTO.RoundNumber;
                        tGame.GameNumber = gameDTO.GameNumber;
                        tGame.DateLastUpdated = gameDTO.DateLastUpdated;

                        await tGame.UpdateAsync();
                    }
                }
            }

            return await Task.FromResult(gameDTO);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tGame"></param>
        /// <param name="gameDTO"></param>
        /// <returns></returns>
        private bool IsGameUpdated(TGame tGame, GameDTO gameDTO)
        {
            var result = (tGame.TBracketKey != gameDTO.TBracketKey) ||
                        (tGame.Team1TTeamKey != gameDTO.Team1TTeamKey) ||
                        (tGame.Team1PreviousTGameKey != gameDTO.Team1PreviousTGameKey) ||
                        (tGame.Team2TTeamKey != gameDTO.Team2TTeamKey) ||
                        (tGame.Team2PreviousTGameKey != gameDTO.Team2PreviousTGameKey) ||
                        (tGame.WinnerTTeamKey != gameDTO.WinnerTTeamKey) ||
                        (tGame.Team1Score != gameDTO.Team1Score) ||
                        (tGame.Team2Score != gameDTO.Team2Score) ||
                        (tGame.DateTimeStart != gameDTO.DateTimeStart) ||
                        (tGame.RoundNumber != gameDTO.RoundNumber) ||
                        (tGame.GameNumber != gameDTO.GameNumber);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameDTO"></param>
        /// <returns></returns>
        public async Task<GameDTO> InsertAsync(GameDTO gameDTO)
        {
            try
            {
                TGame tGame = new TGame()
                {
                    //Key = gameDTO.Key,
                    TBracketKey = gameDTO.TBracketKey,
                    Team1TTeamKey = gameDTO.Team1TTeamKey,
                    Team1PreviousTGameKey = gameDTO.Team1PreviousTGameKey,
                    Team2TTeamKey = gameDTO.Team2TTeamKey,
                    Team2PreviousTGameKey = gameDTO.Team2PreviousTGameKey,
                    WinnerTTeamKey = gameDTO.WinnerTTeamKey,
                    Team1Score = gameDTO.Team1Score,
                    Team2Score = gameDTO.Team2Score,
                    DateTimeStart = gameDTO.DateTimeStart,
                    RoundNumber = gameDTO.RoundNumber,
                    GameNumber = gameDTO.GameNumber,
                    DateLastUpdated = gameDTO.DateLastUpdated
                };
                await tGame.InsertAsync(true);

                gameDTO.Key = tGame.Key;
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                throw;
            }

            return await Task.FromResult(gameDTO);
        }

        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TGame.ExistsAsync(new TGamePrimaryKey(key)))
            {
                return await TGame.DeleteAsync(new TGamePrimaryKey(key));
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tGame"></param>
        /// <returns></returns>
        private static GameDTO CreateDTO(TGame tGame)
        {
            TTeam? tTeam1 = tGame.Team1TTeamKey != null
                ? TTeam.SelectOne(new TTeamPrimaryKey(tGame.Team1TTeamKey))
                : null;
            TTeam? tTeam2 = tGame.Team2TTeamKey != null
                ? TTeam.SelectOne(new TTeamPrimaryKey(tGame.Team2TTeamKey))
                : null;

            GameDTO gameDTO = new GameDTO()
            {
                Key = tGame.Key,
                TBracketKey = tGame.TBracketKey,
                Team1TTeamKey = tGame.Team1TTeamKey,
                Team1PreviousTGameKey = tGame.Team1PreviousTGameKey,
                Team2TTeamKey = tGame.Team2TTeamKey,
                Team2PreviousTGameKey = tGame.Team2PreviousTGameKey,
                WinnerTTeamKey = tGame.WinnerTTeamKey,
                Team1Score = tGame.Team1Score,
                Team2Score = tGame.Team2Score,
                DateTimeStart = tGame.DateTimeStart,
                RoundNumber = tGame.RoundNumber,
                GameNumber = tGame.GameNumber,
                Team1Name = tTeam1?.Name,
                Team2Name = tTeam2?.Name,
                DateLastUpdated = tGame.DateLastUpdated
            };
            return gameDTO;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tGame"></param>
        /// <returns></returns>
        private static async Task<GameDTO> CreateDTOAsync(TGame tGame)
        {
            TTeam? tTeam1 = tGame.Team1TTeamKey != null
                ? await TTeam.SelectOneAsync(new TTeamPrimaryKey(tGame.Team1TTeamKey))
                : null;
            TTeam? tTeam2 = tGame.Team2TTeamKey != null
                ? await TTeam.SelectOneAsync(new TTeamPrimaryKey(tGame.Team2TTeamKey))
                : null;

            GameDTO gameDTO = new GameDTO()
            {
                Key = tGame.Key,
                TBracketKey = tGame.TBracketKey,
                Team1TTeamKey = tGame.Team1TTeamKey,
                Team1PreviousTGameKey = tGame.Team1PreviousTGameKey,
                Team2TTeamKey = tGame.Team2TTeamKey,
                Team2PreviousTGameKey = tGame.Team2PreviousTGameKey,
                WinnerTTeamKey = tGame.WinnerTTeamKey,
                Team1Score = tGame.Team1Score,
                Team2Score = tGame.Team2Score,
                DateTimeStart = tGame.DateTimeStart,
                RoundNumber = tGame.RoundNumber,
                GameNumber = tGame.GameNumber,
                Team1Name = tTeam1?.Name,
                Team2Name = tTeam2?.Name,
                DateLastUpdated = tGame.DateLastUpdated
            };
            return gameDTO;
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="gameListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(GameListQueryPageObject gameListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(gameListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{gameListQueryPageObject.SortBy}]{GetSortDirection(gameListQueryPageObject.SortDirection)}";
        }

        /// <summary>
        /// Get count of elements filtered by predict if exist otherwise get count of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <returns></returns>
        private static int GetCountOverPredict(string predict)
        {
            if (predict.IsNullOrEmpty())
            {
                return TGame.SelectAllCount();
            }
            else
            {
                return TGame.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Async get count of elements filtered by predict if exist otherwise get count of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <returns></returns>
        private static async Task<int> GetCountOverPredictAsync(string predict)
        {
            if (predict.IsNullOrEmpty())
            {
                return await TGame.SelectAllCountAsync();
            }
            else
            {
                return await TGame.SelectAllCountByPredictAsync(predict);
            }
        }

        /// <summary>
        /// Create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static List<GameDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TGame.SelectAllPaged(goToPage, pageSize, sortByWithDirection).Select(CreateDTO).ToList();
            }
            else
            {
                return TGame.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(CreateDTO).ToList();
            }
        }

        /// <summary>
        /// Async create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static async Task<List<GameDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TGame.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection)).Select(CreateDTO).ToList();
            }
            else
            {
                return (await TGame.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection)).Select(CreateDTO).ToList();
            }
        }

        // Helper method to map SortDirection enum to SQL direction string
        private string GetSortDirection(SortDirection sortDirection) => sortDirection switch
        {
            SortDirection.Ascending => " ASC",
            SortDirection.Descending => " DESC",
            SortDirection.Auto => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(sortDirection), sortDirection, null)
        };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        private static string AppendCondition(string predict, string condition)
        {
            return string.IsNullOrEmpty(predict) ? $"({condition})" : $"{predict} AND ({condition})";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(GameListQueryPageObject queryPageObject)
        {
            var predict = string.Empty;

            if (queryPageObject.MasterBracketKeySearchTerm != Guid.Empty)
            {
                var dbWhere = $"{TGameFields.TBracketKey} IN ('{queryPageObject.MasterBracketKeySearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.RoundNumberSearchTerm > 0)
            {
                var dbWhere = $"({TGameFields.RoundNumber} = {queryPageObject.RoundNumberSearchTerm})";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.GameNumberSearchTerm > 0)
            {
                var dbWhere = $"({TGameFields.GameNumber} = {queryPageObject.GameNumberSearchTerm})";
                predict = AppendCondition(predict, dbWhere);
            }

            return predict;
        }
    }
}
