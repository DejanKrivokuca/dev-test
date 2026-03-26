using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Entries.Entries.Model;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.Entries.Model;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Ignyte.MOTB.DataAccess.FantasyEntries.Model;
using Ignyte.MOTB.DataAccess.FantasyEntries.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class FantasyEntryDLGDal : IFantasyEntryDal
    {
        private readonly ILogger<FantasyEntryDLGDal> _logger;
        private IFantasyDraftedTeamDal _fantasyDraftedTeamDal;

        public FantasyEntryDLGDal(ILogger<FantasyEntryDLGDal> logger, IFantasyDraftedTeamDal fantasyDraftedTeamDal)
        {
            _logger = logger;
            _fantasyDraftedTeamDal = fantasyDraftedTeamDal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<FantasyEntryDTO>> FetchAsync()
        {
            var dbFantasyEntries = await TFantasyEntry.SelectAllAsync();
            var result = dbFantasyEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<FantasyEntryDTO> Fetch()
        {
            var dbFantasyEntries = TFantasyEntry.SelectAll();
            var result = dbFantasyEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<FantasyEntryDTO>> FetchAsync(string nameFilter)
        {
            var dbFantasyEntries = await TFantasyEntry.SelectByFieldAsync("Name", nameFilter);
            var result = dbFantasyEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<FantasyEntryDTO> Fetch(string nameFilter)
        {
            var dbFantasyEntries = TFantasyEntry.SelectByField("Name", nameFilter);
            var result = dbFantasyEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fantasyEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<FantasyEntryListWithTotalCountModel> FetchAsyncPaged(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject)
        {
            if (fantasyEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (fantasyEntryListQueryPageObject.Take <= 0) return new FantasyEntryListWithTotalCountModel();

                var predict = CreatePredict(fantasyEntryListQueryPageObject);

                var dbFantasyEntryTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(fantasyEntryListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbFantasyEntryTotalCount / (int)fantasyEntryListQueryPageObject.Take);

                var pageSize = fantasyEntryListQueryPageObject.Take;
                var goToPage = (fantasyEntryListQueryPageObject.Take + fantasyEntryListQueryPageObject.Skip) /
                               fantasyEntryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbFantasyEntryDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new FantasyEntryListWithTotalCountModel()
                { TotalCount = dbFantasyEntryTotalCount, FantasyEntryList = dbFantasyEntryDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fantasyEntryListQueryPageObject.Take}, pageCountParameter: {fantasyEntryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fantasyEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public FantasyEntryListWithTotalCountModel FetchPaged(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject)
        {
            if (fantasyEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (fantasyEntryListQueryPageObject.Take <= 0) return new FantasyEntryListWithTotalCountModel();

                var predict = CreatePredict(fantasyEntryListQueryPageObject);
                var dbFantasyEntryTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(fantasyEntryListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbFantasyEntryTotalCount / (int)fantasyEntryListQueryPageObject.Take);

                var pageSize = fantasyEntryListQueryPageObject.Take;
                var goToPage = (fantasyEntryListQueryPageObject.Take + fantasyEntryListQueryPageObject.Skip) /
                               fantasyEntryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbFantasyEntryDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new FantasyEntryListWithTotalCountModel()
                { TotalCount = dbFantasyEntryTotalCount, FantasyEntryList = dbFantasyEntryDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fantasyEntryListQueryPageObject.Take}, pageCountParameter: {fantasyEntryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fantasyEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject)
        {
            if (fantasyEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (fantasyEntryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(fantasyEntryListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fantasyEntryListQueryPageObject.Take}, pageCountParameter: {fantasyEntryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fantasyEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject)
        {
            if (fantasyEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (fantasyEntryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(fantasyEntryListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {fantasyEntryListQueryPageObject.Take}, pageCountParameter: {fantasyEntryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<FantasyEntryDTO> FetchAsync(Guid key)
        {
            var dbFantasyEntry = await TFantasyEntry.SelectOneAsync(new TFantasyEntryPrimaryKey(key));
            if (dbFantasyEntry == null)
                throw new DataNotFoundException("Fantasy Entry");
            var result = CreateDTO(dbFantasyEntry);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public FantasyEntryDTO Fetch(Guid key)
        {
            var dbFantasyEntry = TFantasyEntry.SelectOne(new TFantasyEntryPrimaryKey(key));
            if (dbFantasyEntry == null)
                throw new DataNotFoundException("Fantasy Entry");
            var result = CreateDTO(dbFantasyEntry);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="officialTournamentToGameTypeKey"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<List<FantasyEntryDTO>> FetchAsync(Guid userId, Guid officialTournamentToGameTypeKey)
        {
            var dbFantasyEntries = await TFantasyEntry.SelectByPredictAsync($"[TIdentityUserId] like '{userId}' AND [TOfficialTournamentToGameTypeKey] like '{officialTournamentToGameTypeKey}'");
            var result = dbFantasyEntries.Select(r => CreateDTO(r));

            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="officialTournamentToGameTypeKey"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public List<FantasyEntryDTO> Fetch(Guid userId, Guid officialTournamentToGameTypeKey)
        {
            var dbFantasyEntries = TFantasyEntry.SelectByPredict($"[TIdentityUserId] like '{userId}' AND [TOfficialTournamentToGameTypeKey] like '{officialTournamentToGameTypeKey}'");
            var result = dbFantasyEntries.Select(r => CreateDTO(r));

            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public List<(Guid WinnerTeamKey, string WinnerTeamName)> FetchWinnersForEntry(Guid key)
        {
            var dbWinners = TFantasyEntry.SelectWinnersForEntry(key);
            return dbWinners;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<List<(Guid WinnerTeamKey, string WinnerTeamName)>> FetchWinnersForEntryAsync(Guid key)
        {
            var dbWinners = await TFantasyEntry.SelectWinnersForEntryAsync(key);
            return dbWinners;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public async Task<FantasyEntryDTO> InsertAsync(FantasyEntryDTO entry)
        {
            _logger.LogInformation("Insert Fantasy Entry started. Name: {EntryName}, UserId: {UserId}, GroupToTournamentKey: {GttKey}, Teams: {TeamCount}",
                entry.Name, entry.TIdentityUserId, entry.TGroupToTournamentKey, entry.FantasyDraftedTeamList.Count);

            if (entry.FantasyDraftedTeamList.Count < 1)
            {
                throw new Exception("Fantasy entry insert is not allowed for empty team list");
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
                    OfficialTournamentToGameTypeKey = entry.TOfficialTournamentToGameTypeKey ?? Guid.Empty
                };
                var entryAction = InsertIsAllowed(entryActionCheck);
                if (!entryAction.IsAllowed)
                {
                    throw new Exception("Fantasy entry insert is not allowed");
                }

                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwner(entry);

                var dbEntry = new TFantasyEntry()
                {
                    TIdentityUserId = entry.TIdentityUserId,
                    TOfficialTournamentToGameTypeKey = entry.TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = entry.TGroupToTournamentKey,
                    Name = entry.Name,
                    DateTimeEntered = entry.DateTimeEntered,
                    DateTimeUpdated = entry.DateTimeUpdated ?? DateTime.Now,
                    CreatedBy = entry.CreatedBy,
                };
                await dbEntry.InsertAsync(true);

                entry.Key = dbEntry.Key;
                foreach (var fantasyDraftedTeam in entry.FantasyDraftedTeamList)
                {
                    fantasyDraftedTeam.FantasyEntryKey = entry.Key ?? Guid.Empty;

                    var dbFantasyDraftedTeam = new TFantasyDraftedTeam()
                    {
                        TFantasyEntryKey = fantasyDraftedTeam.FantasyEntryKey,
                        TTeamKey = fantasyDraftedTeam.TeamKey,
                        CreatedBy = fantasyDraftedTeam.CreatedBy,
                    };
                    await dbFantasyDraftedTeam.InsertAsync(true);

                    fantasyDraftedTeam.Key = dbFantasyDraftedTeam.Key;
                    // Using directly the DAL to insert the child object
                    // Created SQL error due to transaction overlapings
                    // For that reasong instead of method call, the code is inlined
                    //await _fantasyDraftedTeamDal.InsertAsync(fantasyDraftedTeam);
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                var objectAsString = JsonConvert.SerializeObject(entry, new JsonSerializerSettings() { MaxDepth = 5 });
                _logger.LogInformation(objectAsString);
                _logger.LogError("Insert Fantasy Entry failed with {ExceptionObject} for entry {FantasyEntryObject}", ex, objectAsString);
                throw;
            }

            return await Task.FromResult(entry);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public async Task<FantasyEntryDTO> UpdateAsync(FantasyEntryDTO entry)
        {
            if (entry.FantasyDraftedTeamList.Count < 1)
            {
                throw new Exception("Fantasy entry update is not allowed for empty team list");
            }
            
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwner(entry);

                if (await TFantasyEntry.ExistsAsync(new TFantasyEntryPrimaryKey(entry.Key)))
                {
                    var dbEntry = await TFantasyEntry.SelectOneAsync(new TFantasyEntryPrimaryKey(entry.Key));
                    if (dbEntry != null)
                    {
                        dbEntry.TIdentityUserId = entry.TIdentityUserId;
                        dbEntry.TOfficialTournamentToGameTypeKey = entry.TOfficialTournamentToGameTypeKey;
                        dbEntry.TGroupToTournamentKey = entry.TGroupToTournamentKey;
                        dbEntry.Name = entry.Name;
                        dbEntry.DateTimeEntered = entry.DateTimeEntered;
                        dbEntry.DateTimeUpdated = entry.DateTimeUpdated ?? DateTime.Now;
                        dbEntry.LastUpdatedBy = entry.LastUpdatedBy;
                        await dbEntry.UpdateAsync();
                    }
                }

                // Fantasy drafted team update

                // Remove deleted teams
                var currentFTDList = await TFantasyDraftedTeam.SelectAllByForeignKeyTFantasyEntryKeyAsync(new TFantasyEntryPrimaryKey(entry.Key));
                foreach (var ftd in currentFTDList)
                {
                    if (!entry.FantasyDraftedTeamList.Select(x => x.Key).Contains(ftd.Key))
                    {
                        var ftdDbEntry = await TFantasyDraftedTeam.SelectOneAsync(new TFantasyDraftedTeamPrimaryKey(ftd.Key));
                        if (ftdDbEntry != null)
                        {
                            await ftdDbEntry.DeleteAsync();
                        }
                    }
                }

                // Update existing and add new teams
                foreach (var fantasyDraftedTeam in entry.FantasyDraftedTeamList)
                {
                    if (fantasyDraftedTeam.Key != null && fantasyDraftedTeam.Key != Guid.Empty)
                    {
                        var fantasyTeamDbEntry = await TFantasyDraftedTeam.SelectOneAsync(new TFantasyDraftedTeamPrimaryKey(fantasyDraftedTeam.Key));
                        if (fantasyTeamDbEntry != null)
                        {
                            // Existing fantasy team
                            fantasyTeamDbEntry.LastUpdatedBy = fantasyDraftedTeam.LastUpdatedBy;
                            await fantasyTeamDbEntry.UpdateAsync();
                        }
                    }
                    else
                    {
                        // Add new fantasy team
                        fantasyDraftedTeam.FantasyEntryKey = entry.Key ?? Guid.Empty;

                        // Check for Guid.empty keys                        
                        var dbFantasyDraftedTeam = new TFantasyDraftedTeam()
                        {
                            TFantasyEntryKey = fantasyDraftedTeam.FantasyEntryKey,
                            TTeamKey = fantasyDraftedTeam.TeamKey,
                            CreatedBy = fantasyDraftedTeam.CreatedBy,
                        };
                        await dbFantasyDraftedTeam.InsertAsync(true);
                    }
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update Fantasy Entry failed with {ex}");
                throw;
            }

            return await Task.FromResult(entry);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task CheckIfEntryCRUDisAllowed(FantasyEntryDTO entry)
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
        /// Verifies if the current user is the owner of the specified fantasy entry or has the necessary permissions to access it.
        /// </summary>
        /// <param name="entry">The fantasy entry to check ownership for.</param>
        /// <returns>A completed <see cref="Task"/> if the user is the owner or has the required permissions; otherwise, throws an exception.</returns>
        /// <exception cref="Exception">Thrown when the user is not the owner of the entry and lacks the required permissions.</exception>
        private Task CheckIfEntryOwner(FantasyEntryDTO entry)
        {
            if (HasOwnershipPrivileges(entry))
            {
                return Task.CompletedTask;
            }

            throw new Exception("User is not an owner of the entry!!!");
        }


        /// <summary>
        /// Validates whether the current user is either the owner of the fantasy entry or an administrator with override permissions.
        /// </summary>
        /// <param name="entry">The <see cref="FantasyEntryDTO"/> object representing the fantasy entry to be validated.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        /// <exception cref="Exception">
        /// Thrown when the user is neither the owner of the entry nor an administrator with override permissions.
        /// </exception>
        private Task CheckIfEntryOwnerOrAdmin(FantasyEntryDTO entry)
        {
            if (HasOwnershipPrivileges(entry))
            {
                return Task.CompletedTask;
            }

            throw new Exception("User is not an owner of the entry!!!");
        }

        /// <summary>
        /// Determines whether the current user may act on the supplied fantasy entry either by owning it or by using an administrator override.
        /// </summary>
        private static bool HasOwnershipPrivileges(FantasyEntryDTO entry)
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            var elementDeleted = false;

            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {

                if (await TFantasyEntry.ExistsAsync(new TFantasyEntryPrimaryKey(key)))
                {
                    await TFantasyDraftedTeam.DeleteAllByForeignKeyTFantasyEntryKeyAsync(
                        new TFantasyEntryPrimaryKey(key));
                    await TFantasyEntry.DeleteAsync(new TFantasyEntryPrimaryKey(key));
                }

                TransactionHelper.CommitTransaction();
                elementDeleted = true;
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete Fantasy Entry failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(elementDeleted);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(FantasyEntryDTO entry)
        {
            var elementDeleted = false;

            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwnerOrAdmin(entry);

                if (await TFantasyEntry.ExistsAsync(new TFantasyEntryPrimaryKey(entry.Key)))
                {
                    await TFantasyDraftedTeam.DeleteAllByForeignKeyTFantasyEntryKeyAsync(
                        new TFantasyEntryPrimaryKey(entry.Key));
                    await TFantasyEntry.DeleteAsync(new TFantasyEntryPrimaryKey(entry.Key));
                }

                TransactionHelper.CommitTransaction();
                elementDeleted = true;
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete Fantasy Entry failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(elementDeleted);
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="fantasyEntryListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(fantasyEntryListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{fantasyEntryListQueryPageObject.SortBy}]{GetSortDirection(fantasyEntryListQueryPageObject.SortDirection)}";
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
                return await TFantasyEntry.SelectAllCountAsync();
            }
            else
            {
                return await TFantasyEntry.SelectAllCountByPredictAsync(predict);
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
                return TFantasyEntry.SelectAllCount();
            }
            else
            {
                return TFantasyEntry.SelectAllCountByPredict(predict);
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
        private static async Task<List<FantasyEntryDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TFantasyEntry.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TFantasyEntry.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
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
        private static List<FantasyEntryDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TFantasyEntry.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TFantasyEntry.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a FantasyEntryDTO from a TFantasyEntry entity.
        /// </summary>
        /// <param name="r">The TFantasyEntry entity.</param>
        /// <returns>A new FantasyEntryDTO instance.</returns>
        private static FantasyEntryDTO CreateDTO(TFantasyEntry r)
        {
            return new FantasyEntryDTO
            {
                Key = r.Key,
                TIdentityUserId = r.TIdentityUserId,
                TOfficialTournamentToGameTypeKey = r.TOfficialTournamentToGameTypeKey,
                TGroupToTournamentKey = r.TGroupToTournamentKey,
                Name = r.Name,
                DateTimeEntered = r.DateTimeEntered,
                DateTimeUpdated = r.DateTimeUpdated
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
        /// <param name="fantasyEntryListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject)
        {
            //return $"[Name] LIKE '%{fantasyEntryListQueryPageObject.NameSearchTerm}%' AND [Value] LIKE '%{fantasyEntryListQueryPageObject.ValueSearchTerm}%' AND [Description] LIKE '%{fantasyEntryListQueryPageObject.DescriptionSearchTerm}%'";
            return string.Empty;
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
            var predict = $"[{TFantasyEntryFields.TIdentityUserId}]='{entryActionCheck.UserId}' " +
                $"AND [{TFantasyEntryFields.TGroupToTournamentKey}]='{entryActionCheck.GroupToTournamentKey}' " +
                $"AND [{TFantasyEntryFields.TOfficialTournamentToGameTypeKey}]='{entryActionCheck.OfficialTournamentToGameTypeKey}'";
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
    }
}
