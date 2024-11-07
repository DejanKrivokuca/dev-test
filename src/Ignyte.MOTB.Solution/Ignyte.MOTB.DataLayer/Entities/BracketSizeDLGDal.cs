using Ignyte.MOTB.DataAccess;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.BracketSizes;
using Ignyte.MOTB.DataAccess.BracketSizes.Model;
using Ignyte.MOTB.DataAccess.BracketSizes.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class BracketSizeDLGDal : IBracketSizeDal
    {
        /// <summary>
        /// Async fetch of all elements
        /// </summary>
        /// <returns></returns>
        public async Task<List<BracketSizeDTO>> FetchAsync()
        {
            var dbBracketSizes = await TBracketSize.SelectAllAsync();
            var result = from dbBracketSize in dbBracketSizes
                select CreateDTOForFetch(dbBracketSize);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of all elements
        /// </summary>
        /// <returns></returns>
        public List<BracketSizeDTO> Fetch()
        {
            var dbBracketSizes = TBracketSize.SelectAll();
            var result = from dbBracketSize in dbBracketSizes
                select CreateDTOForFetch(dbBracketSize);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<BracketSizeDTO>> FetchAsync(string nameFilter)
        {
            var dbBracketSizes = await TBracketSize.SelectByFieldAsync("Name", nameFilter);
            var result = from dbBracketSize in dbBracketSizes
                select CreateDTOForFetch(dbBracketSize);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<BracketSizeDTO> Fetch(string nameFilter)
        {
            var dbBracketSizes = TBracketSize.SelectByField("Name", nameFilter);
            var result = from dbBracketSize in dbBracketSizes
                select CreateDTOForFetch(dbBracketSize);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<BracketSizeDTO> FetchAsync(Guid key)
        {
            var dbBracketSize = await TBracketSize.SelectOneAsync(new TBracketSizePrimaryKey(key));
            if (dbBracketSize == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTOForFetch(dbBracketSize);

            return result;
        }

        /// <summary>
        /// Fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public BracketSizeDTO Fetch(Guid key)
        {
            var dbBracketSize = TBracketSize.SelectOne(new TBracketSizePrimaryKey(key));
            if (dbBracketSize == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTOForFetch(dbBracketSize);

            return result;
        }

        /// <summary>
        /// Async paged fetch filtered by predict
        /// </summary>
        /// <param name="bracketSizeListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<BracketSizeListWithTotalCountModel> FetchPagedAsync(BracketSizeListQueryPageObject bracketSizeListQueryPageObject)
        {
            if (bracketSizeListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bracketSizeListQueryPageObject.Take <= 0) return new BracketSizeListWithTotalCountModel();

                var predict = CreatePredict(bracketSizeListQueryPageObject);
                
                var dbBracketSizeTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(bracketSizeListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbBracketSizeTotalCount / (int)bracketSizeListQueryPageObject.Take);

                var pageSize = bracketSizeListQueryPageObject.Take;
                var goToPage = (bracketSizeListQueryPageObject.Take + bracketSizeListQueryPageObject.Skip) /
                               bracketSizeListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }
				
				var dbBracketSizeDTOList = await CreateListOverPredictAsync(predict, goToPage, pageSize, sortByWithDirection);

                return new BracketSizeListWithTotalCountModel()
                    { TotalCount = dbBracketSizeTotalCount, BracketSizeList = dbBracketSizeDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bracketSizeListQueryPageObject.Take}, pageCountParameter: {bracketSizeListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Paged fetch filtered by predict
        /// </summary>
        /// <param name="bracketSizeListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public BracketSizeListWithTotalCountModel FetchPaged(BracketSizeListQueryPageObject bracketSizeListQueryPageObject)
        {
            if (bracketSizeListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bracketSizeListQueryPageObject.Take <= 0) return new BracketSizeListWithTotalCountModel();

                var predict = CreatePredict(bracketSizeListQueryPageObject);
                var dbBracketSizeTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(bracketSizeListQueryPageObject); 

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbBracketSizeTotalCount / (int)bracketSizeListQueryPageObject.Take);

                var pageSize = bracketSizeListQueryPageObject.Take;
                var goToPage = (bracketSizeListQueryPageObject.Take + bracketSizeListQueryPageObject.Skip) /
                               bracketSizeListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }
				
				var dbBracketSizeDTOList = CreateListOverPredict(predict, goToPage, pageSize, sortByWithDirection);

                return new BracketSizeListWithTotalCountModel()
                    { TotalCount = dbBracketSizeTotalCount, BracketSizeList = dbBracketSizeDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bracketSizeListQueryPageObject.Take}, pageCountParameter: {bracketSizeListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Async fetch of total count filtered by predict
        /// </summary>
        /// <param name="bracketSizeListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(BracketSizeListQueryPageObject bracketSizeListQueryPageObject)
        {
            if (bracketSizeListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bracketSizeListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(bracketSizeListQueryPageObject);
                return await GetCountOverPredictAsync(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bracketSizeListQueryPageObject.Take}, pageCountParameter: {bracketSizeListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Fetch of total count filtered by predict
        /// </summary>
        /// <param name="bracketSizeListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(BracketSizeListQueryPageObject bracketSizeListQueryPageObject)
        {
            if (bracketSizeListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {   
                if (bracketSizeListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(bracketSizeListQueryPageObject);
                return GetCountOverPredict(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bracketSizeListQueryPageObject.Take}, pageCountParameter: {bracketSizeListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Async insert
        /// </summary>
        /// <param name="bracketSize"></param>
        /// <returns></returns>
        public async Task<BracketSizeDTO> InsertAsync(BracketSizeDTO bracketSize)
        {
            var dbBracketSize = new TBracketSize()
            {
                Size = bracketSize.Size
            };
            await dbBracketSize.InsertAsync(true);
            bracketSize.Key = dbBracketSize.Key;

            return await Task.FromResult(bracketSize);
        }

        /// <summary>
        /// Async update
        /// </summary>
        /// <param name="bracketSize"></param>
        /// <returns></returns>
        public async Task<BracketSizeDTO> UpdateAsync(BracketSizeDTO bracketSize)
        {
            if (await TBracketSize.ExistsAsync(new TBracketSizePrimaryKey(bracketSize.Key)))
            {
                var dbBracketSize = await TBracketSize
                    .SelectOneAsync(new TBracketSizePrimaryKey(bracketSize.Key));

                if (dbBracketSize != null)
                {
                    dbBracketSize.Size = bracketSize.Size;

                    await dbBracketSize.UpdateAsync();
                }
            }
            return await Task.FromResult(bracketSize);
        }

        /// <summary>
        /// Async delete
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TBracketSize.ExistsAsync(new TBracketSizePrimaryKey(key)))
            {
                return await TBracketSize.DeleteAsync(new TBracketSizePrimaryKey(key));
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
        private static async Task<List<BracketSizeDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int? goToPage, int? pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TBracketSize
                        .SelectAllPagedAsync((int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(dbBracketSize => CreateDTOForFetch(dbBracketSize))
                    .ToList();	
            }
            else
            {
                return (await TBracketSize
                        .SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(dbBracketSize => CreateDTOForFetch(dbBracketSize))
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
        private static List<BracketSizeDTO> CreateListOverPredict(string predict, [DisallowNull] int? goToPage, int? pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TBracketSize
                    .SelectAllPaged((int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(dbBracketSize => CreateDTOForFetch(dbBracketSize))
                    .ToList();	
            }
            else
            {
                return TBracketSize
                    .SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(dbBracketSize => CreateDTOForFetch(dbBracketSize))
                    .ToList();
            }
        }

        /// <summary>
        /// Create DTO as separate method
        /// </summary>
        /// <param name="dbBracketSize"></param>
        /// <returns></returns>
        private static BracketSizeDTO CreateDTOForFetch(TBracketSize dbBracketSize)
        {
            return new BracketSizeDTO()
            {
                Key = dbBracketSize.Key,
                Size = dbBracketSize.Size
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
                return await TBracketSize.SelectAllCountAsync();
            }
            else
            { 
                return await TBracketSize.SelectAllCountByPredictAsync(predict);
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
                return TBracketSize.SelectAllCount();
            }
            else
            {
                return TBracketSize.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="bracketSizeListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(BracketSizeListQueryPageObject bracketSizeListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(bracketSizeListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{bracketSizeListQueryPageObject.SortBy}]{GetSortDirection(bracketSizeListQueryPageObject.SortDirection)}";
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
        /// 
        /// </summary>
        /// <param name="bracketSizeListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(BracketSizeListQueryPageObject bracketSizeListQueryPageObject)
        {
			// $"[Name] LIKE '%{bracketSizeListQueryPageObject.NameSearchTerm}%' AND [Value] LIKE '%{bracketSizeListQueryPageObject.ValueSearchTerm}%' AND [Description] LIKE '%{bracketSizeListQueryPageObject.DescriptionSearchTerm}%'";
            return $"";
        }
    }
}

