using Ignyte.MOTB.DataAccess;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using Ignyte.MOTB.DataAccess.Brackets;
using Ignyte.MOTB.DataAccess.Brackets.Models;
using Ignyte.MOTB.DataAccess.Brackets.Query;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class BracketDLGDal : IBracketDal
    {
        private ILogger<BracketDLGDal> _logger;

        /// <summary>
        /// Async fetch of all elements
        /// </summary>
        /// <returns></returns>
        public async Task<List<BracketDTO>> FetchAsync()
        {
            var dbBrackets = await TBracket.SelectAllAsync();
            var result = from dbBracket in dbBrackets
                         select CreateDTOForFetch(dbBracket);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of all elements
        /// </summary>
        /// <returns></returns>
        public List<BracketDTO> Fetch()
        {
            var dbBrackets = TBracket.SelectAll();
            var result = from dbBracket in dbBrackets
                         select CreateDTOForFetch(dbBracket);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<BracketDTO>> FetchAsync(string nameFilter)
        {
            var dbBrackets = await TBracket.SelectByFieldAsync("Name", nameFilter);
            var result = from dbBracket in dbBrackets
                         select CreateDTOForFetch(dbBracket);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<BracketDTO> Fetch(string nameFilter)
        {
            var dbBrackets = TBracket.SelectByField("Name", nameFilter);
            var result = from dbBracket in dbBrackets
                         select CreateDTOForFetch(dbBracket);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<BracketDTO> FetchAsync(Guid key)
        {
            var dbBracket = await TBracket.SelectOneAsync(new TBracketPrimaryKey(key));
            if (dbBracket == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTOForFetch(dbBracket);

            return result;
        }

        /// <summary>
        /// Fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public BracketDTO Fetch(Guid key)
        {
            var dbBracket = TBracket.SelectOne(new TBracketPrimaryKey(key));
            if (dbBracket == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTOForFetch(dbBracket);

            return result;
        }

        /// <summary>
        /// Async paged fetch filtered by predict
        /// </summary>
        /// <param name="bracketListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<BracketListWithTotalCountModel> FetchPagedAsync(
            BracketListQueryPageObject bracketListQueryPageObject)
        {
            if (bracketListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bracketListQueryPageObject.Take <= 0) return new BracketListWithTotalCountModel();

                var predict = CreatePredict(bracketListQueryPageObject);

                var dbBracketTotalCount = await GetCountOverPredictAsync(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = GetSortByWithDirection(bracketListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbBracketTotalCount / (int)bracketListQueryPageObject.Take);

                var pageSize = bracketListQueryPageObject.Take;
                var goToPage = (bracketListQueryPageObject.Take + bracketListQueryPageObject.Skip) /
                               bracketListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbBracketDTOList = await CreateListOverPredictAsync(predict, goToPage, pageSize, sortByWithDirection);

                return new BracketListWithTotalCountModel()
                { TotalCount = dbBracketTotalCount, BracketList = dbBracketDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bracketListQueryPageObject.Take}, pageCountParameter: {bracketListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Paged fetch filtered by predict
        /// </summary>
        /// <param name="bracketListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public BracketListWithTotalCountModel FetchPaged(BracketListQueryPageObject bracketListQueryPageObject)
        {
            if (bracketListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bracketListQueryPageObject.Take <= 0) return new BracketListWithTotalCountModel();

                var predict = CreatePredict(bracketListQueryPageObject);

                var dbBracketTotalCount = GetCountOverPredict(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = GetSortByWithDirection(bracketListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbBracketTotalCount / (int)bracketListQueryPageObject.Take);

                var pageSize = bracketListQueryPageObject.Take;
                var goToPage = (bracketListQueryPageObject.Take + bracketListQueryPageObject.Skip) /
                               bracketListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbBracketDTOList = CreateListOverPredict(predict, goToPage, pageSize, sortByWithDirection);
                return new BracketListWithTotalCountModel()
                { TotalCount = dbBracketTotalCount, BracketList = dbBracketDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bracketListQueryPageObject.Take}, pageCountParameter: {bracketListQueryPageObject.Skip}");
        }


        /// <summary>
        /// Async fetch of total count filtered by predict
        /// </summary>
        /// <param name="bracketListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(BracketListQueryPageObject bracketListQueryPageObject)
        {
            if (bracketListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bracketListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(bracketListQueryPageObject);
                return await GetCountOverPredictAsync(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bracketListQueryPageObject.Take}, pageCountParameter: {bracketListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Fetch of total count filtered by predict
        /// </summary>
        /// <param name="bracketListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(BracketListQueryPageObject bracketListQueryPageObject)
        {
            if (bracketListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bracketListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(bracketListQueryPageObject);
                return GetCountOverPredict(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bracketListQueryPageObject.Take}, pageCountParameter: {bracketListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Async insert
        /// </summary>
        /// <param name="bracket"></param>
        /// <returns></returns>
        public async Task<BracketDTO> InsertAsync(BracketDTO bracket)
        {
            var dbBracket =
                new TBracket()
                {
                    CreatedBy = bracket.CreatedBy,
                    LastUpdatedBy = bracket.LastUpdatedBy,
                    DateTimeCreated = bracket.DateTimeCreated,
                    DateTimeUpdated = bracket.DateTimeUpdated,
                    IsCompleted = bracket.IsCompleted
                };

            await dbBracket.InsertAsync(true);
            bracket.Key = dbBracket.Key;

            return await Task.FromResult(bracket);
        }

        /// <summary>
        /// Async update
        /// </summary>
        /// <param name="bracket"></param>
        /// <returns></returns>
        public async Task<BracketDTO> UpdateAsync(BracketDTO bracket)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();

            try
            {
                if (await TBracket.ExistsAsync(new TBracketPrimaryKey(bracket.Key)))
                {
                    var dbBracket = await TBracket.SelectOneAsync(new TBracketPrimaryKey(bracket.Key));
                    if (dbBracket != null)
                    {
                        dbBracket.CreatedBy = bracket.CreatedBy;
                        dbBracket.DateTimeCreated = bracket.DateTimeCreated;
                        dbBracket.DateTimeUpdated = bracket.DateTimeUpdated;
                        dbBracket.LastUpdatedBy = bracket.LastUpdatedBy;
                        dbBracket.IsCompleted = bracket.IsCompleted;

                        await dbBracket.UpdateAsync();
                    }
                }

                // Validate if bracket is master bracket
                var tournaments = TTournament.SelectAllByForeignKeyMasterTBracketKey(new TBracketPrimaryKey(bracket.Key));
                if (tournaments.Count() == 1)
                {
                    // Recalculate points
                    var calculationResult = await TBracket.RecalculatePoints(bracket.Key ?? Guid.Empty);
                    if (calculationResult > 0)
                    {
                        throw new Exception($"Master bracket point calculation failed. Error code {calculationResult}");
                    }
                }
                else
                {
                    throw new Exception($"Master bracket point calculation failed. For master bracket key '{bracket.Key}' tournament count is {tournaments.Count()}");
                }


                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Bracket {bracket.Key} update failed with {ex.Message}");
            }


            return await Task.FromResult(bracket);
        }

        /// <summary>
        /// Async delete
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TBracket.ExistsAsync(new TBracketPrimaryKey(key)))
            {
                return await TBracket.DeleteAsync(new TBracketPrimaryKey(key));
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        /// Async create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static async Task<List<BracketDTO>> CreateListOverPredictAsync(string predict,
            [DisallowNull] int? goToPage, int? pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TBracket.SelectAllPagedAsync(
                        (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(dbBracket => CreateDTOForFetch(dbBracket)).ToList();
            }
            else
            {
                return (await TBracket.SelectByPredictPagedAsync(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(dbBracket => CreateDTOForFetch(dbBracket)).ToList();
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
        private static List<BracketDTO> CreateListOverPredict(string predict, [DisallowNull] int? goToPage,
            int? pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TBracket.SelectAllPaged((int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(dbBracket => CreateDTOForFetch(dbBracket)).ToList();
            }
            else
            {
                return TBracket.SelectByPredictPaged(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(dbBracket => CreateDTOForFetch(dbBracket)).ToList();
            }
        }

        /// <summary>
        /// Create DTO as separate method
        /// </summary>
        /// <param name="bracket"></param>
        /// <returns></returns>
        private static BracketDTO CreateDTOForFetch(TBracket bracket)
        {
            return new BracketDTO()
            {
                Key = bracket.Key,
                CreatedBy = bracket.CreatedBy,
                LastUpdatedBy = bracket.LastUpdatedBy,
                DateTimeCreated = bracket.DateTimeCreated,
                DateTimeUpdated = bracket.DateTimeUpdated,
                IsCompleted = bracket.IsCompleted
            };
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
                return await TBracket.SelectAllCountAsync();
            }
            else
            {
                return await TBracket.SelectAllCountByPredictAsync(predict);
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
                return TBracket.SelectAllCount();
            }
            else
            {
                return TBracket.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="bracketListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(BracketListQueryPageObject bracketListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(bracketListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{bracketListQueryPageObject.SortBy}]{GetSortDirection(bracketListQueryPageObject.SortDirection)}";
        }

        /// <summary>
        /// Helper method to get sort direction
        /// </summary>
        /// <param name="sortDirection"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        private string GetSortDirection(SortDirection sortDirection) => sortDirection switch
        {
            SortDirection.Ascending => " ASC",
            SortDirection.Descending => " DESC",
            SortDirection.Auto => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(sortDirection), sortDirection, null)
        };

        /// <summary>
        /// Create predict
        /// </summary>
        /// <param name="bracketListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(BracketListQueryPageObject bracketListQueryPageObject)
        {
            //return $"[Name] LIKE '%{settingListQueryPageObject.NameSearchTerm}%' AND [Value] LIKE '%{settingListQueryPageObject.ValueSearchTerm}%' AND [Description] LIKE '%{settingListQueryPageObject.DescriptionSearchTerm}%'";
            return $"[Name] LIKE '%{bracketListQueryPageObject.NameSearchTerm}%'";
        }
    }
}


