using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Banners;
using Ignyte.MOTB.DataAccess.Banners.Model;
using Ignyte.MOTB.DataAccess.Banners.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class BannerDLGDal : IBannerDal
    {
        private readonly ILogger<BannerDLGDal> _logger;

        public BannerDLGDal(ILogger<BannerDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<BannerDTO> Fetch()
        {
            var dbBanners = TBanner.SelectAll();
            var result = dbBanners.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<BannerDTO>> FetchAsync()
        {
            var dbBanners = await TBanner.SelectAllAsync();
            var result = dbBanners.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<BannerDTO> Fetch(string nameFilter)
        {
            var dbBanners = TBanner.SelectByField("Name", nameFilter);
            var result = dbBanners.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<BannerDTO>> FetchAsync(string nameFilter)
        {
            var dbBanners = await TBanner.SelectByFieldAsync("Name", nameFilter);
            var result = dbBanners.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public BannerDTO Fetch(Guid key)
        {
            var dbBanner = TBanner.SelectOne(new TBannerPrimaryKey(key));
            if (dbBanner == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "Banner not found");
                throw new DataNotFoundException("Banner not found");
            }

            var result = CreateDTO(dbBanner);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<BannerDTO> FetchAsync(Guid key)
        {
            var dbBanner = await TBanner.SelectOneAsync(new TBannerPrimaryKey(key));
            if (dbBanner == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "Banner not found");
                throw new DataNotFoundException("Banner not found");
            }

            var result = CreateDTO(dbBanner);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bannerListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public BannerListWithTotalCountModel FetchPaged(BannerListQueryPageObject bannerListQueryPageObject)
        {
            if (bannerListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bannerListQueryPageObject.Take <= 0) return new BannerListWithTotalCountModel();

                var predict = CreatePredict(bannerListQueryPageObject);
                var dbBannerTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(bannerListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbBannerTotalCount / (int)bannerListQueryPageObject.Take);

                var pageSize = bannerListQueryPageObject.Take;
                var goToPage = (bannerListQueryPageObject.Take + bannerListQueryPageObject.Skip) /
                               bannerListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbBannerDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new BannerListWithTotalCountModel()
                { TotalCount = dbBannerTotalCount, BannerList = dbBannerDTOList };
            }
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bannerListQueryPageObject.Take}, pageCountParameter: {bannerListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bannerListQueryPageObject.Take}, pageCountParameter: {bannerListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bannerListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<BannerListWithTotalCountModel> FetchPagedAsync(BannerListQueryPageObject bannerListQueryPageObject)
        {
            if (bannerListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bannerListQueryPageObject.Take <= 0) return new BannerListWithTotalCountModel();

                var predict = CreatePredict(bannerListQueryPageObject);

                var dbBannerTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(bannerListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbBannerTotalCount / (int)bannerListQueryPageObject.Take);

                var pageSize = bannerListQueryPageObject.Take;
                var goToPage = (bannerListQueryPageObject.Take + bannerListQueryPageObject.Skip) /
                               bannerListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbBannerDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new BannerListWithTotalCountModel()
                { TotalCount = dbBannerTotalCount, BannerList = dbBannerDTOList };
            }

            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bannerListQueryPageObject.Take}, pageCountParameter: {bannerListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bannerListQueryPageObject.Take}, pageCountParameter: {bannerListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bannerListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(BannerListQueryPageObject bannerListQueryPageObject)
        {
            if (bannerListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bannerListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(bannerListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bannerListQueryPageObject.Take}, pageCountParameter: {bannerListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bannerListQueryPageObject.Take}, pageCountParameter: {bannerListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bannerListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(BannerListQueryPageObject bannerListQueryPageObject)
        {
            if (bannerListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (bannerListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(bannerListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bannerListQueryPageObject.Take}, pageCountParameter: {bannerListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {bannerListQueryPageObject.Take}, pageCountParameter: {bannerListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="banner"></param>
        /// <returns></returns>
        public async Task<BannerDTO> InsertAsync(BannerDTO banner)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbBanner =
                    new TBanner()
                    {
                        Title = banner.Title,
                        Description = banner.Description,
                        ImageUrl = banner.ImageUrl,
                        ButtonText = banner.ButtonText,
                        ButtonUrl = banner.ButtonUrl,
                        IsActive = banner.IsActive,
                        ViewOrderIndex = banner.ViewOrderIndex,
                        CreatedBy = banner.CreatedBy,
                        CSSClass = banner.CSSClass
                    };

                await dbBanner.InsertAsync(true);
                banner.Key = dbBanner.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert Banner failed with {ExceptionObject}", ex);
                throw;
            }
            return await Task.FromResult(banner);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="banner"></param>
        /// <returns></returns>
        public async Task<BannerDTO> UpdateAsync(BannerDTO banner)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TBanner.ExistsAsync(new TBannerPrimaryKey(banner.Key)))
                {
                    var dbBanner = await TBanner.SelectOneAsync(new TBannerPrimaryKey(banner.Key));
                    if (dbBanner != null)
                    {
                        dbBanner.Title = banner.Title;
                        dbBanner.Description = banner.Description;
                        dbBanner.ImageUrl = banner.ImageUrl;
                        dbBanner.ButtonText = banner.ButtonText;
                        dbBanner.ButtonUrl = banner.ButtonUrl;
                        dbBanner.IsActive = banner.IsActive;
                        dbBanner.Description = banner.Description;
                        dbBanner.ViewOrderIndex = banner.ViewOrderIndex;
                        dbBanner.CSSClass = banner.CSSClass;
                        await dbBanner.UpdateAsync();
                    }
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update Banner failed with {ex}");
                throw;
            }
            return await Task.FromResult(banner);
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
                if (await TBanner.ExistsAsync(new TBannerPrimaryKey(key)))
                {
                    return await TBanner.DeleteAsync(new TBannerPrimaryKey(key));
                }
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Delete Banner failed with {ex}");
                throw;
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="bannerListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(BannerListQueryPageObject bannerListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(bannerListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{bannerListQueryPageObject.SortBy}]{GetSortDirection(bannerListQueryPageObject.SortDirection)}";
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
                return TBanner.SelectAllCount();
            }
            else
            {
                return TBanner.SelectAllCountByPredict(predict);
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
                return await TBanner.SelectAllCountAsync();
            }
            else
            {
                return await TBanner.SelectAllCountByPredictAsync(predict);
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
        private static List<BannerDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TBanner.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TBanner.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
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
        private static async Task<List<BannerDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TBanner.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TBanner.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a BannerDTO from a TBanner entity.
        /// </summary>
        /// <param name="r">The TBanner entity.</param>
        /// <returns>A new BannerDTO instance.</returns>
        private static BannerDTO CreateDTO(TBanner r)
        {
            return new BannerDTO
            {
                Key = r.Key,
                Title = r.Title,
                Description = r.Description,
                ImageUrl = r.ImageUrl,
                ButtonText = r.ButtonText,
                ButtonUrl = r.ButtonUrl,
                IsActive = r.IsActive ?? true,
                ViewOrderIndex = r.ViewOrderIndex ?? 1,
                CSSClass = r.CSSClass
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
        /// <param name="bannerListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(BannerListQueryPageObject bannerListQueryPageObject)
        {
            var predict = string.Empty;

            if (bannerListQueryPageObject.TitleSearchTerm.IsNullOrEmpty() is false)
            {
                var dbWhere = $"({TBannerFields.Title} LIKE '%{bannerListQueryPageObject.TitleSearchTerm}%')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (bannerListQueryPageObject.DescriptionSearchTerm.IsNullOrEmpty() is false)
            {
                var dbWhere = $"({TBannerFields.Description} LIKE '%{bannerListQueryPageObject.DescriptionSearchTerm}%')";
                predict = AppendCondition(predict, dbWhere);
            }


            if (bannerListQueryPageObject.IsActiveSearchTerm != null)
            {
                int isActiveValue = bannerListQueryPageObject.IsActiveSearchTerm.Value ? 1 : 0;
                var isActiveCondition = $"{TBannerFields.IsActive} = {isActiveValue}";
                predict = AppendCondition(predict, isActiveCondition);
            }

            return predict;
        }
    }
}

