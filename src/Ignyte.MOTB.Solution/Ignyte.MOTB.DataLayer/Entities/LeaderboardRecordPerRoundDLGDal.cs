using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Model;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class LeaderboardRecordPerRoundDLGDal : ILeaderboardRecordPerRoundDal
    {
        private readonly ILogger<LeaderboardRecordPerRoundDLGDal> _logger;

        public LeaderboardRecordPerRoundDLGDal(ILogger<LeaderboardRecordPerRoundDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<LeaderboardRecordPerRoundDTO> Fetch()
        {
            var dbLeaderboardRecordPerRounds = TLeaderboardRecordPerRound.SelectAll();
            var result = dbLeaderboardRecordPerRounds.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<LeaderboardRecordPerRoundDTO> Fetch(string nameFilter)
        {
            var dbLeaderboardRecordPerRounds = TLeaderboardRecordPerRound.SelectByField("Name", nameFilter);
            var result = dbLeaderboardRecordPerRounds.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<LeaderboardRecordPerRoundDTO>> FetchAsync()
        {
            var dbLeaderboardRecordPerRounds = await TLeaderboardRecordPerRound.SelectAllAsync();
            var result = dbLeaderboardRecordPerRounds.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<LeaderboardRecordPerRoundDTO>> FetchAsync(string nameFilter)
        {
            var dbLeaderboardRecordPerRounds = await TLeaderboardRecordPerRound.SelectByFieldAsync("Name", nameFilter);
            var result = dbLeaderboardRecordPerRounds.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<LeaderboardRecordPerRoundDTO> FetchAsync(Guid key)
        {
            var dbLeaderboardRecordPerRound = await TLeaderboardRecordPerRound.SelectOneAsync(new TLeaderboardRecordPerRoundPrimaryKey(key));
            if (dbLeaderboardRecordPerRound == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "LeaderboardRecordPerRound not found");
                throw new DataNotFoundException("LeaderboardRecordPerRound not found");
            }

            var result = CreateDTO(dbLeaderboardRecordPerRound);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public LeaderboardRecordPerRoundDTO Fetch(Guid key)
        {
            var dbLeaderboardRecordPerRound = TLeaderboardRecordPerRound.SelectOne(new TLeaderboardRecordPerRoundPrimaryKey(key));
            if (dbLeaderboardRecordPerRound == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "LeaderboardRecordPerRound not found");
                throw new DataNotFoundException("LeaderboardRecordPerRound not found");
            }

            var result = CreateDTO(dbLeaderboardRecordPerRound);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="leaderboardRecordPerRoundListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public LeaderboardRecordPerRoundListWithTotalCountModel FetchPaged(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject)
        {
            if (leaderboardRecordPerRoundListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (leaderboardRecordPerRoundListQueryPageObject.Take <= 0) return new LeaderboardRecordPerRoundListWithTotalCountModel();

                var predict = CreatePredict(leaderboardRecordPerRoundListQueryPageObject);
                var dbLeaderboardRecordPerRoundTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(leaderboardRecordPerRoundListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbLeaderboardRecordPerRoundTotalCount / (int)leaderboardRecordPerRoundListQueryPageObject.Take);

                var pageSize = leaderboardRecordPerRoundListQueryPageObject.Take;
                var goToPage = (leaderboardRecordPerRoundListQueryPageObject.Take + leaderboardRecordPerRoundListQueryPageObject.Skip) /
                               leaderboardRecordPerRoundListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbLeaderboardRecordPerRoundDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new LeaderboardRecordPerRoundListWithTotalCountModel()
                { TotalCount = dbLeaderboardRecordPerRoundTotalCount, LeaderboardRecordPerRoundList = dbLeaderboardRecordPerRoundDTOList };
            }
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardRecordPerRoundListQueryPageObject.Take}, pageCountParameter: {leaderboardRecordPerRoundListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardRecordPerRoundListQueryPageObject.Take}, pageCountParameter: {leaderboardRecordPerRoundListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="leaderboardRecordPerRoundListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<LeaderboardRecordPerRoundListWithTotalCountModel> FetchPagedAsync(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject)
        {
            if (leaderboardRecordPerRoundListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (leaderboardRecordPerRoundListQueryPageObject.Take <= 0) return new LeaderboardRecordPerRoundListWithTotalCountModel();

                var predict = CreatePredict(leaderboardRecordPerRoundListQueryPageObject);

                var dbLeaderboardRecordPerRoundTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(leaderboardRecordPerRoundListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbLeaderboardRecordPerRoundTotalCount / (int)leaderboardRecordPerRoundListQueryPageObject.Take);

                var pageSize = leaderboardRecordPerRoundListQueryPageObject.Take;
                var goToPage = (leaderboardRecordPerRoundListQueryPageObject.Take + leaderboardRecordPerRoundListQueryPageObject.Skip) /
                               leaderboardRecordPerRoundListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbLeaderboardRecordPerRoundDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new LeaderboardRecordPerRoundListWithTotalCountModel()
                { TotalCount = dbLeaderboardRecordPerRoundTotalCount, LeaderboardRecordPerRoundList = dbLeaderboardRecordPerRoundDTOList };
            }

            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardRecordPerRoundListQueryPageObject.Take}, pageCountParameter: {leaderboardRecordPerRoundListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardRecordPerRoundListQueryPageObject.Take}, pageCountParameter: {leaderboardRecordPerRoundListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="leaderboardRecordPerRoundListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject)
        {
            if (leaderboardRecordPerRoundListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (leaderboardRecordPerRoundListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(leaderboardRecordPerRoundListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardRecordPerRoundListQueryPageObject.Take}, pageCountParameter: {leaderboardRecordPerRoundListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardRecordPerRoundListQueryPageObject.Take}, pageCountParameter: {leaderboardRecordPerRoundListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="leaderboardRecordPerRoundListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject)
        {
            if (leaderboardRecordPerRoundListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (leaderboardRecordPerRoundListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(leaderboardRecordPerRoundListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardRecordPerRoundListQueryPageObject.Take}, pageCountParameter: {leaderboardRecordPerRoundListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardRecordPerRoundListQueryPageObject.Take}, pageCountParameter: {leaderboardRecordPerRoundListQueryPageObject.Skip}");
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="leaderboardRecordPerRound"></param>
        ///// <returns></returns>
        //public async Task<LeaderboardRecordPerRoundDTO> InsertAsync(LeaderboardRecordPerRoundDTO leaderboardRecordPerRound)
        //{
        //    TransactionHelper.BeginTransaction();

        //    try
        //    {
        //        var dbLeaderboardRecordPerRound =
        //            new TLeaderboardRecordPerRound()
        //            {
        //                TLeaderboardRecordKey = leaderboardRecordPerRound.LeaderboardKey ?? Guid.Empty,
        //                Round = leaderboardRecordPerRound.Round,
        //                Points = leaderboardRecordPerRound.Points,
        //                Position = leaderboardRecordPerRound.Position,
        //                PossiblePoints = leaderboardRecordPerRound.PossiblePoints,
        //                CreatedBy = leaderboardRecordPerRound.CreatedBy
        //            };

        //        await dbLeaderboardRecordPerRound.InsertAsync(true);
        //        leaderboardRecordPerRound.Key = dbLeaderboardRecordPerRound.Key;

        //        TransactionHelper.CommitTransaction();
        //    }
        //    catch (Exception ex)
        //    {
        //        TransactionHelper.RollbackTransaction();
        //        _logger.LogError("Insert LeaderboardRecordPerRound failed with {ExceptionObject}", ex);
        //        throw ex;
        //    }
        //    return await Task.FromResult(leaderboardRecordPerRound);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="leaderboardRecordPerRound"></param>
        ///// <returns></returns>
        //public async Task<LeaderboardRecordPerRoundDTO> UpdateAsync(LeaderboardRecordPerRoundDTO leaderboardRecordPerRound)
        //{
        //    // Begin the transaction context
        //    TransactionHelper.BeginTransaction();
        //    try
        //    {
        //        if (await TLeaderboardRecordPerRound.ExistsAsync(new TLeaderboardRecordPerRoundPrimaryKey(leaderboardRecordPerRound.Key)))
        //        {
        //            var dbLeaderboardRecordPerRound = await TLeaderboardRecordPerRound.SelectOneAsync(new TLeaderboardRecordPerRoundPrimaryKey(leaderboardRecordPerRound.Key));
        //            if (dbLeaderboardRecordPerRound != null)
        //            {

        //                dbLeaderboardRecordPerRound.TLeaderboardRecordKey = leaderboardRecordPerRound.LeaderboardKey ?? Guid.Empty;
        //                dbLeaderboardRecordPerRound.Round = leaderboardRecordPerRound.Round;
        //                dbLeaderboardRecordPerRound.Points = leaderboardRecordPerRound.Points;
        //                dbLeaderboardRecordPerRound.Position = leaderboardRecordPerRound.Position;
        //                dbLeaderboardRecordPerRound.PossiblePoints = leaderboardRecordPerRound.PossiblePoints;
        //                dbLeaderboardRecordPerRound.LastUpdatedBy = leaderboardRecordPerRound.LastUpdatedBy;
        //                await dbLeaderboardRecordPerRound.UpdateAsync();
        //            }
        //        }

        //        TransactionHelper.CommitTransaction();
        //    }
        //    catch (Exception ex)
        //    {
        //        // Rollback is automatic if scope.Complete() is not called
        //        TransactionHelper.RollbackTransaction();
        //        _logger.LogError($"Update LeaderboardRecordPerRound failed with {ex}");
        //        throw;
        //    }
        //    return await Task.FromResult(leaderboardRecordPerRound);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="key"></param>
        ///// <returns></returns>
        //public async Task<bool> DeleteAsync(Guid key)
        //{
        //    // Begin the transaction context
        //    TransactionHelper.BeginTransaction();
        //    try
        //    {
        //        if (await TLeaderboardRecordPerRound.ExistsAsync(new TLeaderboardRecordPerRoundPrimaryKey(key)))
        //        {
        //            return await TLeaderboardRecordPerRound.DeleteAsync(new TLeaderboardRecordPerRoundPrimaryKey(key));
        //        }
        //        TransactionHelper.CommitTransaction();
        //    }
        //    catch (Exception ex)
        //    {
        //        // Rollback is automatic if scope.Complete() is not called
        //        TransactionHelper.RollbackTransaction();
        //        _logger.LogError($"Delete LeaderboardRecordPerRound failed with {ex}");
        //        throw;
        //    }

        //    return await Task.FromResult(false);
        //}

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="leaderboardRecordPerRoundListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(leaderboardRecordPerRoundListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{leaderboardRecordPerRoundListQueryPageObject.SortBy}]{GetSortDirection(leaderboardRecordPerRoundListQueryPageObject.SortDirection)}";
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
                return await TLeaderboardRecordPerRound.SelectAllCountAsync();
            }
            else
            {
                return await TLeaderboardRecordPerRound.SelectAllCountByPredictAsync(predict);
            }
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
                return TLeaderboardRecordPerRound.SelectAllCount();
            }
            else
            {
                return TLeaderboardRecordPerRound.SelectAllCountByPredict(predict);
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
        private static async Task<List<LeaderboardRecordPerRoundDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TLeaderboardRecordPerRound.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TLeaderboardRecordPerRound.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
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
        private static List<LeaderboardRecordPerRoundDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TLeaderboardRecordPerRound.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TLeaderboardRecordPerRound.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a LeaderboardRecordPerRoundDTO from a TLeaderboardRecordPerRound entity.
        /// </summary>
        /// <param name="r">The TLeaderboardRecordPerRound entity.</param>
        /// <returns>A new LeaderboardRecordPerRoundDTO instance.</returns>
        private static LeaderboardRecordPerRoundDTO CreateDTO(TLeaderboardRecordPerRound r)
        {
            return new LeaderboardRecordPerRoundDTO
            {
                Key = r.Key ?? Guid.Empty,
                LeaderboardKey = r.TLeaderboardRecordKey,
                Round = r.Round ?? 0,
                Points = r.Points ?? 0,
                Position = r.Position ?? 0,
                PossiblePoints = r.PossiblePoints ?? 0
            };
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
        /// <param name="leaderboardRecordPerRoundListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject)
        {
            var predict = string.Empty;

            if (leaderboardRecordPerRoundListQueryPageObject.TLeaderboardRecordKeySearchTerm != Guid.Empty)
            {
                var dbWhere = $"{TLeaderboardRecordPerRoundFields.TLeaderboardRecordKey} IN ('{leaderboardRecordPerRoundListQueryPageObject.TLeaderboardRecordKeySearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            return predict;
        }
    }
}

