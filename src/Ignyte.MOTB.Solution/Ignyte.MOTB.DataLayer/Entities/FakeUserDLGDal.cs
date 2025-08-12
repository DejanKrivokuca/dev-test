using Ignyte.MOTB.DataAccess;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.FakeUsers;
using Ignyte.MOTB.DataAccess.FakeUsers.Model;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Logging;
using Ignyte.MOTB.DataAccess.Entries.Query;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class FakeUserDLGDal : IFakeUserDal
    {
        private readonly ILogger<FakeUserDLGDal> _logger;

        public FakeUserDLGDal(ILogger<FakeUserDLGDal> logger)
        {
            _logger = logger;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<FakeUserDTO> Fetch()
        {
            var dbFakeUsers = TFakeUser.SelectAll();
            var result = dbFakeUsers.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<FakeUserDTO>> FetchAsync()
        {
            var dbFakeUsers = await TFakeUser.SelectAllAsync();
            var result = dbFakeUsers.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<FakeUserDTO> Fetch(string nameFilter)
        {
            var dbFakeUsers = TFakeUser.SelectByField("Name", nameFilter);
            var result = dbFakeUsers.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<FakeUserDTO>> FetchAsync(string nameFilter)
        {
            var dbFakeUsers = await TFakeUser.SelectByFieldAsync("Name", nameFilter);
            var result = dbFakeUsers.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public FakeUserDTO Fetch(Guid key)
        {
            var dbFakeUser = TFakeUser.SelectOne(new TFakeUserPrimaryKey(key));
            if (dbFakeUser == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "FakeUser not found");
                throw new DataNotFoundException("FakeUser not found");
            }
            
            var result = CreateDTO(dbFakeUser);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<FakeUserDTO> FetchAsync(Guid key)
        {
            var dbFakeUser = await TFakeUser.SelectOneAsync(new TFakeUserPrimaryKey(key));
            if (dbFakeUser == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "FakeUser not found");
                throw new DataNotFoundException("FakeUser not found");
            }
            
            var result = CreateDTO(dbFakeUser);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fakeUserListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public FakeUserListWithTotalCountModel FetchPaged(FakeUserListQueryPageObject fakeUserListQueryPageObject)
        {
            if (fakeUserListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (fakeUserListQueryPageObject.Take <= 0) return new FakeUserListWithTotalCountModel();

                var predict = CreatePredict(fakeUserListQueryPageObject);
                var dbFakeUserTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(fakeUserListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbFakeUserTotalCount / (int)fakeUserListQueryPageObject.Take);

                var pageSize = fakeUserListQueryPageObject.Take;
                var goToPage = (fakeUserListQueryPageObject.Take + fakeUserListQueryPageObject.Skip) /
                               fakeUserListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbFakeUserDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new FakeUserListWithTotalCountModel()
                { TotalCount = dbFakeUserTotalCount, FakeUserList = dbFakeUserDTOList };
            }
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fakeUserListQueryPageObject.Take}, pageCountParameter: {fakeUserListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fakeUserListQueryPageObject.Take}, pageCountParameter: {fakeUserListQueryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fakeUserListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<FakeUserListWithTotalCountModel> FetchPagedAsync(FakeUserListQueryPageObject fakeUserListQueryPageObject)
        {
            if (fakeUserListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (fakeUserListQueryPageObject.Take <= 0) return new FakeUserListWithTotalCountModel();

                var predict = CreatePredict(fakeUserListQueryPageObject);

                var dbFakeUserTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(fakeUserListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbFakeUserTotalCount / (int)fakeUserListQueryPageObject.Take);

                var pageSize = fakeUserListQueryPageObject.Take;
                var goToPage = (fakeUserListQueryPageObject.Take + fakeUserListQueryPageObject.Skip) /
                               fakeUserListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbFakeUserDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new FakeUserListWithTotalCountModel()
                { TotalCount = dbFakeUserTotalCount, FakeUserList = dbFakeUserDTOList };
            }
            
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fakeUserListQueryPageObject.Take}, pageCountParameter: {fakeUserListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fakeUserListQueryPageObject.Take}, pageCountParameter: {fakeUserListQueryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fakeUserListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(FakeUserListQueryPageObject fakeUserListQueryPageObject)
        {
            if (fakeUserListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (fakeUserListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(fakeUserListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fakeUserListQueryPageObject.Take}, pageCountParameter: {fakeUserListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fakeUserListQueryPageObject.Take}, pageCountParameter: {fakeUserListQueryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fakeUserListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(FakeUserListQueryPageObject fakeUserListQueryPageObject)
        {
            if (fakeUserListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (fakeUserListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(fakeUserListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }
            
            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fakeUserListQueryPageObject.Take}, pageCountParameter: {fakeUserListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fakeUserListQueryPageObject.Take}, pageCountParameter: {fakeUserListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fakeUser"></param>
        /// <returns></returns>
        public async Task<FakeUserDTO> InsertAsync(FakeUserDTO fakeUser)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbFakeUser =
                    new TFakeUser()
                    {
                        FirstName = fakeUser.FirstName,
                        LastName = fakeUser.LastName,
                        Email = fakeUser.Email,
                        Username = fakeUser.Username,
                        StreetAddress1 = fakeUser.StreetAddress1,
                        StreetAddress2 = fakeUser.StreetAddress2,
                        City = fakeUser.City,
                        ZipPostalCode = fakeUser.ZipPostalCode,
                        CreatedBy = fakeUser.CreatedBy
                    };

                await dbFakeUser.InsertAsync(true);
                fakeUser.Key = dbFakeUser.Key!.Value;
                
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert FakeUser failed with {ExceptionObject}", ex);
                throw;
            }
            return await Task.FromResult(fakeUser);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fakeUser"></param>
        /// <returns></returns>
        public async Task<FakeUserDTO> UpdateAsync(FakeUserDTO fakeUser)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TFakeUser.ExistsAsync(new TFakeUserPrimaryKey(fakeUser.Key)))
                {
                    var dbFakeUser = await TFakeUser.SelectOneAsync(new TFakeUserPrimaryKey(fakeUser.Key));
                    if (dbFakeUser != null)
                    {
                        dbFakeUser.FirstName = fakeUser.FirstName;
                        dbFakeUser.LastName = fakeUser.LastName;
                        dbFakeUser.Email = fakeUser.Email;
                        dbFakeUser.Username = fakeUser.Username;
                        dbFakeUser.StreetAddress1 = fakeUser.StreetAddress1;
                        dbFakeUser.StreetAddress2 = fakeUser.StreetAddress2;
                        dbFakeUser.City = fakeUser.City;
                        dbFakeUser.ZipPostalCode = fakeUser.ZipPostalCode;
                        dbFakeUser.LastUpdatedBy = fakeUser.LastUpdatedBy;
                        await dbFakeUser.UpdateAsync();
                    }
                }
                
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update FakeUser failed with {ex}");
                throw;
            }
            return await Task.FromResult(fakeUser);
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
                if (await TFakeUser.ExistsAsync(new TFakeUserPrimaryKey(key)))
                {
                    return await TFakeUser.DeleteAsync(new TFakeUserPrimaryKey(key));
                }
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Delete FakeUser failed with {ex}");
                throw;
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="fakeUserListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(FakeUserListQueryPageObject fakeUserListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(fakeUserListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{fakeUserListQueryPageObject.SortBy}]{GetSortDirection(fakeUserListQueryPageObject.SortDirection)}";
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
                return await TFakeUser.SelectAllCountAsync();
            }
            else
            { 
                return await TFakeUser.SelectAllCountByPredictAsync(predict);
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
                return TFakeUser.SelectAllCount();
            }
            else
            {
                return TFakeUser.SelectAllCountByPredict(predict);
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
        private static async Task<List<FakeUserDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TFakeUser.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TFakeUser.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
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
        private static List<FakeUserDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TFakeUser.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TFakeUser.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a FakeUserDTO from a TFakeUser entity.
        /// </summary>
        /// <param name="r">The TFakeUser entity.</param>
        /// <returns>A new FakeUserDTO instance.</returns>
        private static FakeUserDTO CreateDTO(TFakeUser r)
        {
            return new FakeUserDTO
            {
                Key = r.Key!.Value,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Username = r.Username,
                Email = r.Email,
                StreetAddress1 = r.StreetAddress1,
                StreetAddress2 = r.StreetAddress2,
                City = r.City,
                ZipPostalCode = r.ZipPostalCode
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
        /// <param name="fakeUserListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(FakeUserListQueryPageObject fakeUserListQueryPageObject)
        {

            var predict = string.Empty;

            if (!fakeUserListQueryPageObject.UsernameSearchTerm.IsNullOrEmpty())
            {
                var dbUsernamesWhere = $"{TFakeUserFields.Username} LIKE '%{fakeUserListQueryPageObject.UsernameSearchTerm}%'";
                predict = AppendCondition(predict, dbUsernamesWhere);
            }

            if (!fakeUserListQueryPageObject.EmailSearchTerm.IsNullOrEmpty())
            {
                var dbEmailsWhere = $"{TFakeUserFields.Email} LIKE '%{fakeUserListQueryPageObject.EmailSearchTerm}%'";
                predict = AppendCondition(predict, dbEmailsWhere);
            }

            return predict;
        }
    }
}

