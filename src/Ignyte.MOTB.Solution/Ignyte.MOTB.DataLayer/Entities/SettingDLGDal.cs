using Ignyte.MOTB.DataAccess;
using System.Data.Odbc;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.DataAccess.Settings.Model;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using Ignyte.MOTB.DataAccess.Tournaments.Query;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class SettingDLGDal : ISettingDal
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<SettingDTO>> FetchAsync()
        {
            var dbSettings = await TSetting.SelectAllAsync();
            var result = dbSettings.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<SettingDTO> Fetch()
        {
            var dbSettings = TSetting.SelectAll();
            var result = dbSettings.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<SettingDTO>> FetchAsync(string nameFilter)
        {
            var dbSettings = await TSetting.SelectByFieldAsync("Name", nameFilter);
            var result = dbSettings.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<SettingDTO> Fetch(string nameFilter)
        {
            var dbSettings = TSetting.SelectByField("Name", nameFilter);
            var result = dbSettings.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settingListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<SettingListWithTotalCountModel> FetchAsyncPaged(SettingListQueryPageObject settingListQueryPageObject)
        {
            if (settingListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (settingListQueryPageObject.Take <= 0) return new SettingListWithTotalCountModel();

                var predict = CreatePredict(settingListQueryPageObject);

                var dbSettingTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(settingListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbSettingTotalCount / (int)settingListQueryPageObject.Take);

                var pageSize = settingListQueryPageObject.Take;
                var goToPage = (settingListQueryPageObject.Take + settingListQueryPageObject.Skip) /
                               settingListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbSettingDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new SettingListWithTotalCountModel()
                { TotalCount = dbSettingTotalCount, SettingList = dbSettingDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {settingListQueryPageObject.Take}, pageCountParameter: {settingListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settingListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public SettingListWithTotalCountModel FetchPaged(SettingListQueryPageObject settingListQueryPageObject)
        {
            if (settingListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (settingListQueryPageObject.Take <= 0) return new SettingListWithTotalCountModel();

                var predict = CreatePredict(settingListQueryPageObject);
                var dbSettingTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(settingListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbSettingTotalCount / (int)settingListQueryPageObject.Take);

                var pageSize = settingListQueryPageObject.Take;
                var goToPage = (settingListQueryPageObject.Take + settingListQueryPageObject.Skip) /
                               settingListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbSettingDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new SettingListWithTotalCountModel()
                { TotalCount = dbSettingTotalCount, SettingList = dbSettingDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {settingListQueryPageObject.Take}, pageCountParameter: {settingListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settingListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(SettingListQueryPageObject settingListQueryPageObject)
        {
            if (settingListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (settingListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(settingListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {settingListQueryPageObject.Take}, pageCountParameter: {settingListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settingListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(SettingListQueryPageObject settingListQueryPageObject)
        {
            if (settingListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (settingListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(settingListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {settingListQueryPageObject.Take}, pageCountParameter: {settingListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<SettingDTO> FetchAsync(Guid key)
        {
            var dbSetting = await TSetting.SelectOneAsync(new TSettingPrimaryKey(key));
            if (dbSetting == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTO(dbSetting);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public SettingDTO Fetch(Guid key)
        {
            var dbSetting = TSetting.SelectOne(new TSettingPrimaryKey(key));
            if (dbSetting == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTO(dbSetting);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        public async Task<SettingDTO> InsertAsync(SettingDTO setting)
        {
            var dbSetting =
                new TSetting()
                {
                    Name = setting.Name,
                    Description = setting.Description,
                    Value = setting.Value,
                    CreatedBy = setting.CreatedBy
                };

            await dbSetting.InsertAsync(true);
            setting.Key = dbSetting.Key;

            return await Task.FromResult(setting);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        public async Task<SettingDTO> UpdateAsync(SettingDTO setting)
        {
            if (await TSetting.ExistsAsync(new TSettingPrimaryKey(setting.Key)))
            {
                var dbSetting = await TSetting.SelectOneAsync(new TSettingPrimaryKey(setting.Key));
                if (dbSetting != null)
                {
                    dbSetting.Value = setting.Value;
                    dbSetting.Name = setting.Name;
                    dbSetting.Description = setting.Description;
                    dbSetting.LastUpdatedBy = setting.LastUpdatedBy;
                    await dbSetting.UpdateAsync();
                }
            }
            return await Task.FromResult(setting);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TSetting.ExistsAsync(new TSettingPrimaryKey(key)))
            {
                return await TSetting.DeleteAsync(new TSettingPrimaryKey(key));
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="settingListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(SettingListQueryPageObject settingListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(settingListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{settingListQueryPageObject.SortBy}]{GetSortDirection(settingListQueryPageObject.SortDirection)}";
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
                return await TSetting.SelectAllCountAsync();
            }
            else
            { 
                return await TSetting.SelectAllCountByPredictAsync(predict);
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
                return TSetting.SelectAllCount();
            }
            else
            {
                return TSetting.SelectAllCountByPredict(predict);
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
        private static async Task<List<SettingDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TSetting.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TSetting.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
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
        private static List<SettingDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TSetting.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TSetting.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a SettingDTO from a TSetting entity.
        /// </summary>
        /// <param name="r">The TSetting entity.</param>
        /// <returns>A new SettingDTO instance.</returns>
        private static SettingDTO CreateDTO(TSetting r)
        {
            return new SettingDTO
            {
                Key = r.Key,
                Name = r.Name,
                Description = r.Description,
                Value = r.Value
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
        /// <param name="settingListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(SettingListQueryPageObject settingListQueryPageObject)
        {
            return
                $"[Name] LIKE '%{settingListQueryPageObject.NameSearchTerm}%' AND [Value] LIKE '%{settingListQueryPageObject.ValueSearchTerm}%' AND [Description] LIKE '%{settingListQueryPageObject.DescriptionSearchTerm}%'";
        }
    }
}
