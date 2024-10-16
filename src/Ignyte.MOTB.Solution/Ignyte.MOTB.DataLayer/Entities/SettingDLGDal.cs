using Ignyte.MOTB.DataAccess;
using System.Data.Odbc;
using Ignyte.MOTB.DataAccess.Models;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.DataAccess.Settings.Model;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;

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
            var result = from r in dbSettings
                select new SettingDTO()
                {
                    Key = r.Key,
                    Name = r.Name,
                    Description = r.Description,
                    Value = r.Value
                };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<SettingDTO> Fetch()
        {
            var dbSettings = TSetting.SelectAll();
            var result = from r in dbSettings
                select new SettingDTO()
                {
                    Key = r.Key,
                    Name = r.Name,
                    Description = r.Description,
                    Value = r.Value
                };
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
            var result = from r in dbSettings
                select new SettingDTO
                {
                    Key = r.Key,
                    Name = r.Name,
                    Description = r.Description,
                    Value = r.Value
                };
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
            var result = from r in dbSettings
                select new SettingDTO
                {
                    Key = r.Key,
                    Name = r.Name,
                    Description = r.Description,
                    Value = r.Value
                };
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
                
                var dbSettingTotalCount =
                    await TSetting.SelectAllCountByPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = string.IsNullOrWhiteSpace(settingListQueryPageObject.SortBy)
                    ? string.Empty
                    : $"[{settingListQueryPageObject.SortBy}]{GetSortDirection(settingListQueryPageObject.SortDirection)}";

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

                var dbSettingDTOList = (await TSetting.SelectByPredictPagedAsync(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => new SettingDTO()
                    {
                        Name = element.Name,
                        Value = element.Value,
                        Description = element.Description,
                        Key = element.Key
                    }).ToList();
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
                var dbSettingTotalCount =
                    TSetting.SelectAllCountByPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = string.IsNullOrWhiteSpace(settingListQueryPageObject.SortBy)
                    ? string.Empty
                    : $"[{settingListQueryPageObject.SortBy}]{GetSortDirection(settingListQueryPageObject.SortDirection)}";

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

                var dbSettingDTOList = TSetting.SelectByPredictPaged(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => new SettingDTO()
                    {
                        Name = element.Name,
                        Value = element.Value,
                        Description = element.Description,
                        Key = element.Key
                    }).ToList();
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
                
                return await TSetting.SelectAllCountByPredictAsync(predict);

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
                return TSetting.SelectAllCountByPredict(predict);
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
            var result = 
                new SettingDTO
                {
                    Key = dbSetting.Key,
                    Name = dbSetting.Name,
                    Description = dbSetting.Description,
                    Value = dbSetting.Value
                };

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
            var result = 
                new SettingDTO
                {
                    Key = dbSetting.Key,
                    Name = dbSetting.Name,
                    Description = dbSetting.Description,
                    Value = dbSetting.Value
                };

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
                    Value = setting.Value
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
