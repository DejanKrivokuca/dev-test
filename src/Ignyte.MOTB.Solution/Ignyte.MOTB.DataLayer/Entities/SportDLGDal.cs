using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Sports;
using Ignyte.MOTB.DataAccess.Sports.Model;
using Ignyte.MOTB.DataAccess.Sports.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class SportDLGDal : ISportDal
    {
        /// <summary>
        /// Async fetch of all elements
        /// </summary>
        /// <returns></returns>
        public async Task<List<SportDTO>> FetchAsync()
        {

            var dbSports = await TSport.SelectAllAsync();
            var result = from dbSport in dbSports
                select CreateDTOForFetch(dbSport);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of all elements
        /// </summary>
        /// <returns></returns>
        public List<SportDTO> Fetch()
        {
            var dbSports = TSport.SelectAll();
            var result = from dbSport in dbSports
                select CreateDTOForFetch(dbSport);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<SportDTO>> FetchAsync(string nameFilter)
        {
            var dbSports = await TSport.SelectByFieldAsync("Name", nameFilter);
            var result = from dbSport in dbSports
                select CreateDTOForFetch(dbSport);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<SportDTO> Fetch(string nameFilter)
        {
            var dbSports = TSport.SelectByField("Name", nameFilter);
            var result = from dbSport in dbSports
                select CreateDTOForFetch(dbSport);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<SportDTO> FetchAsync(Guid key)
        {
            var dbSport = await TSport.SelectOneAsync(new TSportPrimaryKey(key));
            if (dbSport == null)
                throw new DataNotFoundException("Project");
            var result =  CreateDTOForFetch(dbSport);

            return result;
        }

        /// <summary>
        /// Fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public SportDTO Fetch(Guid key)
        {
            var dbSport = TSport.SelectOne(new TSportPrimaryKey(key));
            if (dbSport == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTOForFetch(dbSport);

            return result;
        }

        /// <summary>
        /// Async paged fetch filtered by predict
        /// </summary>
        /// <param name="sportListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<SportListWithTotalCountModel> FetchPagedAsync(SportListQueryPageObject sportListQueryPageObject)
        {
            if (sportListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (sportListQueryPageObject.Take <= 0) return new SportListWithTotalCountModel();

                var predict = CreatePredict(sportListQueryPageObject);

                var dbSportTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(sportListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbSportTotalCount / (int)sportListQueryPageObject.Take);

                var pageSize = sportListQueryPageObject.Take;
                var goToPage = (sportListQueryPageObject.Take + sportListQueryPageObject.Skip) /
                               sportListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                List<SportDTO> dbSportDTOList =
                    await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new SportListWithTotalCountModel()
                    { TotalCount = dbSportTotalCount, SportList = dbSportDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {sportListQueryPageObject.Take}, pageCountParameter: {sportListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Paged fetch filtered by predict
        /// </summary>
        /// <param name="sportListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public SportListWithTotalCountModel FetchPaged(SportListQueryPageObject sportListQueryPageObject)
        {
            if (sportListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (sportListQueryPageObject.Take <= 0) return new SportListWithTotalCountModel();

                var predict = CreatePredict(sportListQueryPageObject);
                var dbSportTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(sportListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbSportTotalCount / (int)sportListQueryPageObject.Take);

                var pageSize = sportListQueryPageObject.Take;
                var goToPage = (sportListQueryPageObject.Take + sportListQueryPageObject.Skip) /
                               sportListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                List<SportDTO> dbSportDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new SportListWithTotalCountModel()
                    { TotalCount = dbSportTotalCount, SportList = dbSportDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {sportListQueryPageObject.Take}, pageCountParameter: {sportListQueryPageObject.Skip}");
        }


        /// <summary>
        /// Async fetch of total count filtered by predict
        /// </summary>
        /// <param name="sportListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(SportListQueryPageObject sportListQueryPageObject)
        {
            if (sportListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (sportListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(sportListQueryPageObject);
                return await GetCountOverPredictAsync(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {sportListQueryPageObject.Take}, pageCountParameter: {sportListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Fetch of total count filtered by predict
        /// </summary>
        /// <param name="sportListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(SportListQueryPageObject sportListQueryPageObject)
        {
            if (sportListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {   
                if (sportListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(sportListQueryPageObject);
                return GetCountOverPredict(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {sportListQueryPageObject.Take}, pageCountParameter: {sportListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Async insert
        /// </summary>
        /// <param name="sport"></param>
        /// <returns></returns>
        public async Task<SportDTO> InsertAsync(SportDTO sport)
        {
            var dbSport = new TSport()
            {
                Name = sport.Name,
                IsActive = sport.IsActive
            };
            await dbSport.InsertAsync(true);
            sport.Key = dbSport.Key;

            return await Task.FromResult(sport);
        }

        /// <summary>
        /// Async update
        /// </summary>
        /// <param name="sport"></param>
        /// <returns></returns>
        public async Task<SportDTO> UpdateAsync(SportDTO sport)
        {
            if (await TSport.ExistsAsync(new TSportPrimaryKey(sport.Key)))
            {
                var dbSport = await TSport.SelectOneAsync(new TSportPrimaryKey(sport.Key));
                if (dbSport != null)
                {
                    dbSport.Name = sport.Name;
                    dbSport.IsActive = sport.IsActive;

                    await dbSport.UpdateAsync();
                }
            }
            return await Task.FromResult(sport);
        }

        /// <summary>
        /// Async delete
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TSport.ExistsAsync(new TSportPrimaryKey(key)))
            {
                return await TSport.DeleteAsync(new TSportPrimaryKey(key));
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
        private static async Task<List<SportDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TSport.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(dbSport => CreateDTOForFetch(dbSport))
                    .ToList();
            }
            else
            {
                return (await TSport.SelectByPredictPagedAsync(predict, goToPage, pageSize, sortByWithDirection))
                    .Select(dbSport => CreateDTOForFetch(dbSport))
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
        private static List<SportDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage,
            int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TSport.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(dbSport => CreateDTOForFetch(dbSport))
                    .ToList();
            }
            else
            {
                return TSport.SelectByPredictPaged(predict, goToPage, pageSize, sortByWithDirection)
                    .Select(dbSport => CreateDTOForFetch(dbSport))
                    .ToList();
            }
        }

        /// <summary>
        /// Create DTO as separate method
        /// </summary>
        /// <param name="sport"></param>
        /// <returns></returns>
        private static SportDTO CreateDTOForFetch(TSport sport)
        {
            return new SportDTO()
            {
                Key = sport.Key,
                Name = sport.Name,
                IsActive = sport.IsActive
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
                return await TSport.SelectAllCountAsync();
            }
            else
            {
                return await TSport.SelectAllCountByPredictAsync(predict);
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
                return TSport.SelectAllCount();
            }
            else
            {
                return TSport.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="sportListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(SportListQueryPageObject sportListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(sportListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{sportListQueryPageObject.SortBy}]{GetSortDirection(sportListQueryPageObject.SortDirection)}";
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
        /// <param name="sportListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(SportListQueryPageObject sportListQueryPageObject)
        {
            //return $"[Name] LIKE '%{settingListQueryPageObject.NameSearchTerm}%' AND [Value] LIKE '%{settingListQueryPageObject.ValueSearchTerm}%' AND [Description] LIKE '%{settingListQueryPageObject.DescriptionSearchTerm}%'";
            return $"[Name] LIKE '%{sportListQueryPageObject.NameSearchTerm}%'";
        }
    }
}

