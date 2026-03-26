using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Entries.Entries.Model;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.Entries.Model;
using Ignyte.MOTB.DataAccess.RandomPickEntries;
using Ignyte.MOTB.DataAccess.RandomPickEntries.Model;
using Ignyte.MOTB.DataAccess.RandomPickEntries.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class RandomPickEntryDLGDal : IRandomPickEntryDal
    {
		private readonly ILogger<RandomPickEntryDLGDal> _logger;

        public RandomPickEntryDLGDal(ILogger<RandomPickEntryDLGDal> logger)
        {
            _logger = logger;
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<RandomPickEntryDTO> Fetch()
        {
            var dbRandomPickEntries = TRandomPickEntry.SelectAll();
            var result = dbRandomPickEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<RandomPickEntryDTO>> FetchAsync()
        {
            var dbRandomPickEntries = await TRandomPickEntry.SelectAllAsync();
            var result = dbRandomPickEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<RandomPickEntryDTO> Fetch(string nameFilter)
        {
            var dbRandomPickEntries = TRandomPickEntry.SelectByField("Name", nameFilter);
            var result = dbRandomPickEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }		 		
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<RandomPickEntryDTO>> FetchAsync(string nameFilter)
        {
            var dbRandomPickEntries = await TRandomPickEntry.SelectByFieldAsync("Name", nameFilter);
            var result = dbRandomPickEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public RandomPickEntryDTO Fetch(Guid key)
        {
            var dbRandomPickEntry = TRandomPickEntry.SelectOne(new TRandomPickEntryPrimaryKey(key));
            if (dbRandomPickEntry == null)
			{
				_logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "RandomPickEntry not found");
                throw new DataNotFoundException("RandomPickEntry not found");
			}
			
            var result = CreateDTO(dbRandomPickEntry);

            return result;
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<RandomPickEntryDTO> FetchAsync(Guid key)
        {
            var dbRandomPickEntry = await TRandomPickEntry.SelectOneAsync(new TRandomPickEntryPrimaryKey(key));
            if (dbRandomPickEntry == null)
			{
				_logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "RandomPickEntry not found");
                throw new DataNotFoundException("RandomPickEntry not found");
			}
			
            var result = CreateDTO(dbRandomPickEntry);

            return result;
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="randomPickEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public RandomPickEntryListWithTotalCountModel FetchPaged(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject)
        {
            if (randomPickEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (randomPickEntryListQueryPageObject.Take <= 0) return new RandomPickEntryListWithTotalCountModel();

                var predict = CreatePredict(randomPickEntryListQueryPageObject);
                var dbRandomPickEntryTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(randomPickEntryListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbRandomPickEntryTotalCount / (int)randomPickEntryListQueryPageObject.Take);

                var pageSize = randomPickEntryListQueryPageObject.Take;
                var goToPage = (randomPickEntryListQueryPageObject.Take + randomPickEntryListQueryPageObject.Skip) /
                               randomPickEntryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbRandomPickEntryDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new RandomPickEntryListWithTotalCountModel()
                { TotalCount = dbRandomPickEntryTotalCount, RandomPickEntryList = dbRandomPickEntryDTOList };
            }
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {randomPickEntryListQueryPageObject.Take}, pageCountParameter: {randomPickEntryListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {randomPickEntryListQueryPageObject.Take}, pageCountParameter: {randomPickEntryListQueryPageObject.Skip}");
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="randomPickEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<RandomPickEntryListWithTotalCountModel> FetchPagedAsync(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject)
        {
            if (randomPickEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (randomPickEntryListQueryPageObject.Take <= 0) return new RandomPickEntryListWithTotalCountModel();

                var predict = CreatePredict(randomPickEntryListQueryPageObject);

                var dbRandomPickEntryTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(randomPickEntryListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbRandomPickEntryTotalCount / (int)randomPickEntryListQueryPageObject.Take);

                var pageSize = randomPickEntryListQueryPageObject.Take;
                var goToPage = (randomPickEntryListQueryPageObject.Take + randomPickEntryListQueryPageObject.Skip) /
                               randomPickEntryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbRandomPickEntryDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new RandomPickEntryListWithTotalCountModel()
                { TotalCount = dbRandomPickEntryTotalCount, RandomPickEntryList = dbRandomPickEntryDTOList };
            }
			
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {randomPickEntryListQueryPageObject.Take}, pageCountParameter: {randomPickEntryListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {randomPickEntryListQueryPageObject.Take}, pageCountParameter: {randomPickEntryListQueryPageObject.Skip}");
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="randomPickEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject)
        {
            if (randomPickEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (randomPickEntryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(randomPickEntryListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {randomPickEntryListQueryPageObject.Take}, pageCountParameter: {randomPickEntryListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {randomPickEntryListQueryPageObject.Take}, pageCountParameter: {randomPickEntryListQueryPageObject.Skip}");
        }
		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="randomPickEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject)
        {
            if (randomPickEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (randomPickEntryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(randomPickEntryListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }
			
            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {randomPickEntryListQueryPageObject.Take}, pageCountParameter: {randomPickEntryListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {randomPickEntryListQueryPageObject.Take}, pageCountParameter: {randomPickEntryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public async Task<RandomPickEntryDTO> InsertAsync(RandomPickEntryDTO entry)
        {
            _logger.LogInformation("Insert Random Pick Entry started. Name: {EntryName}, UserId: {UserId}, TeamKey: {TeamKey}, GroupToTournamentKey: {GttKey}",
                entry.Name, entry.TIdentityUserId, entry.TTeamKey, entry.TGroupToTournamentKey);

            if (entry.TTeamKey == Guid.Empty || entry.TTeamKey == null)
            {
                throw new Exception("Unable to create RandomPick Entry, Team is missing");
            }

            TransactionHelper.BeginTransaction();

            try
            {
                // Validate
                var entryActionCheck = new EntryActionCheck()
                {
                    ActionType = EntryActionType.Create,
                    UserId = entry.TIdentityUserId,
                    GroupToTournamentKey = entry.TGroupToTournamentKey ?? Guid.Empty,
                    OfficialTournamentToGameTypeKey = entry.TOfficialTournamentToGameTypeKey
                };
                var entryAction = InsertIsAllowed(entryActionCheck);
                
                if (!entryAction.IsAllowed)
                {
                    throw new Exception("Maximum number of entries is already created");
                }

                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwner(entry);

                var dbRandomPickEntry =
					new TRandomPickEntry()
					{
                        TIdentityUserId = entry.TIdentityUserId,
                        TOfficialTournamentToGameTypeKey = entry.TOfficialTournamentToGameTypeKey,
                        TTeamKey = entry.TTeamKey,
                        TGroupToTournamentKey = entry.TGroupToTournamentKey,
                        Name = entry.Name,
                        DateTimeEntered = entry.DateTimeEntered,
                        DateTimeUpdated = entry.DateTimeUpdated ?? DateTime.Now,
                        CreatedBy = entry.CreatedBy,
                    };

				await dbRandomPickEntry.InsertAsync(true);
				entry.Key = dbRandomPickEntry.Key;
				
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                var objectAsString = JsonConvert.SerializeObject(entry, new JsonSerializerSettings() { MaxDepth = 5 });
                _logger.LogInformation(objectAsString);
                _logger.LogError("Insert Random Pick Entry failed with {ExceptionObject} for entry {RandomPickEntryObject}", ex, objectAsString);
                throw;
            }
            return await Task.FromResult(entry);
        }

        /// <summary>
        ///  
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public async Task<RandomPickEntryDTO> UpdateAsync(RandomPickEntryDTO entry)
        {

            if (entry.TTeamKey == Guid.Empty || entry.TTeamKey == null)
            {
                throw new Exception("Unable to update RandomPick Entry, Team is missing");
            }

            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwner(entry);

                if (await TRandomPickEntry.ExistsAsync(new TRandomPickEntryPrimaryKey(entry.Key)))
				{
					var dbRandomPickEntry = await TRandomPickEntry.SelectOneAsync(new TRandomPickEntryPrimaryKey(entry.Key));
					if (dbRandomPickEntry != null)
					{
                        // Update the existing entry
                        dbRandomPickEntry.TIdentityUserId = entry.TIdentityUserId;
                        dbRandomPickEntry.TOfficialTournamentToGameTypeKey = entry.TOfficialTournamentToGameTypeKey;
                        dbRandomPickEntry.TTeamKey = entry.TTeamKey;
                        dbRandomPickEntry.Name = entry.Name;
                        dbRandomPickEntry.TGroupToTournamentKey = entry.TGroupToTournamentKey;
                        dbRandomPickEntry.LastUpdatedBy = entry.LastUpdatedBy;
						await dbRandomPickEntry.UpdateAsync();
					}
				}
				
				TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update RandomPickEntry failed with {ex}");
                throw;
            }
            return await Task.FromResult(entry);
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
                var entry = await FetchAsync(key);
                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwnerOrAdmin(entry);

                if (await TRandomPickEntry.ExistsAsync(new TRandomPickEntryPrimaryKey(key)))
				{
					return await TRandomPickEntry.DeleteAsync(new TRandomPickEntryPrimaryKey(key));
				}
				TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Delete RandomPickEntry failed with {ex}");
                throw;
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(RandomPickEntryDTO entry)
        {
            var elementDeleted = false;

            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwnerOrAdmin(entry);

                if (await TRandomPickEntry.ExistsAsync(new TRandomPickEntryPrimaryKey(entry.Key)))
                {
                    await TRandomPickEntry.DeleteAsync(new TRandomPickEntryPrimaryKey(entry.Key));
                }

                TransactionHelper.CommitTransaction();
                elementDeleted = true;
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete Random Pick Entry failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(elementDeleted);
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="randomPickEntryListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(randomPickEntryListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{randomPickEntryListQueryPageObject.SortBy}]{GetSortDirection(randomPickEntryListQueryPageObject.SortDirection)}";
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
                return TRandomPickEntry.SelectAllCount();
            }
            else
            {
                return TRandomPickEntry.SelectAllCountByPredict(predict);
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
                return await TRandomPickEntry.SelectAllCountAsync();
            }
            else
            { 
                return await TRandomPickEntry.SelectAllCountByPredictAsync(predict);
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
        private static List<RandomPickEntryDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TRandomPickEntry.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TRandomPickEntry.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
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
        private static async Task<List<RandomPickEntryDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TRandomPickEntry.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TRandomPickEntry.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a RandomPickEntryDTO from a TRandomPickEntry entity.
        /// </summary>
        /// <param name="r">The TRandomPickEntry entity.</param>
        /// <returns>A new RandomPickEntryDTO instance.</returns>
        private static RandomPickEntryDTO CreateDTO(TRandomPickEntry r)
        {
            var team  = TTeam.SelectOne(new TTeamPrimaryKey(r.TTeamKey));
            return new RandomPickEntryDTO
            {
                Key = r.Key,
                TIdentityUserId = r.TIdentityUserId,
                TOfficialTournamentToGameTypeKey = r.TOfficialTournamentToGameTypeKey,
                TGroupToTournamentKey = r.TGroupToTournamentKey,
                TTeamKey = r.TTeamKey,
                TeamName = team?.Name ?? string.Empty,
                DateTimeEntered = r.DateTimeEntered,
                Name = r.Name,
                DateTimeUpdated = r.DateTimeUpdated,
                CreatedBy = r.CreatedBy,
                LastUpdatedBy = r.LastUpdatedBy,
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
        /// <param name="randomPickEntryListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject)
        {
            var predict = string.Empty;
            return predict;
        }

        public EntryActionModel InsertIsAllowed(EntryActionCheck entryActionCheck)
        {
            // Validate
            // Current number of entries for user can not be bigger than it is set within group to tournament.
            return IsAllowed(entryActionCheck);
        }

        public EntryActionModel UpdateIsAllowed(EntryActionCheck entryActionCheck)
        {
            // Validate
            // Update is only allowed within tournament entry CRUD time window
            // Check for max entris is also done,current number of entries for user can not be bigger than it is set within group to tournament.
            return IsAllowed(entryActionCheck);
        }

        /// <summary>
        /// Checks if the group's subscription is expired.
        /// Returns true only if group is in subscription mode AND subscription is not active.
        /// Free groups return false.
        /// </summary>
        private bool IsGroupSubscriptionExpired(Guid groupToTournamentKey)
        {
            var dbGTT = TGroupToTournament.SelectOne(new TGroupToTournamentPrimaryKey(groupToTournamentKey));
            if (dbGTT == null) return false;

            var dbGroup = TGroup.SelectOne(new TGroupPrimaryKey(dbGTT.TGroupKey));
            if (dbGroup?.SubscrptionTStripePlanKey == null) return false;

            var records = TPaymentRecord.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(dbGroup.Key));
            return !(records?.Any(pr => pr.PaymentType == "Subscription" && pr.SubscriptionValidTo > DateTime.Now) ?? false);
        }

        private EntryActionModel IsAllowed(EntryActionCheck entryActionCheck)
        {
            // Check subscription expiration first - block entry creation/update if expired
            if (IsGroupSubscriptionExpired(entryActionCheck.GroupToTournamentKey))
            {
                return new EntryActionModel() { IsAllowed = false, CreatedEntries = 0, MaxEntries = 0 };
            }

            var isAllowed = false;
            var dbGroupToTournament = TGroupToTournament.SelectOne(new TGroupToTournamentPrimaryKey(entryActionCheck.GroupToTournamentKey));
            var predict = $"[{TRandomPickEntryFields.TIdentityUserId}]='{entryActionCheck.UserId}' " +
                $"AND [{TRandomPickEntryFields.TGroupToTournamentKey}]='{entryActionCheck.GroupToTournamentKey}' " +
                $"AND [{TRandomPickEntryFields.TOfficialTournamentToGameTypeKey}]='{entryActionCheck.OfficialTournamentToGameTypeKey}'";
            var totalEntries = VEntry.SelectAllCountByPredict(predict);

            var dbTournament = TTournament.SelectOne(new TTournamentPrimaryKey(dbGroupToTournament?.TTournamentKey ?? Guid.Empty));

            switch (entryActionCheck.ActionType)
            {
                case EntryActionType.Create:
                    isAllowed = (totalEntries < dbGroupToTournament?.MaxEntriesPerPlayer) && dbTournament.IsEntryCRUDAllowed;
                    break;
                case EntryActionType.Read:
                    isAllowed = true;
                    break;
                case EntryActionType.Update:
                    isAllowed = (totalEntries <= dbGroupToTournament?.MaxEntriesPerPlayer) && dbTournament.IsEntryCRUDAllowed;
                    break;
                case EntryActionType.Delete:
                    isAllowed = false;
                    break;
                default:
                    break;
            }


            var totalUserEntries = VEntry.SelectAllCountByField("TIdentityUserId", entryActionCheck.UserId);

            return new EntryActionModel() { IsAllowed = isAllowed, CreatedEntries = totalEntries, MaxEntries = dbGroupToTournament?.MaxEntriesPerPlayer ?? 0, TotalCreatedEntries = totalUserEntries };
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task CheckIfEntryCRUDisAllowed(RandomPickEntryDTO entry)
        {
            var dbGroupToTournament = await TGroupToTournament.SelectOneAsync(new TGroupToTournamentPrimaryKey(entry.TGroupToTournamentKey));
            if (dbGroupToTournament != null)
            {
                var dbTournament =
                    await TTournament.SelectOneAsync(new TTournamentPrimaryKey(dbGroupToTournament.TTournamentKey));
                if (dbTournament != null)
                {
                    if (dbTournament is { IsStarted: true, IsFinished: false, IsEntryCRUDAllowed: true })
                    {
                        _logger.LogWarning($"Tournament is started but CRUD operations are done for entry {entry.Key} {entry.Name} ");
                    }

                    if (dbTournament is { IsStarted: false, IsFinished: true }) throw new Exception("Tournament finished!!");
                    if (dbTournament is { IsEntryCRUDAllowed: false }) throw new Exception("Tournament entry CRUD is not allowed!!");
                }
                else
                {
                    throw new Exception("Tournament does not exist!!");
                }
            }
            else
            {
                throw new Exception("GroupToTournament does not exist!!");
            }
        }

        /// <summary>
        /// Validates whether the current user is the owner of the specified random pick entry or has the necessary permissions to act on it.
        /// </summary>
        /// <param name="entry">The <see cref="RandomPickEntryDTO"/> object representing the random pick entry to validate.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        /// <exception cref="Exception">
        /// Thrown when the current user is not the owner of the entry and does not have the required permissions.
        /// </exception>
        private Task CheckIfEntryOwner(RandomPickEntryDTO entry)
        {
            if (HasOwnershipPrivileges(entry))
            {
                return Task.CompletedTask;
            }

            throw new Exception("User is not an owner of the entry!!!");
        }

        /// <summary>
        /// Validates whether the current user is either the owner of the specified entry 
        /// or has administrative privileges to perform actions on it.
        /// </summary>
        /// <param name="entry">The <see cref="RandomPickEntryDTO"/> instance representing the entry to validate.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        /// <exception cref="Exception">
        /// Thrown when the user is neither the owner of the entry nor an administrator with override permissions.
        /// </exception>
        private Task CheckIfEntryOwnerOrAdmin(RandomPickEntryDTO entry)
        {
            if (HasOwnershipPrivileges(entry))
            {
                return Task.CompletedTask;
            }

            throw new Exception("User is not an owner of the entry!!!");

        }

        /// <summary>
        /// Determines whether the current user may act on the supplied random pick entry either by owning it or by using an administrator override.
        /// </summary>
        private static bool HasOwnershipPrivileges(RandomPickEntryDTO entry)
        {
            if (entry.AccessUserId == null || entry.AccessUserId.Equals(Guid.Empty))
            {
                return true;
            }

            if (entry.TIdentityUserId.Equals(entry.AccessUserId))
            {
                return true;
            }

            if (entry.AllowAdminOverride && string.Equals(entry.AccessUserRole, "Administrator", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }
    }
}

