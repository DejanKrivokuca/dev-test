using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Model;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;

using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class PaymentRecordDLGDal : IPaymentRecordDal
    {
        private readonly ILogger<PaymentRecordDLGDal> _logger;

        public PaymentRecordDLGDal(ILogger<PaymentRecordDLGDal> logger)
        {
            _logger = logger;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<PaymentRecordDTO> Fetch()
        {
            var dbPaymentRecords = TPaymentRecord.SelectAll();
            var result = dbPaymentRecords.Select(r => CreateDTO(r));
            return result.ToList();
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<PaymentRecordDTO>> FetchAsync()
        {
            var dbPaymentRecords = await TPaymentRecord.SelectAllAsync();
            var result = dbPaymentRecords.Select(r => CreateDTO(r));
            return result.ToList();
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<PaymentRecordDTO> Fetch(string nameFilter)
        {
            var dbPaymentRecords = TPaymentRecord.SelectByField("Name", nameFilter);
            var result = dbPaymentRecords.Select(r => CreateDTO(r));
            return result.ToList();
        }		 		
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<PaymentRecordDTO>> FetchAsync(string nameFilter)
        {
            var dbPaymentRecords = await TPaymentRecord.SelectByFieldAsync("Name", nameFilter);
            var result = dbPaymentRecords.Select(r => CreateDTO(r));
            return result.ToList();
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public PaymentRecordDTO Fetch(Guid key)
        {
            var dbPaymentRecord = TPaymentRecord.SelectOne(new TPaymentRecordPrimaryKey(key));
            if (dbPaymentRecord == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "PaymentRecord not found");
                throw new DataNotFoundException("PaymentRecord not found");
            }
            
            var result = CreateDTO(dbPaymentRecord);

            return result;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<PaymentRecordDTO> FetchAsync(Guid key)
        {
            var dbPaymentRecord = await TPaymentRecord.SelectOneAsync(new TPaymentRecordPrimaryKey(key));
            if (dbPaymentRecord == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "PaymentRecord not found");
                throw new DataNotFoundException("PaymentRecord not found");
            }
            
            var result = CreateDTO(dbPaymentRecord);

            return result;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="paymentRecordListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public PaymentRecordListWithTotalCountModel FetchPaged(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject)
        {
            if (paymentRecordListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (paymentRecordListQueryPageObject.Take <= 0) return new PaymentRecordListWithTotalCountModel();

                var predict = CreatePredict(paymentRecordListQueryPageObject);
                var dbPaymentRecordTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(paymentRecordListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbPaymentRecordTotalCount / (int)paymentRecordListQueryPageObject.Take);

                var pageSize = paymentRecordListQueryPageObject.Take;
                var goToPage = (paymentRecordListQueryPageObject.Take + paymentRecordListQueryPageObject.Skip) /
                               paymentRecordListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbPaymentRecordDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new PaymentRecordListWithTotalCountModel()
                { TotalCount = dbPaymentRecordTotalCount, PaymentRecordList = dbPaymentRecordDTOList };
            }
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {paymentRecordListQueryPageObject.Take}, pageCountParameter: {paymentRecordListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {paymentRecordListQueryPageObject.Take}, pageCountParameter: {paymentRecordListQueryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="paymentRecordListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<PaymentRecordListWithTotalCountModel> FetchPagedAsync(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject)
        {
            if (paymentRecordListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (paymentRecordListQueryPageObject.Take <= 0) return new PaymentRecordListWithTotalCountModel();

                var predict = CreatePredict(paymentRecordListQueryPageObject);

                var dbPaymentRecordTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(paymentRecordListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbPaymentRecordTotalCount / (int)paymentRecordListQueryPageObject.Take);

                var pageSize = paymentRecordListQueryPageObject.Take;
                var goToPage = (paymentRecordListQueryPageObject.Take + paymentRecordListQueryPageObject.Skip) /
                               paymentRecordListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbPaymentRecordDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new PaymentRecordListWithTotalCountModel()
                { TotalCount = dbPaymentRecordTotalCount, PaymentRecordList = dbPaymentRecordDTOList };
            }
            
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {paymentRecordListQueryPageObject.Take}, pageCountParameter: {paymentRecordListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {paymentRecordListQueryPageObject.Take}, pageCountParameter: {paymentRecordListQueryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="paymentRecordListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject)
        {
            if (paymentRecordListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (paymentRecordListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(paymentRecordListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {paymentRecordListQueryPageObject.Take}, pageCountParameter: {paymentRecordListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {paymentRecordListQueryPageObject.Take}, pageCountParameter: {paymentRecordListQueryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="paymentRecordListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject)
        {
            if (paymentRecordListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (paymentRecordListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(paymentRecordListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }
            
            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {paymentRecordListQueryPageObject.Take}, pageCountParameter: {paymentRecordListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {paymentRecordListQueryPageObject.Take}, pageCountParameter: {paymentRecordListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="paymentRecord"></param>
        /// <returns></returns>
        public async Task<PaymentRecordDTO> InsertAsync(PaymentRecordDTO paymentRecord)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbPaymentRecord =
                    new TPaymentRecord()
                    {
                        TIdentityUserId = paymentRecord.TIdentityUserId,
                        TGroupKey = paymentRecord.TGroupKey,
                        TTournamentKey = paymentRecord.TTournamentKey, // Nullable, can be null
                        TGroupToTournamentKey = paymentRecord.TGroupToTournamentKey,
                        TStripePlanKey = paymentRecord.TStripePlanKey,
                        PaymentType =  paymentRecord.PaymentType.ToString(),
                        StripeId = paymentRecord.StripeId,
                        StripeStatus = paymentRecord.StripeStatus,
                        StripeAmount = paymentRecord.StripeAmount,
                        WasSuccess = paymentRecord.WasSuccess,
                        DateTimePurchased = paymentRecord.DateTimePurchased,
                        SubscriptionValidTo = paymentRecord.SubscriptionValidTo,
                        CreatedBy = paymentRecord.CreatedBy
                    };

                await dbPaymentRecord.InsertAsync(true);
                paymentRecord.Key = dbPaymentRecord.Key!.Value;
                
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert PaymentRecord failed with {ExceptionObject}", ex);
                throw;
            }
            return await Task.FromResult(paymentRecord);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="paymentRecord"></param>
        /// <returns></returns>
        public async Task<PaymentRecordDTO> UpdateAsync(PaymentRecordDTO paymentRecord)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TPaymentRecord.ExistsAsync(new TPaymentRecordPrimaryKey(paymentRecord.Key)))
                {
                    var dbPaymentRecord = await TPaymentRecord.SelectOneAsync(new TPaymentRecordPrimaryKey(paymentRecord.Key));
                    if (dbPaymentRecord != null)
                    {
                        dbPaymentRecord.TIdentityUserId = paymentRecord.TIdentityUserId;
                        dbPaymentRecord.TGroupKey = paymentRecord.TGroupKey;
                        dbPaymentRecord.TTournamentKey = paymentRecord.TTournamentKey; // Nullable, can be null
                        dbPaymentRecord.TStripePlanKey = paymentRecord.TStripePlanKey;
                        dbPaymentRecord.PaymentType = paymentRecord.PaymentType.ToString();
                        dbPaymentRecord.StripeId = paymentRecord.StripeId;
                        dbPaymentRecord.StripeStatus = paymentRecord.StripeStatus;
                        dbPaymentRecord.StripeAmount = paymentRecord.StripeAmount;
                        dbPaymentRecord.WasSuccess = paymentRecord.WasSuccess;
                        dbPaymentRecord.DateTimePurchased = paymentRecord.DateTimePurchased;
                        dbPaymentRecord.SubscriptionValidTo = paymentRecord.SubscriptionValidTo;
                        dbPaymentRecord.LastUpdatedBy = paymentRecord.LastUpdatedBy;
                        await dbPaymentRecord.UpdateAsync();
                    }
                }
                
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Update PaymentRecord failed with {ExceptionObject}", ex);
                throw;
            }
            return await Task.FromResult(paymentRecord);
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
                if (await TPaymentRecord.ExistsAsync(new TPaymentRecordPrimaryKey(key)))
                {
                    return await TPaymentRecord.DeleteAsync(new TPaymentRecordPrimaryKey(key));
                }
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete PaymentRecord failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(false);
        }

        public async Task<List<PaymentRecordDTO?>> FetchByGroupId(Guid groupId)
        {
            var group = await TGroup.SelectOneAsync(new TGroupPrimaryKey(groupId));
            if (group == null)
            {
                _logger.LogError("Group with ID {GroupId} not found.", groupId);
                return [];
            }

            // Fetch all required tables synchronously
            var dbPaymentRecords = await TPaymentRecord.SelectAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(groupId));

            return  dbPaymentRecords.Select(paymentRecord =>
            {
                if (paymentRecord == null) return null;

                TGroupToTournament? gtt = null;
                if (paymentRecord.TGroupToTournamentKey.HasValue)
                {
                    gtt = TGroupToTournament.SelectOne(new TGroupToTournamentPrimaryKey(paymentRecord.TGroupToTournamentKey.Value));
                }

                return new PaymentRecordDTO()
                {
                    TIdentityUserId = paymentRecord.TIdentityUserId,
                    TGroupKey = paymentRecord.TGroupKey,
                    TTournamentKey = paymentRecord.TTournamentKey, // Nullable, can be null
                    TGroupToTournamentKey = paymentRecord.TGroupToTournamentKey,  // NEW
                    GTT_TTournamentKey = gtt?.TTournamentKey,         // NEW - from JOIN
                    GTT_TGameTypeKey = gtt?.TGameTypeKey,             // NEW - from JOIN
                    TStripePlanKey = paymentRecord.TStripePlanKey,
                    PaymentType = Enum.TryParse<PaymentType>(paymentRecord.PaymentType, out var paymentType) ? paymentType : PaymentType.Unknown,
                    StripeId = paymentRecord.StripeId,
                    StripeStatus = paymentRecord.StripeStatus,
                    StripeAmount = paymentRecord.StripeAmount ?? 0,
                    WasSuccess = paymentRecord.WasSuccess,
                    DateTimePurchased = paymentRecord.DateTimePurchased ?? DateTime.Now,
                    SubscriptionValidTo = paymentRecord.SubscriptionValidTo,
                    CreatedBy = paymentRecord.CreatedBy
                };
            })
            .Where(dto => dto != null)
            .ToList();
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="paymentRecordListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(paymentRecordListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{paymentRecordListQueryPageObject.SortBy}]{GetSortDirection(paymentRecordListQueryPageObject.SortDirection)}";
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
                return TPaymentRecord.SelectAllCount();
            }
            else
            {
                return TPaymentRecord.SelectAllCountByPredict(predict);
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
                return await TPaymentRecord.SelectAllCountAsync();
            }
            else
            { 
                return await TPaymentRecord.SelectAllCountByPredictAsync(predict);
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
        private static List<PaymentRecordDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TPaymentRecord.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TPaymentRecord.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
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
        private static async Task<List<PaymentRecordDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TPaymentRecord.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TPaymentRecord.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a PaymentRecordDTO from a TPaymentRecord entity.
        /// </summary>
        /// <param name="r">The TPaymentRecord entity.</param>
        /// <param name="gtt"></param>
        /// <returns>A new PaymentRecordDTO instance.</returns>
        private static PaymentRecordDTO CreateDTO(TPaymentRecord r, TGroupToTournament? gtt = null)
        {
            var user = TIdentityUser.SelectOne(new TIdentityUserPrimaryKey(r.TIdentityUserId));
            var group = TGroup.SelectOne(new TGroupPrimaryKey(r.TGroupKey));
             var tournament = r.TTournamentKey.HasValue
                ? TTournament.SelectOne(new TTournamentPrimaryKey(r.TTournamentKey.Value))
                : null;

            var userName = user != null ? $"{user.FirstName} {user.LastName}" : string.Empty;
            var groupName = group != null ? group.Name : string.Empty;
            var tournamentName = tournament != null ? tournament.Name : string.Empty;

            return new PaymentRecordDTO
            {
                Key = r.Key!.Value,
                TIdentityUserId = r.TIdentityUserId,
                TGroupKey = r.TGroupKey,
                TTournamentKey = r.TTournamentKey, // Nullable, can be null,
                TGroupToTournamentKey = r.TGroupToTournamentKey,  // NEW
                GTT_TTournamentKey = gtt?.TTournamentKey,         // NEW - from JOIN
                GTT_TGameTypeKey = gtt?.TGameTypeKey,             // NEW - from JOIN
                TStripePlanKey = r.TStripePlanKey,
                PaymentType = Enum.TryParse<PaymentType>(r.PaymentType, out var paymentType) ? paymentType : PaymentType.Unknown,
                StripeId = r.StripeId,
                StripeStatus = r.StripeStatus,
                StripeAmount = r.StripeAmount ?? 0,
                GroupName = groupName,
                TournamentName = tournamentName,
                FullUserName = userName,
                WasSuccess = r.WasSuccess,
                DateTimePurchased = r.DateTimePurchased!.Value,
                SubscriptionValidTo = r.SubscriptionValidTo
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
        /// <param name="paymentRecordListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject)
        {
            var predict = string.Empty;

            if (paymentRecordListQueryPageObject.UserIdSearchTerm.Equals(Guid.Empty) is false)
            {
                var dbWhere = $"{TPaymentRecordFields.TIdentityUserId} IN ('{paymentRecordListQueryPageObject.UserIdSearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (paymentRecordListQueryPageObject.GroupIdSearchTerm.Equals(Guid.Empty) is false)
            {
                var dbWhere = $"{TPaymentRecordFields.TGroupKey} IN ('{paymentRecordListQueryPageObject.GroupIdSearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (paymentRecordListQueryPageObject.TournamentIdSearchTerm.Equals(Guid.Empty) is false)
            {
                var dbWhere = $"{TPaymentRecordFields.TTournamentKey} IN ('{paymentRecordListQueryPageObject.TournamentIdSearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (paymentRecordListQueryPageObject.PaymentTypeSearchTerm.IsNullOrEmpty() is false)
            {
                var dbWhere = $"({TPaymentRecordFields.PaymentType} LIKE '%{paymentRecordListQueryPageObject.PaymentTypeSearchTerm}%')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (paymentRecordListQueryPageObject.FullUserNameSearchTerm.IsNullOrEmpty() is false)
            {
                var dbUsersWhere = $"{TPaymentRecordFields.TIdentityUserId} IN (select u.[Id] from TIdentityUser u where u.[FirstName] LIKE '%{paymentRecordListQueryPageObject.FullUserNameSearchTerm}%' OR u.[LastName] LIKE '%{paymentRecordListQueryPageObject.FullUserNameSearchTerm}%')";
                predict = AppendCondition(predict, dbUsersWhere);
            }

            if (paymentRecordListQueryPageObject.GroupNameSearchTerm.IsNullOrEmpty() is false)
            {
                var dbGroupsWhere = $"{TPaymentRecordFields.TGroupKey} IN (select g.[Key] from TGroup g where g.[Name] LIKE '%{paymentRecordListQueryPageObject.GroupNameSearchTerm}%' )";
                predict = AppendCondition(predict, dbGroupsWhere);
            }

            if (paymentRecordListQueryPageObject.StripeStatusSearchTerm.IsNullOrEmpty() is false)
            {
                var dbWhere = $"({TPaymentRecordFields.StripeStatus} LIKE '%{paymentRecordListQueryPageObject.StripeStatusSearchTerm}%')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (paymentRecordListQueryPageObject.StripeAmountSearchTerm > 0)
            {
                var dbWhere = $"({TPaymentRecordFields.StripeAmount} = {paymentRecordListQueryPageObject.StripeAmountSearchTerm})";
                predict = AppendCondition(predict, dbWhere);
            }

            if (paymentRecordListQueryPageObject.WasSuccessSearchTerm.IsNullOrEmpty() is false)
            {
                switch (paymentRecordListQueryPageObject.WasSuccessSearchTerm)
                {
                    case "Success":
                    {
                        var dbWhere = $"({TPaymentRecordFields.WasSuccess} = 1)";
                        predict = AppendCondition(predict, dbWhere);
                        break;
                    }
                    case "Fail":
                    {
                        var dbWhere = $"({TPaymentRecordFields.WasSuccess} = 0)";
                        predict = AppendCondition(predict, dbWhere);
                        break;
                    }
                }
            }

            if (paymentRecordListQueryPageObject is { FromDateTimePurchased: not null, ToDateTimePurchased: not null })
            {
                if (paymentRecordListQueryPageObject.ToDateTimePurchased >
                    paymentRecordListQueryPageObject.FromDateTimePurchased)
                {
                    var dbDateTimeUpdated =
                        $"{TPaymentRecordFields.DateTimePurchased} BETWEEN '{paymentRecordListQueryPageObject.FromDateTimePurchased.Value:O}' AND '{paymentRecordListQueryPageObject.ToDateTimePurchased.Value:O}'";
                    predict = AppendCondition(predict, dbDateTimeUpdated);
                }
            }

            // Exact match filter by Stripe session/payment ID (for post-checkout redirect)
            if (!string.IsNullOrEmpty(paymentRecordListQueryPageObject.StripeIdSearchTerm))
            {
                var dbWhere = $"({TPaymentRecordFields.StripeId} = '{paymentRecordListQueryPageObject.StripeIdSearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            return predict;
        }
    }
}

