using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Model;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Query;
using Ignyte.MOTB.DataLayer.Other;

using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataLayer.Extensions;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GroupToTournamentViewDLGDal : IGroupToTournamentViewDal
    {
        private readonly ILogger<GroupToTournamentViewDLGDal> _logger;

        public GroupToTournamentViewDLGDal(ILogger<GroupToTournamentViewDLGDal> logger)
        {
            _logger = logger;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<GroupToTournamentViewDTO> Fetch()
        {
            var dbGroupToTournamentViews = VGroupToTournamentView.SelectAll();
            var result = dbGroupToTournamentViews.Select(CreateDTO);
            return result
                .OrderByDescending(element => element.IsOfficial)
                .ThenByDescending(element => element.TournamentDateTimeStart)
                .ToList();
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<GroupToTournamentViewDTO>> FetchAsync()
        {
            var dbGroupToTournamentViews = await VGroupToTournamentView.SelectAllAsync();
            var result = dbGroupToTournamentViews.Select(CreateDTO);
            return result
                .OrderByDescending(element => element.IsOfficial)
                .ThenByDescending(element => element.TournamentDateTimeStart)
                .ToList();
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<GroupToTournamentViewDTO> Fetch(string nameFilter)
        {
            var dbGroupToTournamentViews = VGroupToTournamentView.SelectByField("Name", nameFilter);
            var result = dbGroupToTournamentViews.Select(CreateDTO);
            return result
                .OrderByDescending(element => element.IsOfficial)
                .ThenByDescending(element => element.TournamentDateTimeStart)
                .ToList();
        }		 		
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<GroupToTournamentViewDTO>> FetchAsync(string nameFilter)
        {
            var dbGroupToTournamentViews = await VGroupToTournamentView.SelectByFieldAsync("Name", nameFilter);
            var result = dbGroupToTournamentViews.Select(CreateDTO);
            return result
                .OrderByDescending(element => element.IsOfficial)
                .ThenByDescending(element => element.TournamentDateTimeStart)
                .ToList();
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public GroupToTournamentViewDTO Fetch(Guid key)
        {
            var dbGroupToTournamentView = VGroupToTournamentView.SelectOne(new VGroupToTournamentViewPrimaryKey(key));
            if (dbGroupToTournamentView == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "GroupToTournamentView not found");
                throw new DataNotFoundException("GroupToTournamentView not found");
            }
            
            var result = CreateDTO(dbGroupToTournamentView);

            return result;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<GroupToTournamentViewDTO> FetchAsync(Guid key)
        {
            var dbGroupToTournamentView = await VGroupToTournamentView.SelectOneAsync(new VGroupToTournamentViewPrimaryKey(key));
            if (dbGroupToTournamentView == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "GroupToTournamentView not found");
                throw new DataNotFoundException("GroupToTournamentView not found");
            }
            
            var result = CreateDTO(dbGroupToTournamentView);

            return result;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public GroupToTournamentViewListWithTotalCountModel FetchPaged(GroupToTournamentViewListQueryPageObject queryPageObject)
        {
            if (queryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (queryPageObject.Take <= 0) return new GroupToTournamentViewListWithTotalCountModel();

                var predict = CreatePredict(queryPageObject);
                var dbGroupToTournamentViewTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(queryPageObject);

                // Calculate total pages
                var totalPages =
                        (int)Math.Ceiling((double)dbGroupToTournamentViewTotalCount / (int)queryPageObject.Take);

                var pageSize = queryPageObject.Take;
                var goToPage = (queryPageObject.Take + queryPageObject.Skip) /
                               queryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGroupToTournamentViewDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new GroupToTournamentViewListWithTotalCountModel()
                { TotalCount = dbGroupToTournamentViewTotalCount, GroupToTournamentViewList = dbGroupToTournamentViewDTOList };
            }
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {queryPageObject.Take}, pageCountParameter: {queryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {queryPageObject.Take}, pageCountParameter: {queryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<GroupToTournamentViewListWithTotalCountModel> FetchPagedAsync(GroupToTournamentViewListQueryPageObject queryPageObject)
        {
            if (queryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (queryPageObject.Take <= 0) return new GroupToTournamentViewListWithTotalCountModel();

                var predict = CreatePredict(queryPageObject);

                var dbGroupToTournamentViewTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(queryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbGroupToTournamentViewTotalCount / (int)queryPageObject.Take);

                var pageSize = queryPageObject.Take;
                var goToPage = (queryPageObject.Take + queryPageObject.Skip) /
                               queryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGroupToTournamentViewDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new GroupToTournamentViewListWithTotalCountModel()
                { TotalCount = dbGroupToTournamentViewTotalCount, GroupToTournamentViewList = dbGroupToTournamentViewDTOList };
            }
            
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {queryPageObject.Take}, pageCountParameter: {queryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {queryPageObject.Take}, pageCountParameter: {queryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(GroupToTournamentViewListQueryPageObject queryPageObject)
        {
            if (queryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (queryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(queryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {queryPageObject.Take}, pageCountParameter: {queryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {queryPageObject.Take}, pageCountParameter: {queryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(GroupToTournamentViewListQueryPageObject queryPageObject)
        {
            if (queryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (queryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(queryPageObject);

                return await GetCountOverPredictAsync(predict);
            }
            
            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {queryPageObject.Take}, pageCountParameter: {queryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {queryPageObject.Take}, pageCountParameter: {queryPageObject.Skip}");
        }


        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="groupToTournamentViewListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(GroupToTournamentViewListQueryPageObject groupToTournamentViewListQueryPageObject)
        {
            if (string.IsNullOrWhiteSpace(groupToTournamentViewListQueryPageObject.SortBy))
            {
                return "[IsOfficial] DESC, [TournamentDateTimeStart] DESC";
            }
            else
            {
                return
                    $"[IsOfficial] DESC, [{groupToTournamentViewListQueryPageObject.SortBy}]{GetSortDirection(groupToTournamentViewListQueryPageObject.SortDirection)}, [TournamentDateTimeStart] DESC";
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
                return VGroupToTournamentView.SelectAllCount();
            }
            else
            {
                return VGroupToTournamentView.SelectAllCountByPredict(predict);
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
                return await VGroupToTournamentView.SelectAllCountAsync();
            }
            else
            { 
                return await VGroupToTournamentView.SelectAllCountByPredictAsync(predict);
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
        private static List<GroupToTournamentViewDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return VGroupToTournamentView.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(CreateDTO)
                    .ToList();
            }
            else
            {
                return VGroupToTournamentView.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(CreateDTO)
                    .ToList();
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
        private static async Task<List<GroupToTournamentViewDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await VGroupToTournamentView.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(CreateDTO)
                    .ToList();
            }
            else
            {
                return (await VGroupToTournamentView.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(CreateDTO)
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a GroupToTournamentViewDTO from a VGroupToTournamentView entity.
        /// </summary>
        /// <param name="r">The VGroupToTournamentView entity.</param>
        /// <returns>A new GroupToTournamentViewDTO instance.</returns>
        private static GroupToTournamentViewDTO CreateDTO(VGroupToTournamentView r)
        {
            return new GroupToTournamentViewDTO
            {
                Key = r.Key,
                GroupName = r.GroupName,
                TournamentName = r.TournamentName,
                Players = r.Players,
                TotalEntries = r.TotalEntries,
                IsOfficial = r.IsOfficial,
                IsPublic = r.IsPublic,
                IsSystem = r.IsSystem,
                TournamentDateTimeStart = r.TournamentDateTimeStart,
                TGroupKey = r.TGroupKey,
                TTournamentKey = r.TTournamentKey,
                TGameTypeKey = r.TGameTypeKey,
                TMessageBoard = r.TMessageBoard,
                MaxEntriesPerPlayer = r.MaxEntriesPerPlayer,
                IncludesPrizePool = r.IncludesPrizePool,
                EntryPaymentMethod = r.EntryPaymentMethod,
                EntryPrice = r.EntryPrice,
                IsTournamentStarted = r.IsTournamentStarted,
                GameTypeName = r.GameTypeName ?? string.Empty,
                LeaderTIdentityUserId = r.LeaderTIdentityUserId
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
            return string.IsNullOrEmpty(predict) ?  $"({condition})" : $"{predict} AND ({condition})";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(GroupToTournamentViewListQueryPageObject queryPageObject)
        {
            var predict = string.Empty;

            if (!queryPageObject.GroupNameSearchTerm.IsNullOrEmpty())
            {
                var dbWhere =
                    $"[{VGroupToTournamentViewFields.GroupName}] LIKE '%{queryPageObject.GroupNameSearchTerm}%'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (!queryPageObject.TournamentNameSearchTerm.IsNullOrEmpty())
            {
                var dbWhere =
                    $"[{VGroupToTournamentViewFields.TournamentName}] LIKE '%{queryPageObject.TournamentNameSearchTerm}%'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.GameTypeKeySearchTerm != Guid.Empty)
            {
                var dbWhere = $"[{VGroupToTournamentViewFields.TGameTypeKey}] IN ('{queryPageObject.GameTypeKeySearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }


            if (queryPageObject.GroupIsOfficialSearchTerm != null)
            {
                var dbWhere =
                    $"[{VGroupToTournamentViewFields.IsOfficial}] = '{queryPageObject.GroupIsOfficialSearchTerm}'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.GroupIsSystemSearchTerm!= null)
            {
                var dbWhere =
                    $"[{VGroupToTournamentViewFields.IsSystem}] = '{queryPageObject.GroupIsSystemSearchTerm}'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.GroupIsPublicSearchTerm != null)
            {
                if (queryPageObject.CurrentUserIdSearchTerm != null && queryPageObject.CurrentUserIdSearchTerm != Guid.Empty)
                {
                    // Show public groups OR private groups where the user is a member or the leader
                    var dbWhere =
                        $"([{VGroupToTournamentViewFields.IsPublic}] = '{queryPageObject.GroupIsPublicSearchTerm}' OR " +
                        $"[{VGroupToTournamentViewFields.TGroupKey}] IN " +
                        $"(SELECT [{TGroupToUserFields.TGroupKey}] FROM {TGroupToUser.TableName} " +
                        $"WHERE [{TGroupToUserFields.TIdentityUserId}] = '{queryPageObject.CurrentUserIdSearchTerm}') OR " +
                        $"[{VGroupToTournamentViewFields.LeaderTIdentityUserId}] = '{queryPageObject.CurrentUserIdSearchTerm}')";
                    predict = AppendCondition(predict, dbWhere);
                }
                else
                {
                    var dbWhere =
                        $"[{VGroupToTournamentViewFields.IsPublic}] = '{queryPageObject.GroupIsPublicSearchTerm}'";
                    predict = AppendCondition(predict, dbWhere);
                }
            }

            if (queryPageObject.TournamentKeySearchTerm != Guid.Empty)
            {
                var dbWhere =
                    $"[{VGroupToTournamentViewFields.TTournamentKey}] IN ('{queryPageObject.TournamentKeySearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.GroupKeySearchTerm != Guid.Empty)
            {
                var dbWhere = $"[{VGroupToTournamentViewFields.TGroupKey}] IN ('{queryPageObject.GroupKeySearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }


            var isNotFinishedOperator = queryPageObject.TournamentIsNotFinished.GetValueOrDefault() ? ">" : "<";
            if (queryPageObject.TournamentIsNotFinished != null)
            {
                var dbWhere =
                    $"[{VGroupToTournamentViewFields.TTournamentKey}] IN (SELECT [{TTournamentFields.Key}] FROM {TTournament.TableName} " +
                    $"WHERE [{TTournamentFields.DateTimeEnd}] {isNotFinishedOperator} '{DateTime.Now.ToSqlString()}')";
                predict = AppendCondition(predict, dbWhere);
            }

            var isNotStartedOperator = queryPageObject.TournamentIsNotStarted.GetValueOrDefault() ? ">" : "<";
            if (queryPageObject.TournamentIsNotStarted != null)
            {
                var dbWhere =
                    $"[{VGroupToTournamentViewFields.TTournamentKey}] IN (SELECT [{TTournamentFields.Key}] FROM {TTournament.TableName} " +
                    $"WHERE [{TTournamentFields.DateTimeStart}] {isNotStartedOperator} '{DateTime.Now.ToSqlString()}')";
                predict = AppendCondition(predict, dbWhere);
            }
            return predict;
        }
    }
}

