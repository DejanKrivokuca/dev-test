using Ignyte.MOTB.DataAccess;
using Microsoft.Extensions.Logging;
using Ignyte.MOTB.DataAccess.Games;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Model;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Query;
using Ignyte.MOTB.DataAccess.Entries.Model;
using Ignyte.MOTB.DataAccess.Entries.Entries.Model;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class TraditionalEntryDLGDal : ITraditionalEntryDal
    {
        private ILogger<TraditionalEntryDLGDal> _logger;
        private IGameDal _gameDal;


        public TraditionalEntryDLGDal(ILogger<TraditionalEntryDLGDal> logger, IGameDal gameDal)
        {
            _logger = logger;
            _gameDal = gameDal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<TraditionalEntryDTO>> FetchAsync()
        {
            var dbEntries = await TTraditionalEntry.SelectAllAsync();
            var result = dbEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<TraditionalEntryDTO> Fetch()
        {
            var dbEntries = TTraditionalEntry.SelectAll();
            var result = dbEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<TraditionalEntryDTO>> FetchAsync(string nameFilter)
        {
            var dbTraditionalEntries = await TTraditionalEntry.SelectByFieldAsync("Name", nameFilter);
            var result = dbTraditionalEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<TraditionalEntryDTO> Fetch(string nameFilter)
        {
            var dbTraditionalEntries = TTraditionalEntry.SelectByField("Name", nameFilter);
            var result = dbTraditionalEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="traditionalEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TraditionalEntryListWithTotalCountModel> FetchAsyncPaged(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject)
        {
            if (traditionalEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (traditionalEntryListQueryPageObject.Take <= 0) return new TraditionalEntryListWithTotalCountModel();

                var predict = CreatePredict(traditionalEntryListQueryPageObject);

                var dbTraditionalEntryTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(traditionalEntryListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbTraditionalEntryTotalCount / (int)traditionalEntryListQueryPageObject.Take);

                var pageSize = traditionalEntryListQueryPageObject.Take;
                var goToPage = (traditionalEntryListQueryPageObject.Take + traditionalEntryListQueryPageObject.Skip) /
                               traditionalEntryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbTraditionalEntryDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new TraditionalEntryListWithTotalCountModel()
                { TotalCount = dbTraditionalEntryTotalCount, TraditionalEntryList = dbTraditionalEntryDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {traditionalEntryListQueryPageObject.Take}, pageCountParameter: {traditionalEntryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="traditionalEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public TraditionalEntryListWithTotalCountModel FetchPaged(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject)
        {
            if (traditionalEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (traditionalEntryListQueryPageObject.Take <= 0) return new TraditionalEntryListWithTotalCountModel();

                var predict = CreatePredict(traditionalEntryListQueryPageObject);
                var dbTraditionalEntryTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(traditionalEntryListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbTraditionalEntryTotalCount / (int)traditionalEntryListQueryPageObject.Take);

                var pageSize = traditionalEntryListQueryPageObject.Take;
                var goToPage = (traditionalEntryListQueryPageObject.Take + traditionalEntryListQueryPageObject.Skip) /
                               traditionalEntryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbTraditionalEntryDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                return new TraditionalEntryListWithTotalCountModel()
                { TotalCount = dbTraditionalEntryTotalCount, TraditionalEntryList = dbTraditionalEntryDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {traditionalEntryListQueryPageObject.Take}, pageCountParameter: {traditionalEntryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="traditionalEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject)
        {
            if (traditionalEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (traditionalEntryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(traditionalEntryListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {traditionalEntryListQueryPageObject.Take}, pageCountParameter: {traditionalEntryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="traditionalEntryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject)
        {
            if (traditionalEntryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (traditionalEntryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(traditionalEntryListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {traditionalEntryListQueryPageObject.Take}, pageCountParameter: {traditionalEntryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<TraditionalEntryDTO> FetchAsync(Guid key)
        {
            var dbTraditionalEntry = await TTraditionalEntry.SelectOneAsync(new TTraditionalEntryPrimaryKey(key));
            if (dbTraditionalEntry == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTO(dbTraditionalEntry);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public TraditionalEntryDTO Fetch(Guid key)
        {
            var dbEntry = TTraditionalEntry.SelectOne(new TTraditionalEntryPrimaryKey(key));
            if (dbEntry == null)
                throw new DataNotFoundException("Traditional Entry");
            var result =
                new TraditionalEntryDTO
                {
                    Key = dbEntry.Key,
                    TIdentityUserId = dbEntry.TIdentityUserId,
                    TBracketKey = dbEntry.TBracketKey,
                    TOfficialTournamentToGameTypeKey = dbEntry.TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = dbEntry.TGroupToTournamentKey,
                    Name = dbEntry.Name,
                    DateTimeEntered = dbEntry.DateTimeEntered,
                    DateTimeUpdated = dbEntry.DateTimeUpdated
                };

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="officialTournamentToGameTypeKey"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<List<TraditionalEntryDTO>> FetchAsync(Guid userId, Guid officialTournamentToGameTypeKey)
        {
            var dbTraditionalEntries = await TTraditionalEntry.SelectByPredictAsync($"[TIdentityUserId] like '{userId}' AND [TOfficialTournamentToGameTypeKey] like '{officialTournamentToGameTypeKey}'");
            var result = dbTraditionalEntries.Select(r => CreateDTO(r));

            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="officialTournamentToGameTypeKey"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public List<TraditionalEntryDTO> Fetch(Guid userId, Guid officialTournamentToGameTypeKey)
        {
            var dbTraditionalEntries = TTraditionalEntry.SelectByPredict($"[TIdentityUserId] like '{userId}' AND [TOfficialTournamentToGameTypeKey] like '{officialTournamentToGameTypeKey}'");
            var result = dbTraditionalEntries.Select(r => CreateDTO(r));

            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public List<(Guid WinnerTeamKey, string WinnerTeamName)> FetchWinnersForEntry(Guid key)
        {
            var dbWinners = TTraditionalEntry.SelectWinnersForEntry(key);
            return dbWinners;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<List<(Guid WinnerTeamKey, string WinnerTeamName)>> FetchWinnersForEntryAsync(Guid key)
        {
            var dbWinners = await TTraditionalEntry.SelectWinnersForEntryAsync(key);
            return dbWinners;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public async Task<TraditionalEntryDTO> InsertAsync(TraditionalEntryDTO entry)
        {
            _logger.LogInformation("Insert Traditional Entry started. Name: {EntryName}, UserId: {UserId}, GroupToTournamentKey: {GttKey}, Games: {GameCount}",
                entry.Name, entry.TIdentityUserId, entry.TGroupToTournamentKey, entry.GameList.Count);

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
                var entryAction = this.InsertIsAllowed(entryActionCheck);

                //var entryAction = this.InsertIsAllowed(entry.TIdentityUserId, entry.TGroupToTournamentKey ?? Guid.Empty, entry.TOfficialTournamentToGameTypeKey ?? Guid.Empty);
                if (!entryAction.IsAllowed)
                {
                    throw new Exception("Maximum number of entries is already created");
                }

                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwner(entry);

                // Create bracket
                var dbBracket = new TBracket()
                {
                    CreatedBy = entry.CreatedBy,
                };

                await dbBracket.InsertAsync(true);

                // Create traditional entry
                var dbEntry = new TTraditionalEntry()
                {
                    TIdentityUserId = entry.TIdentityUserId,
                    TBracketKey = dbBracket.Key!.Value,
                    TOfficialTournamentToGameTypeKey = entry.TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = entry.TGroupToTournamentKey,
                    Name = entry.Name,
                    DateTimeEntered = entry.DateTimeEntered,
                    DateTimeUpdated = entry.DateTimeUpdated ?? DateTime.Now,
                    CreatedBy = entry.CreatedBy,
                };
                await dbEntry.InsertAsync(true);

                entry.Key = dbEntry.Key;

                // Create games for the bracket
                foreach (var game in entry.GameList)
                {
                    var dbGame = new TGame()
                    {
                        Key = game.Key,
                        TBracketKey = dbBracket.Key!.Value,
                        Team1TTeamKey = game.Team1TTeamKey,
                        Team2TTeamKey = game.Team2TTeamKey,
                        Team1PreviousTGameKey = game.Team1PreviousTGameKey,
                        Team2PreviousTGameKey = game.Team2PreviousTGameKey,
                        WinnerTTeamKey = game.WinnerTTeamKey,
                        Team1Score = game.Team1Score,
                        Team2Score = game.Team2Score,
                        DateTimeStart = game.DateTimeStart,
                        RoundNumber = game.RoundNumber,
                        GameNumber = game.GameNumber
                    };

                    await dbGame.InsertAsync(true);
                }

                dbBracket.IsCompleted = entry.GameList.All(game => game.WinnerTTeamKey != null);
                await dbBracket.UpdateAsync();

                // Validate input data, compare if masterbracketId from dto is same as it is from tournament
                // TODOI

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                _logger.LogError("Insert Traditional Entry failed with {ExceptionObject}", ex);
                TransactionHelper.RollbackTransaction();
                throw;
            }

            return await Task.FromResult(entry);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public async Task<TraditionalEntryDTO> UpdateAsync(TraditionalEntryDTO entry)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwner(entry);

                if (await TTraditionalEntry.ExistsAsync(new TTraditionalEntryPrimaryKey(entry.Key)))
                {
                    var dbEntry = await TTraditionalEntry.SelectOneAsync(new TTraditionalEntryPrimaryKey(entry.Key));
                    if (dbEntry != null)
                    {
                        dbEntry.TIdentityUserId = entry.TIdentityUserId;
                        dbEntry.TBracketKey = entry.TBracketKey;
                        dbEntry.TOfficialTournamentToGameTypeKey = entry.TOfficialTournamentToGameTypeKey;
                        dbEntry.TGroupToTournamentKey = entry.TGroupToTournamentKey;
                        dbEntry.Name = entry.Name;
                        dbEntry.DateTimeEntered = entry.DateTimeEntered;
                        dbEntry.DateTimeUpdated = entry.DateTimeUpdated ?? DateTime.Now;
                        dbEntry.LastUpdatedBy = entry.LastUpdatedBy;
                        await dbEntry.UpdateAsync();
                    }
                }

                foreach (var game in entry.GameList)
                {
                    await _gameDal.UpdateAsync(game);
                }


                var dbBracket = await TBracket.SelectOneAsync(new TBracketPrimaryKey(entry.TBracketKey));
                if (dbBracket != null)
                {
                    dbBracket.IsCompleted = entry.GameList.All(game => game.WinnerTTeamKey != null);
                    await dbBracket.UpdateAsync();
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Update Traditional Entry failed with {ExceptionObject}", ex);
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
        private async Task CheckIfEntryCRUDisAllowed(TraditionalEntryDTO entry)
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
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        /// <summary>
        /// Enforces that only the entry owner or (when explicitly allowed) an administrator may continue.
        /// </summary>
        private Task CheckIfEntryOwner(TraditionalEntryDTO entry)
        {
            if (HasOwnershipPrivileges(entry))
            {
                return Task.CompletedTask;
            }

            throw new Exception("User is not an owner of the entry!!!");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        /// <summary>
        /// Owner/admin validation used on update/delete paths.
        /// </summary>
        private Task CheckIfEntryOwnerOrAdmin(TraditionalEntryDTO entry)
        {
            if (HasOwnershipPrivileges(entry))
            {
                return Task.CompletedTask;
            }

            throw new Exception("User is not an owner of the entry!!!");

        }

        /// <summary>
        /// Determines whether the current user may act on the supplied traditional entry either by owning it or by using an administrator override.
        /// </summary>
        private static bool HasOwnershipPrivileges(TraditionalEntryDTO entry)
        {
            if (entry.AccessUserId == null || entry.AccessUserId.Equals(Guid.Empty))
            {
                return true;
            }

            if (entry.TIdentityUserId.Equals(entry.AccessUserId))
            {
                return true;
            }

            if (entry.AllowAdminOverride && string.Equals(entry.AccessUserRole, "Administrator", System.StringComparison.OrdinalIgnoreCase))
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
                if (await TTraditionalEntry.ExistsAsync(new TTraditionalEntryPrimaryKey(key)))
                {
                    await TTraditionalEntry.DeleteAsync(new TTraditionalEntryPrimaryKey(key));
                }

                TransactionHelper.CommitTransaction();
                elementDeleted = true;
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete Traditional Entry failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(elementDeleted);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(TraditionalEntryDTO entry)
        {
            var elementDeleted = false;

            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                await CheckIfEntryCRUDisAllowed(entry);
                await CheckIfEntryOwnerOrAdmin(entry);

                if (await TTraditionalEntry.ExistsAsync(new TTraditionalEntryPrimaryKey(entry.Key)))
                {
                    await TTraditionalEntry.DeleteAsync(new TTraditionalEntryPrimaryKey(entry.Key));
                }

                TransactionHelper.CommitTransaction();
                elementDeleted = true;
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete Traditional Entry failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(elementDeleted);
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="traditionalEntryListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(traditionalEntryListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{traditionalEntryListQueryPageObject.SortBy}]{GetSortDirection(traditionalEntryListQueryPageObject.SortDirection)}";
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
                return await TTraditionalEntry.SelectAllCountAsync();
            }
            else
            {
                return await TTraditionalEntry.SelectAllCountByPredictAsync(predict);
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
                return TTraditionalEntry.SelectAllCount();
            }
            else
            {
                return TTraditionalEntry.SelectAllCountByPredict(predict);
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
        private static async Task<List<TraditionalEntryDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TTraditionalEntry.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TTraditionalEntry.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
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
        private static List<TraditionalEntryDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TTraditionalEntry.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TTraditionalEntry.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Creates a TraditionalEntryDTO from a TTraditionalEntry entity.
        /// </summary>
        /// <param name="r">The TTraditionalEntry entity.</param>
        /// <returns>A new TraditionalEntryDTO instance.</returns>
        private static TraditionalEntryDTO CreateDTO(TTraditionalEntry r)
        {
            return new TraditionalEntryDTO
            {
                Key = r.Key,
                Name = r.Name,
                TIdentityUserId = r.TIdentityUserId,
                TBracketKey = r.TBracketKey,
                TOfficialTournamentToGameTypeKey = r.TOfficialTournamentToGameTypeKey,
                TGroupToTournamentKey = r.TGroupToTournamentKey,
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
        /// <param name="traditionalEntryListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject)
        {
            //return $"[Name] LIKE '%{traditionalEntryListQueryPageObject.NameSearchTerm}%' AND [Value] LIKE '%{traditionalEntryListQueryPageObject.ValueSearchTerm}%' AND [Description] LIKE '%{traditionalEntryListQueryPageObject.DescriptionSearchTerm}%'";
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
            var predict = $"[{TTraditionalEntryFields.TIdentityUserId}]='{entryActionCheck.UserId}' " +
                $"AND [{TTraditionalEntryFields.TGroupToTournamentKey}]='{entryActionCheck.GroupToTournamentKey}' " +
                $"AND [{TTraditionalEntryFields.TOfficialTournamentToGameTypeKey}]='{entryActionCheck.OfficialTournamentToGameTypeKey}'";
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
