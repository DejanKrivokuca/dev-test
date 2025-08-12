using Ignyte.MOTB.DataAccess;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.StripePlans;
using Ignyte.MOTB.DataAccess.StripePlans.Model;
using Ignyte.MOTB.DataAccess.StripePlans.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class StripePlanDLGDal : IStripePlanDal
    {
		private readonly ILogger<StripePlanDLGDal> _logger;

        public StripePlanDLGDal(ILogger<StripePlanDLGDal> logger)
        {
            _logger = logger;
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<StripePlanDTO> Fetch()
        {
            var dbStripePlans = TStripePlan.SelectAll();
            var result = dbStripePlans.Select(r => CreateDTO(r));
            return result.ToList();
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<StripePlanDTO>> FetchAsync()
        {
            var dbStripePlans = await TStripePlan.SelectAllAsync();
            var result = dbStripePlans.Select(r => CreateDTO(r));
            return result.ToList();
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<StripePlanDTO> Fetch(string nameFilter)
        {
            var dbStripePlans = TStripePlan.SelectByField("Name", nameFilter);
            var result = dbStripePlans.Select(r => CreateDTO(r));
            return result.ToList();
        }		 		
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<StripePlanDTO>> FetchAsync(string nameFilter)
        {
            var dbStripePlans = await TStripePlan.SelectByFieldAsync("Name", nameFilter);
            var result = dbStripePlans.Select(r => CreateDTO(r));
            return result.ToList();
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public StripePlanDTO Fetch(Guid key)
        {
            var dbStripePlan = TStripePlan.SelectOne(new TStripePlanPrimaryKey(key));
            if (dbStripePlan == null)
			{
				_logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "StripePlan not found");
                throw new DataNotFoundException("StripePlan not found");
			}
			
            var result = CreateDTO(dbStripePlan);

            return result;
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<StripePlanDTO> FetchAsync(Guid key)
        {
            var dbStripePlan = await TStripePlan.SelectOneAsync(new TStripePlanPrimaryKey(key));
            if (dbStripePlan == null)
			{
				_logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "StripePlan not found");
                throw new DataNotFoundException("StripePlan not found");
			}
			
            var result = CreateDTO(dbStripePlan);

            return result;
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stripePlanListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public StripePlanListWithTotalCountModel FetchPaged(StripePlanListQueryPageObject stripePlanListQueryPageObject)
        {
            if (stripePlanListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (stripePlanListQueryPageObject.Take <= 0) return new StripePlanListWithTotalCountModel();

                var predict = CreatePredict(stripePlanListQueryPageObject);
                var dbStripePlanTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(stripePlanListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbStripePlanTotalCount / (int)stripePlanListQueryPageObject.Take);

                var pageSize = stripePlanListQueryPageObject.Take;
                var goToPage = (stripePlanListQueryPageObject.Take + stripePlanListQueryPageObject.Skip) /
                               stripePlanListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbStripePlanDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new StripePlanListWithTotalCountModel()
                { TotalCount = dbStripePlanTotalCount, StripePlanList = dbStripePlanDTOList };
            }
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {stripePlanListQueryPageObject.Take}, pageCountParameter: {stripePlanListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {stripePlanListQueryPageObject.Take}, pageCountParameter: {stripePlanListQueryPageObject.Skip}");
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stripePlanListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<StripePlanListWithTotalCountModel> FetchPagedAsync(StripePlanListQueryPageObject stripePlanListQueryPageObject)
        {
            if (stripePlanListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (stripePlanListQueryPageObject.Take <= 0) return new StripePlanListWithTotalCountModel();

                var predict = CreatePredict(stripePlanListQueryPageObject);

                var dbStripePlanTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(stripePlanListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbStripePlanTotalCount / (int)stripePlanListQueryPageObject.Take);

                var pageSize = stripePlanListQueryPageObject.Take;
                var goToPage = (stripePlanListQueryPageObject.Take + stripePlanListQueryPageObject.Skip) /
                               stripePlanListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbStripePlanDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new StripePlanListWithTotalCountModel()
                { TotalCount = dbStripePlanTotalCount, StripePlanList = dbStripePlanDTOList };
            }
			
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {stripePlanListQueryPageObject.Take}, pageCountParameter: {stripePlanListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {stripePlanListQueryPageObject.Take}, pageCountParameter: {stripePlanListQueryPageObject.Skip}");
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stripePlanListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(StripePlanListQueryPageObject stripePlanListQueryPageObject)
        {
            if (stripePlanListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (stripePlanListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(stripePlanListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {stripePlanListQueryPageObject.Take}, pageCountParameter: {stripePlanListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {stripePlanListQueryPageObject.Take}, pageCountParameter: {stripePlanListQueryPageObject.Skip}");
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stripePlanListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(StripePlanListQueryPageObject stripePlanListQueryPageObject)
        {
            if (stripePlanListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (stripePlanListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(stripePlanListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }
			
            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {stripePlanListQueryPageObject.Take}, pageCountParameter: {stripePlanListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {stripePlanListQueryPageObject.Take}, pageCountParameter: {stripePlanListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stripePlan"></param>
        /// <returns></returns>
        public async Task<StripePlanDTO> InsertAsync(StripePlanDTO stripePlan)
        {
			TransactionHelper.BeginTransaction();

            try
            {
				var dbStripePlan =
					new TStripePlan()
					{
						Name = stripePlan.Name,
						Description = stripePlan.Description,
                        StripeKey = stripePlan.StripeKey,
                        IsSubscription = stripePlan.IsSubscription,
                        IsSinglePayment = stripePlan.IsSinglePayment,
                        IsActive = stripePlan.IsActive,
                        CreatedBy = stripePlan.CreatedBy
					};

				await dbStripePlan.InsertAsync(true);
				stripePlan.Key = (Guid)dbStripePlan.Key!;
				
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert StripePlan failed with {ExceptionObject}", ex);
                throw;
            }
            return await Task.FromResult(stripePlan);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stripePlan"></param>
        /// <returns></returns>
        public async Task<StripePlanDTO> UpdateAsync(StripePlanDTO stripePlan)
        {
			// Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
				if (await TStripePlan.ExistsAsync(new TStripePlanPrimaryKey(stripePlan.Key)))
				{
					var dbStripePlan = await TStripePlan.SelectOneAsync(new TStripePlanPrimaryKey(stripePlan.Key));
					if (dbStripePlan != null)
					{
						dbStripePlan.Name = stripePlan.Name;
						dbStripePlan.Description = stripePlan.Description;
                        dbStripePlan.StripeKey = stripePlan.StripeKey;
                        dbStripePlan.IsSubscription = stripePlan.IsSubscription;
                        dbStripePlan.IsSinglePayment = stripePlan.IsSinglePayment;
                        dbStripePlan.IsActive = stripePlan.IsActive;
                        dbStripePlan.LastUpdatedBy = stripePlan.LastUpdatedBy;
						await dbStripePlan.UpdateAsync();
					}
				}
				
				TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update StripePlan failed with {ex}");
                throw;
            }
            return await Task.FromResult(stripePlan);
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
				if (await TStripePlan.ExistsAsync(new TStripePlanPrimaryKey(key)))
				{
					return await TStripePlan.DeleteAsync(new TStripePlanPrimaryKey(key));
				}
				TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Delete StripePlan failed with {ex}");
                throw;
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="stripePlanListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(StripePlanListQueryPageObject stripePlanListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(stripePlanListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{stripePlanListQueryPageObject.SortBy}]{GetSortDirection(stripePlanListQueryPageObject.SortDirection)}";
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
                return TStripePlan.SelectAllCount();
            }
            else
            {
                return TStripePlan.SelectAllCountByPredict(predict);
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
                return await TStripePlan.SelectAllCountAsync();
            }
            else
            { 
                return await TStripePlan.SelectAllCountByPredictAsync(predict);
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
        private static List<StripePlanDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TStripePlan.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TStripePlan.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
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
        private static async Task<List<StripePlanDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TStripePlan.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TStripePlan.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a StripePlanDTO from a TStripePlan entity.
        /// </summary>
        /// <param name="r">The TStripePlan entity.</param>
        /// <returns>A new StripePlanDTO instance.</returns>
        private static StripePlanDTO CreateDTO(TStripePlan r)
        {
            return new StripePlanDTO
            {
                Key = (Guid)r.Key!,
                Name = r.Name,
                Description = r.Description ?? string.Empty,
                StripeKey = r.StripeKey,
                IsSubscription = r.IsSubscription,
                IsSinglePayment = r.IsSinglePayment,
                IsActive = (bool)r.IsActive!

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
        /// <param name="stripePlanListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(StripePlanListQueryPageObject stripePlanListQueryPageObject)
        {
            var predict = string.Empty;
            return predict;
        }
    }
}

