using Ignyte.MOTB.DataAccess;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.GroupUserInvites;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Model;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Logging;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GroupUserInviteDLGDal : IGroupUserInviteDal
    {

        private readonly ILogger<CountryDLGDal> _logger;

        public GroupUserInviteDLGDal(ILogger<CountryDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<GroupUserInviteDTO> Fetch()
        {
            var dbGroupUserInvites = TGroupUserInvite.SelectAll();
            var result = dbGroupUserInvites.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<GroupUserInviteDTO>> FetchAsync()
        {
            var dbGroupUserInvites = await TGroupUserInvite.SelectAllAsync();
            var result = dbGroupUserInvites.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<GroupUserInviteDTO> Fetch(string nameFilter)
        {
            var dbGroupUserInvites = TGroupUserInvite.SelectByField("Name", nameFilter);
            var result = dbGroupUserInvites.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<GroupUserInviteDTO>> FetchAsync(string nameFilter)
        {
            var dbGroupUserInvites = await TGroupUserInvite.SelectByFieldAsync("Name", nameFilter);
            var result = dbGroupUserInvites.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public GroupUserInviteDTO Fetch(Guid key)
        {
            var dbGroupUserInvite = TGroupUserInvite.SelectOne(new TGroupUserInvitePrimaryKey(key));
            if (dbGroupUserInvite == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "GroupUserInvite not found");
                throw new DataNotFoundException("GroupUserInvite not found");
            }

            var result = CreateDTO(dbGroupUserInvite);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<GroupUserInviteDTO> FetchAsync(Guid key)
        {
            var dbGroupUserInvite = await TGroupUserInvite.SelectOneAsync(new TGroupUserInvitePrimaryKey(key));
            if (dbGroupUserInvite == null)
            {
                _logger.LogError("FetchAsync(Guid key) failed with {ExceptionObject}", "GroupUserInvite not found");
                throw new DataNotFoundException("GroupUserInvite not found");
            }

            var result = CreateDTO(dbGroupUserInvite);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupUserInviteListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public GroupUserInviteListWithTotalCountModel FetchPaged(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject)
        {
            if (groupUserInviteListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupUserInviteListQueryPageObject.Take <= 0) return new GroupUserInviteListWithTotalCountModel();

                var predict = CreatePredict(groupUserInviteListQueryPageObject);
                var dbGroupUserInviteTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(groupUserInviteListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbGroupUserInviteTotalCount / (int)groupUserInviteListQueryPageObject.Take);

                var pageSize = groupUserInviteListQueryPageObject.Take;
                var goToPage = (groupUserInviteListQueryPageObject.Take + groupUserInviteListQueryPageObject.Skip) /
                               groupUserInviteListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGroupUserInviteDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new GroupUserInviteListWithTotalCountModel()
                    { TotalCount = dbGroupUserInviteTotalCount, GroupUserInviteList = dbGroupUserInviteDTOList };
            }

            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupUserInviteListQueryPageObject.Take}, pageCountParameter: {groupUserInviteListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupUserInviteListQueryPageObject.Take}, pageCountParameter: {groupUserInviteListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupUserInviteListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<GroupUserInviteListWithTotalCountModel> FetchPagedAsync(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject)
        {
            if (groupUserInviteListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupUserInviteListQueryPageObject.Take <= 0) return new GroupUserInviteListWithTotalCountModel();

                var predict = CreatePredict(groupUserInviteListQueryPageObject);

                var dbGroupUserInviteTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(groupUserInviteListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbGroupUserInviteTotalCount / (int)groupUserInviteListQueryPageObject.Take);

                var pageSize = groupUserInviteListQueryPageObject.Take;
                var goToPage = (groupUserInviteListQueryPageObject.Take + groupUserInviteListQueryPageObject.Skip) /
                               groupUserInviteListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGroupUserInviteDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new GroupUserInviteListWithTotalCountModel()
                { TotalCount = dbGroupUserInviteTotalCount, GroupUserInviteList = dbGroupUserInviteDTOList };
            }

            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupUserInviteListQueryPageObject.Take}, pageCountParameter: {groupUserInviteListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupUserInviteListQueryPageObject.Take}, pageCountParameter: {groupUserInviteListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupUserInviteListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject)
        {
            if (groupUserInviteListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupUserInviteListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(groupUserInviteListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupUserInviteListQueryPageObject.Take}, pageCountParameter: {groupUserInviteListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupUserInviteListQueryPageObject.Take}, pageCountParameter: {groupUserInviteListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupUserInviteListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject)
        {
            if (groupUserInviteListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupUserInviteListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(groupUserInviteListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }

            _logger.LogError("FetchPagedTotalCountAsync failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupUserInviteListQueryPageObject.Take}, pageCountParameter: {groupUserInviteListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupUserInviteListQueryPageObject.Take}, pageCountParameter: {groupUserInviteListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupUserInvite"></param>
        /// <returns></returns>
        public async Task<GroupUserInviteDTO> InsertAsync(GroupUserInviteDTO groupUserInvite)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var queryBuilder = new QueryBuilder();
                var queryComponents = queryBuilder.Where(TIdentityUserFields.Email, Operator.Equal, groupUserInvite.Email);
                var dbIdentityUsers = await TIdentityUser.SelectByPredictAsync($"{TIdentityUserFields.Email} = '{groupUserInvite.Email}'");

                switch (dbIdentityUsers.Count)
                {
                    case 0:
                    {
                        var dbGroupUserInvite =
                            new TGroupUserInvite()
                            {
                                Email = groupUserInvite.Email,
                                TGroupKey = groupUserInvite.TGroupKey,
                                CreatedBy = groupUserInvite.CreatedBy,
                            };

                        await dbGroupUserInvite.InsertAsync(true);
                        groupUserInvite.Key = (Guid)dbGroupUserInvite.Key!;
                        break;
                    }
                    case 1:
                    {
                        queryBuilder = new QueryBuilder();
                        queryComponents = queryBuilder.Where(TGroupToUserFields.TGroupKey, Operator.Equal,groupUserInvite.TGroupKey);
                        queryComponents.And(TGroupToUserFields.TIdentityUserId, Operator.Equal, dbIdentityUsers[0].Id!);

                        var dbGroupToUsers = await TGroupToUser.SelectByPredictAsync($"{TGroupToUserFields.TGroupKey} = '{groupUserInvite.TGroupKey}' AND {TGroupToUserFields.TIdentityUserId} = '{dbIdentityUsers[0].Id!}'");

                        if (dbGroupToUsers.Count > 0)
                        {
                            TransactionHelper.RollbackTransaction();
                            _logger.LogError("Insert GroupUserInvite failed with {ExceptionObject}", "User already exists in the group");
                            throw new Exception("User already exists in the group");
                        }
                        var dbGroupUserInvite =
                            new TGroupUserInvite()
                            {
                                Email = groupUserInvite.Email,
                                TGroupKey = groupUserInvite.TGroupKey,
                                CreatedBy = groupUserInvite.CreatedBy,
                                TIdentityUserId = dbIdentityUsers[0].Id
                            };
                        await dbGroupUserInvite.InsertAsync(true);
                        groupUserInvite.Key = (Guid)dbGroupUserInvite.Key!;
                        break;
                    }
                    default:
                        TransactionHelper.RollbackTransaction();
                        _logger.LogError("Insert GroupUserInvite failed with {ExceptionObject}", "Multiple users found with the same email address");
                        throw new Exception("Multiple users found with the same email address");
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert GroupUserInvite failed with {ExceptionObject}", ex);
                throw;
            }
            return await Task.FromResult(groupUserInvite);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupUserInvite"></param>
        /// <returns></returns>
        public async Task<GroupUserInviteDTO> UpdateAsync(GroupUserInviteDTO groupUserInvite)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TGroupUserInvite.ExistsAsync(new TGroupUserInvitePrimaryKey(groupUserInvite.Key)))
                {
                    var dbGroupUserInvite = await TGroupUserInvite.SelectOneAsync(new TGroupUserInvitePrimaryKey(groupUserInvite.Key));
                    if (dbGroupUserInvite != null)
                    {
                        dbGroupUserInvite.IsAccepted = groupUserInvite.IsAccepted;
                        dbGroupUserInvite.DateAccepted = groupUserInvite.DateAccepted;
                        dbGroupUserInvite.LastUpdatedBy = groupUserInvite.LastUpdatedBy;
                        await dbGroupUserInvite.UpdateAsync();
                    }
                }
                
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Update GroupUserInvite failed with {ExceptionObject}", ex);
                throw;
            }
            return await Task.FromResult(groupUserInvite);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TGroupUserInvite.ExistsAsync(new TGroupUserInvitePrimaryKey(key)))
                {
                    return await TGroupUserInvite.DeleteAsync(new TGroupUserInvitePrimaryKey(key));
                }
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete GroupUserInvite failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="groupUserInviteListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(groupUserInviteListQueryPageObject.SortBy)
                ? string.Empty
                : $"{groupUserInviteListQueryPageObject.SortBy}{GetSortDirection(groupUserInviteListQueryPageObject.SortDirection)}";
        }

        /// <summary>
        /// Async get count of elements filtered by predict if exist otherwise get count of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <returns></returns>
        private static async Task<int> GetCountOverPredictAsync(string predict)
        {
            return await TGroupUserInvite.SelectAllCountByPredictAsync(predict);
        }

        /// <summary>
        /// Get count of elements filtered by predict if exist otherwise get count of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <returns></returns>
        private static int GetCountOverPredict(string predict)
        {
            return TGroupUserInvite.SelectAllCountByPredict(predict);
        }

        /// <summary>
        /// Async create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static async Task<List<GroupUserInviteDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            return (await TGroupUserInvite.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                .Select(element => CreateDTO(element))
                .ToList();
        }

        /// <summary>
        /// Create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static List<GroupUserInviteDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            return TGroupUserInvite.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                .Select(element => CreateDTO(element))
                .ToList();
        }

        /// <summary>
        /// Creates a GroupUserInviteDTO from a TGroupUserInvite entity.
        /// </summary>
        /// <param name="r">The TGroupUserInvite entity.</param>
        /// <returns>A new GroupUserInviteDTO instance.</returns>
        private static GroupUserInviteDTO CreateDTO(TGroupUserInvite r)
        {
            return new GroupUserInviteDTO
            {
                Key = (Guid)r.Key,
                Email = r.Email,
                TIdentityUserId = r.TIdentityUserId,
                TGroupKey = r.TGroupKey,
                InvitationDate = (DateTime)r.InvitationDate,
                IsAccepted = (bool)r.IsAccepted,
                DateAccepted = r.DateAccepted,
                TotalNumber = r.TotalNumber ?? 1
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
        /// <param name="groupUserInviteListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject)
        {
            var predict = string.Empty;
            if (!groupUserInviteListQueryPageObject.GroupSearchTerm.Equals(Guid.Empty) && groupUserInviteListQueryPageObject.GroupSearchTerm != null)
            {
                var dbWhere =
                    $"{TGroupUserInviteFields.TGroupKey} = '{groupUserInviteListQueryPageObject.GroupSearchTerm}'";
                predict = AppendCondition(predict, dbWhere);
            }
            return predict;
        }
    }
}

