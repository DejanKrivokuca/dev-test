using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Models;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.DataLayer.Other;

using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataLayer.Extensions;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class TournamentDLGDal : ITournamentDal
    {
        private readonly ILogger<TournamentDLGDal> _logger;
        public TournamentDLGDal(ILogger<TournamentDLGDal> logger)
        {
            _logger = logger;
        }
        /// <summary>
        /// Async fetch of all elements
        /// </summary>
        /// <returns></returns>
        public async Task<List<TournamentDTO>> FetchAsync()
        {
            var dbTournaments = await TTournament.SelectAllAsync();
            var result = from dbTournament in dbTournaments
                         select CreateDTOForFetch(dbTournament);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of all elements
        /// </summary>
        /// <returns></returns>
        public List<TournamentDTO> Fetch()
        {
            var dbTournaments = TTournament.SelectAll();
            var result = from dbTournament in dbTournaments
                         select CreateDTOForFetch(dbTournament);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<TournamentDTO>> FetchAsync(string nameFilter)
        {
            var dbTournaments = await TTournament.SelectByFieldAsync("Name", nameFilter);
            var result = from dbTournament in dbTournaments
                         select CreateDTOForFetch(dbTournament);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<TournamentDTO> Fetch(string nameFilter)
        {
            var dbTournaments = TTournament.SelectByField("Name", nameFilter);
            var result = from dbTournament in dbTournaments
                         select CreateDTOForFetch(dbTournament);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<TournamentDTO> FetchAsync(Guid key)
        {
            var dbTournament = await TTournament.SelectOneAsync(new TTournamentPrimaryKey(key));
            if (dbTournament == null)
                throw new DataNotFoundException("TTournament");
            var result = CreateDTOForFetch(dbTournament);

            return result;
        }

        /// <summary>
        /// Fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public TournamentDTO Fetch(Guid key)
        {
            var dbTournament = TTournament.SelectOne(new TTournamentPrimaryKey(key));
            if (dbTournament == null)
                throw new DataNotFoundException("TTournament");
            var result = CreateDTOForFetch(dbTournament);

            return result;
        }

        /// <summary>
        /// Async paged fetch filtered by predict
        /// </summary>
        /// <param name="tournamentListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TournamentListWithTotalCountModel> FetchPagedAsync(TournamentListQueryPageObject tournamentListQueryPageObject)
        {
            if (tournamentListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (tournamentListQueryPageObject.Take <= 0) return new TournamentListWithTotalCountModel();

                var predict = CreatePredict(tournamentListQueryPageObject); ;

                var dbTournamentTotalCount = await GetCountOverPredictAsync(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = GetSortByWithDirection(tournamentListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbTournamentTotalCount / (int)tournamentListQueryPageObject.Take);

                var pageSize = tournamentListQueryPageObject.Take;
                var goToPage = (tournamentListQueryPageObject.Take + tournamentListQueryPageObject.Skip) /
                               tournamentListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbTournamentDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new TournamentListWithTotalCountModel()
                { TotalCount = dbTournamentTotalCount, TournamentList = dbTournamentDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {tournamentListQueryPageObject.Take}, pageCountParameter: {tournamentListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Paged fetch filtered by predict
        /// </summary>
        /// <param name="tournamentListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public TournamentListWithTotalCountModel FetchPaged(TournamentListQueryPageObject tournamentListQueryPageObject)
        {
            if (tournamentListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (tournamentListQueryPageObject.Take <= 0) return new TournamentListWithTotalCountModel();

                var predict = CreatePredict(tournamentListQueryPageObject);
                var dbTournamentTotalCount = GetCountOverPredict(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = GetSortByWithDirection(tournamentListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbTournamentTotalCount / (int)tournamentListQueryPageObject.Take);

                var pageSize = tournamentListQueryPageObject.Take;
                var goToPage = (tournamentListQueryPageObject.Take + tournamentListQueryPageObject.Skip) /
                               tournamentListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbTournamentDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new TournamentListWithTotalCountModel()
                { TotalCount = dbTournamentTotalCount, TournamentList = dbTournamentDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {tournamentListQueryPageObject.Take}, pageCountParameter: {tournamentListQueryPageObject.Skip}");
        }


        /// <summary>
        /// Async fetch of total count filtered by predict
        /// </summary>
        /// <param name="tournamentListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(TournamentListQueryPageObject tournamentListQueryPageObject)
        {
            if (tournamentListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (tournamentListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(tournamentListQueryPageObject);
                return await GetCountOverPredictAsync(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {tournamentListQueryPageObject.Take}, pageCountParameter: {tournamentListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Fetch of total count filtered by predict
        /// </summary>
        /// <param name="tournamentListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(TournamentListQueryPageObject tournamentListQueryPageObject)
        {
            if (tournamentListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (tournamentListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(tournamentListQueryPageObject);
                return GetCountOverPredict(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {tournamentListQueryPageObject.Take}, pageCountParameter: {tournamentListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Async insert
        /// </summary>
        /// <param name="tournament"></param>
        /// <returns></returns>
        public async Task<TournamentDTO> InsertAsync(TournamentDTO tournament)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                var dbBracket = new TBracket()
                {
                    DateTimeCreated = DateTime.Now,
                    DateTimeUpdated = null,
                    IsCompleted = false,
                    CreatedBy = tournament.CreatedBy
                };
                await dbBracket.InsertAsync(true);

                var dbTournament =
                    new TTournament()
                    {
                        Name = tournament.Name,
                        DateTimeStart = tournament.DateTimeStart,
                        DateTimeEnd = tournament.DateTimeEnd,
                        EntryStartDateTime = tournament.EntryStartDateTime,
                        EntryEndDateTime = tournament.EntryEndDateTime,
                        Year = tournament.Year,
                        TSportKey = tournament.TSportKey,
                        MasterTBracketKey = dbBracket.Key!.Value,
                        TBracketSizeKey = tournament.TBracketSizeKey,
                        MaxEntriesPerPlayer = tournament.MaxEntriesPerPlayer,
                        IsPublished = tournament.IsPublished,
                        CreatedBy = tournament.CreatedBy,
                    };

                await dbTournament.InsertAsync(true);
                tournament.Key = dbTournament.Key;

                // Insert 3 Official Tournament to Game Type record
                foreach (var item in tournament.OfficialTournamentToGameTypeDTOList)
                {
                    var dbMessageBoard = new TMessageBoard()
                    {
                        CreatedBy = tournament.CreatedBy
                    };
                    await dbMessageBoard.InsertAsync(true);

                    var dbTOfficialTournamentToGameType = new TOfficialTournamentToGameType()
                    {
                        TTournamentKey = dbTournament.Key!.Value,
                        TGameTypeKey = item.TGameTypeKey,
                        TMessageBoard = dbMessageBoard.Key!.Value,
                        IsPlayableOfficially = item.IsPlayableOfficially,
                        IsPlayableByGroup = item.IsPlayableByGroup,
                        FantasySalaryCup = item.FantasySalaryCup,
                        Prizepool = item.Prizepool,
                        CreatedBy = tournament.CreatedBy,
                        ShowTeamRecords = item.ShowTeamRecords,
                        MaxSpinCount = item.MaxSpinCount
                    };

                    await dbTOfficialTournamentToGameType.InsertAsync(true);
                }

                // Automatically connect tournament to System Group for all 3 GameTypes
                await CreateSystemGroupToTournamentEntries(dbTournament.Key!.Value, tournament);

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(tournament);
        }

        /// <summary>
        /// Async update
        /// </summary>
        /// <param name="tournament"></param>
        /// <returns></returns>
        public async Task<TournamentDTO> UpdateAsync(TournamentDTO tournament)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TTournament.ExistsAsync(new TTournamentPrimaryKey(tournament.Key)))
                {
                    var dbTournament = await TTournament.SelectOneAsync(new TTournamentPrimaryKey(tournament.Key));
                    if (dbTournament != null)
                    {
                        dbTournament.Name = tournament.Name;
                        dbTournament.DateTimeStart = tournament.DateTimeStart;
                        dbTournament.DateTimeEnd = tournament.DateTimeEnd;
                        dbTournament.Year = tournament.Year;
                        dbTournament.TSportKey = tournament.TSportKey;
                        dbTournament.MasterTBracketKey = (Guid)tournament.MasterTBracketKey!;
                        dbTournament.TBracketSizeKey = tournament.TBracketSizeKey;
                        dbTournament.MaxEntriesPerPlayer = tournament.MaxEntriesPerPlayer;
                        dbTournament.LastUpdatedBy = tournament.LastUpdatedBy;
                        dbTournament.EntryStartDateTime = tournament.EntryStartDateTime;
                        dbTournament.EntryEndDateTime = tournament.EntryEndDateTime;
                        dbTournament.IsPublished = tournament.IsPublished;

                        await dbTournament.UpdateAsync();
                    }

                    // Update 3 Official Tournament to Game Type record
                    if (tournament.OfficialTournamentToGameTypeDTOList.Count != 3)
                    {
                        throw new Exception($"Tournament update- Official Tournament to Game Type records is not 3, it is {tournament.OfficialTournamentToGameTypeDTOList.Count} ");
                    }

                    foreach (var item in tournament.OfficialTournamentToGameTypeDTOList)
                    {
                        if (await TOfficialTournamentToGameType.ExistsAsync(new TOfficialTournamentToGameTypePrimaryKey(item.Key)))
                        {
                            var dbOfficialTournamentToGameType = await TOfficialTournamentToGameType.SelectOneAsync(new TOfficialTournamentToGameTypePrimaryKey(item.Key));
                            if (dbOfficialTournamentToGameType != null)
                            {
                                dbOfficialTournamentToGameType.IsPlayableByGroup = item.IsPlayableByGroup;
                                dbOfficialTournamentToGameType.IsPlayableOfficially = item.IsPlayableOfficially;
                                dbOfficialTournamentToGameType.Prizepool = item.Prizepool;
                                if (item.TGameTypeKey == DataAccess.SharedConstants.EntityConstants.GameTypes.Fantasy)
                                {
                                    dbOfficialTournamentToGameType.FantasySalaryCup = item.FantasySalaryCup;
                                }
                                dbOfficialTournamentToGameType.ShowTeamRecords = item.ShowTeamRecords;
                                dbOfficialTournamentToGameType.MaxSpinCount = item.MaxSpinCount;
                                await dbOfficialTournamentToGameType.UpdateAsync();
                            }
                        }
                    }
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Update failed with {ExceptionObject}", ex);
                throw;
            }


            return await Task.FromResult(tournament);
        }

        ///// <summary>
        ///// Async delete
        ///// </summary>
        ///// <param name="key"></param>
        ///// <returns></returns>
        //public async Task<bool> DeleteAsync(Guid key)
        //{
        //    if (await TTournament.ExistsAsync(new TTournamentPrimaryKey(key)))
        //    {
        //        return await TTournament.DeleteAsync(new TTournamentPrimaryKey(key));
        //    }

        //    return await Task.FromResult(false);
        //}

        /// <summary>
        /// Async deep delete - deletes tournament and all related data
        /// </summary>
        /// <param name="key">Tournament key to delete</param>
        /// <returns>True if successful, false if tournament doesn't exist</returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            // Check if tournament exists
            if (!await TTournament.ExistsAsync(new TTournamentPrimaryKey(key)))
            {
                return false;
            }

            // Begin transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                _logger.LogInformation("Starting deep deletion of tournament {TournamentKey}", key);

                // Get tournament data before deletion
                var tournament = await TTournament.SelectOneAsync(new TTournamentPrimaryKey(key));
                if (tournament == null)
                {
                    TransactionHelper.RollbackTransaction();
                    return false;
                }

                // Store master bracket key for later cleanup
                var masterBracketKey = tournament.MasterTBracketKey;

                // 1. Delete TPaymentRecord entries
                var paymentRecordsCount = await TPaymentRecord.SelectAllCountByForeignKeyTTournamentKeyAsync(new TTournamentPrimaryKey(key));
                await TPaymentRecord.DeleteAllByForeignKeyTTournamentKeyAsync(new TTournamentPrimaryKey(key));
                _logger.LogDebug("Deleted {Count} payment records for tournament {TournamentKey}", paymentRecordsCount, key);

                // 2. Get TOfficialTournamentToGameType records
                var officialGameTypes = await TOfficialTournamentToGameType.SelectByFieldAsync("TTournamentKey", key);
                var officialMessageBoardKeys = officialGameTypes.Select(otgt => otgt.TMessageBoard).ToList();

                // 3. Get TGroupToTournament records  
                var groupToTournaments = await TGroupToTournament.SelectAllByForeignKeyTTournamentKeyAsync(new TTournamentPrimaryKey(key));
                var groupMessageBoardKeys = groupToTournaments.Select(g2t => g2t.TMessageBoard).ToList();

                // 4. Collect all entry keys and their brackets
                var allTraditionalEntryKeys = new List<Guid>();
                var allFantasyEntryKeys = new List<Guid>();
                var allRandomPickEntryKeys = new List<Guid>();
                var allEntryBracketKeys = new List<Guid>();

                // Traditional entries from official game types
                foreach (var otgt in officialGameTypes)
                {
                    var traditionalEntries = await TTraditionalEntry.SelectByFieldAsync("TOfficialTournamentToGameTypeKey", otgt.Key);
                    foreach (var entry in traditionalEntries)
                    {
                        allTraditionalEntryKeys.Add(entry.Key!.Value);
                        allEntryBracketKeys.Add(entry.TBracketKey);
                    }

                    var fantasyEntries = await TFantasyEntry.SelectByFieldAsync("TOfficialTournamentToGameTypeKey", otgt.Key);
                    allFantasyEntryKeys.AddRange(fantasyEntries.Select(fe => fe.Key!.Value));

                    var randomPickEntries = await TRandomPickEntry.SelectByFieldAsync("TOfficialTournamentToGameTypeKey", otgt.Key);
                    allRandomPickEntryKeys.AddRange(randomPickEntries.Select(rpe => rpe.Key!.Value));
                }

                // Traditional entries from group tournaments
                foreach (var g2t in groupToTournaments)
                {
                    var traditionalEntries = await TTraditionalEntry.SelectByFieldAsync("TGroupToTournamentKey", g2t.Key);
                    foreach (var entry in traditionalEntries)
                    {
                        allTraditionalEntryKeys.Add(entry.Key!.Value);
                        allEntryBracketKeys.Add(entry.TBracketKey);
                    }

                    var fantasyEntries = await TFantasyEntry.SelectByFieldAsync("TGroupToTournamentKey", g2t.Key);
                    allFantasyEntryKeys.AddRange(fantasyEntries.Select(fe => fe.Key!.Value));

                    var randomPickEntries = await TRandomPickEntry.SelectByFieldAsync("TGroupToTournamentKey", g2t.Key);
                    allRandomPickEntryKeys.AddRange(randomPickEntries.Select(rpe => rpe.Key!.Value));
                }

                // 5. Delete TLeaderboardRecordPerRound and TLeaderboardRecord
                var allLeaderboardRecordKeys = new List<Guid>();

                // Get leaderboard records for traditional entries
                foreach (var entryKey in allTraditionalEntryKeys)
                {
                    var leaderboardRecords = await TLeaderboardRecord.SelectByFieldAsync("TTraditionalEntryKey", entryKey);
                    allLeaderboardRecordKeys.AddRange(leaderboardRecords.Select(lr => lr.Key!.Value));
                }

                // Get leaderboard records for fantasy entries
                foreach (var entryKey in allFantasyEntryKeys)
                {
                    var leaderboardRecords = await TLeaderboardRecord.SelectByFieldAsync("TFantasyEntryKey", entryKey);
                    allLeaderboardRecordKeys.AddRange(leaderboardRecords.Select(lr => lr.Key!.Value));
                }

                // Get leaderboard records for official game types
                foreach (var otgt in officialGameTypes)
                {
                    var leaderboardRecords = await TLeaderboardRecord.SelectByFieldAsync("TOfficialTournamentToGameTypeKey", otgt.Key);
                    allLeaderboardRecordKeys.AddRange(leaderboardRecords.Select(lr => lr.Key!.Value));
                }

                // Delete TLeaderboardRecordPerRound
                foreach (var leaderboardKey in allLeaderboardRecordKeys)
                {
                    await TLeaderboardRecordPerRound.DeleteAllByForeignKeyTLeaderboardRecordKeyAsync(
                        new TLeaderboardRecordPrimaryKey(leaderboardKey));
                }

                // Delete TLeaderboardRecord
                foreach (var leaderboardKey in allLeaderboardRecordKeys)
                {
                    await TLeaderboardRecord.DeleteAsync(new TLeaderboardRecordPrimaryKey(leaderboardKey));
                }
                _logger.LogDebug("Deleted {Count} leaderboard records for tournament {TournamentKey}", allLeaderboardRecordKeys.Count, key);

                // 6. Delete TFantasyDraftedTeam
                foreach (var fantasyEntryKey in allFantasyEntryKeys)
                {
                    await TFantasyDraftedTeam.DeleteAllByForeignKeyTFantasyEntryKeyAsync(
                        new TFantasyEntryPrimaryKey(fantasyEntryKey));
                }

                // 7. Delete message board items (but not boards yet)
                foreach (var messageBoardKey in officialMessageBoardKeys.Concat(groupMessageBoardKeys))
                {
                    await TMessageBoardItem.DeleteAllByForeignKeyTMessageBoardKeyAsync(
                        new TMessageBoardPrimaryKey(messageBoardKey));
                }
                _logger.LogDebug("Deleted message board items for tournament {TournamentKey}", key);

                // 8. Delete entries
                foreach (var entryKey in allFantasyEntryKeys)
                {
                    await TFantasyEntry.DeleteAsync(new TFantasyEntryPrimaryKey(entryKey));
                }

                foreach (var entryKey in allTraditionalEntryKeys)
                {
                    await TTraditionalEntry.DeleteAsync(new TTraditionalEntryPrimaryKey(entryKey));
                }

                foreach (var entryKey in allRandomPickEntryKeys)
                {
                    await TRandomPickEntry.DeleteAsync(new TRandomPickEntryPrimaryKey(entryKey));
                }
                _logger.LogDebug("Deleted all entry records for tournament {TournamentKey}", key);

                // 9. Delete TTournamentToTeam
                await TTournamentToTeam.DeleteAllByForeignKeyTTournamentKeyAsync(new TTournamentPrimaryKey(key));

                // 10. Delete TGroupToTournament and TOfficialTournamentToGameType
                foreach (var g2t in groupToTournaments)
                {
                    await TGroupToTournament.DeleteAsync(new TGroupToTournamentPrimaryKey(g2t.Key!.Value));
                }

                foreach (var otgt in officialGameTypes)
                {
                    await TOfficialTournamentToGameType.DeleteAsync(new TOfficialTournamentToGameTypePrimaryKey(otgt.Key!.Value));
                }

                // 11. Delete message boards
                foreach (var messageBoardKey in officialMessageBoardKeys.Concat(groupMessageBoardKeys))
                {
                    await TMessageBoard.DeleteAsync(new TMessageBoardPrimaryKey(messageBoardKey));
                }

                // 12. Delete entry brackets (games and brackets)
                foreach (var bracketKey in allEntryBracketKeys.Distinct())
                {
                    await TGame.DeleteAllByForeignKeyTBracketKeyAsync(new TBracketPrimaryKey(bracketKey));
                    await TBracket.DeleteAsync(new TBracketPrimaryKey(bracketKey));
                }
                _logger.LogDebug("Deleted {Count} entry brackets for tournament {TournamentKey}", allEntryBracketKeys.Distinct().Count(), key);

                // 13. Delete the tournament itself
                await TTournament.DeleteAsync(new TTournamentPrimaryKey(key));
                _logger.LogDebug("Deleted tournament record {TournamentKey}", key);

                // 14. Delete master bracket tree
                if (masterBracketKey != Guid.Empty)
                {
                    await TGame.DeleteAllByForeignKeyTBracketKeyAsync(new TBracketPrimaryKey(masterBracketKey));
                    await TBracket.DeleteAsync(new TBracketPrimaryKey(masterBracketKey));
                    _logger.LogDebug("Deleted master bracket {MasterBracketKey} for tournament {TournamentKey}", masterBracketKey, key);
                }

                TransactionHelper.CommitTransaction();
                _logger.LogInformation("Successfully completed deep deletion of tournament {TournamentKey}", key);
                return true;
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError(ex, "Deep deletion failed for tournament {TournamentKey}", key);
                throw;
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
        private static async Task<List<TournamentDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TTournament.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(dbTournament => CreateDTOForFetch(dbTournament))
                    .ToList();
            }
            else
            {
                return (await TTournament.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(dbTournament => CreateDTOForFetch(dbTournament))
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
        private static List<TournamentDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TTournament.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(dbTournament => CreateDTOForFetch(dbTournament))
                    .ToList();
            }
            else
            {
                return TTournament.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(dbTournament => CreateDTOForFetch(dbTournament))
                    .ToList();
            }
        }

        /// <summary>
        /// Create DTO as separate method
        /// </summary>
        /// <param name="tournament"></param>
        /// <returns></returns>
        private static TournamentDTO CreateDTOForFetch(TTournament tournament)
        {
            var dbSport = TSport.SelectOne(new TSportPrimaryKey(tournament.TSportKey));
            var dbBracketSize = TBracketSize.SelectOne(new TBracketSizePrimaryKey(tournament.TBracketSizeKey));
            var dbOfficialTournamentToGameTypes = TOfficialTournamentToGameType.SelectByField("TTournamentKey", tournament.Key);
            var dboGames = TGame.SelectByField(TGameFields.TBracketKey, tournament.MasterTBracketKey);

            var retVal = new TournamentDTO()
            {
                Key = tournament.Key,
                Name = tournament.Name,
                DateTimeStart = tournament.DateTimeStart,
                DateTimeEnd = tournament.DateTimeEnd,
                EntryStartDateTime = tournament.EntryStartDateTime,
                EntryEndDateTime = tournament.EntryEndDateTime,
                Year = tournament.Year,
                TSportKey = tournament.TSportKey,
                SportName = dbSport?.Name ?? "",
                MasterTBracketKey = tournament.MasterTBracketKey,
                TBracketSizeKey = tournament.TBracketSizeKey,
                BracketSize = dbBracketSize?.Size ?? 0,
                MaxEntriesPerPlayer = tournament.MaxEntriesPerPlayer ?? 1,
                IsStarted = tournament.IsStarted,
                IsFinished = tournament.IsFinished,
                GamesTotalCount = dboGames.Count,
                GamesFinishedCount = dboGames.Count(g => g.WinnerTTeamKey != null),
                OfficialTournamentToGameTypeDTOList = dbOfficialTournamentToGameTypes.Select(a => new OfficialTournamentToGameTypeDTO()
                {
                    Key = a.Key,
                    TGameTypeKey = a.TGameTypeKey,
                    IsPlayableByGroup = a.IsPlayableByGroup,
                    IsPlayableOfficially = a.IsPlayableOfficially,
                    Prizepool = a.Prizepool,
                    FantasySalaryCup = a.FantasySalaryCup,
                    ShowTeamRecords = a.ShowTeamRecords ?? true,
                    MaxSpinCount = a.MaxSpinCount ?? 1

                }).ToList(),
                IsPublished = tournament.IsPublished ?? false
            };

            return retVal;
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
                return await TTournament.SelectAllCountAsync();
            }
            else
            {
                return await TTournament.SelectAllCountByPredictAsync(predict);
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
                return TTournament.SelectAllCount();
            }
            else
            {
                return TTournament.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="tournamentListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(TournamentListQueryPageObject tournamentListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(tournamentListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{tournamentListQueryPageObject.SortBy}]{GetSortDirection(tournamentListQueryPageObject.SortDirection)}";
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
        /// <param name="predict"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        private static string AppendCondition(string predict, string condition)
        {
            return string.IsNullOrEmpty(predict) ? $"({condition})" : $"{predict} AND ({condition})";
        }

        /// <summary>
        /// Create predict
        /// </summary>
        /// <param name = "queryPageObject" ></ param >
        /// < returns ></ returns >
        private static string CreatePredict(TournamentListQueryPageObject queryPageObject)
        {
            var predict = "";
            const string sqlDatePattern = "yyyy-MM-dd HH:mm:ss.fff";
            var dateTimeNow = DateTime.Now.ToString(sqlDatePattern);


            if (queryPageObject.SportSearchTerm.IsNullOrEmpty() == false &&
                queryPageObject.SportSearchTerm != "-1")
            {
                var dbWhere = $"[{TTournamentFields.TSportKey}] IN (SELECT [{TSportFields.Key}] FROM {TSport.TableName} WHERE [{TSportFields.Name}] LIKE '%{queryPageObject.SportSearchTerm}%')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.BracketSizeSearchTerm != -1)
            {
                var dbWhere = $"[{TTournamentFields.TBracketSizeKey}] IN (SELECT [{TBracketSizeFields.Key}] FROM {TBracketSize.TableName} WHERE [{TBracketSizeFields.Size}] = {queryPageObject.BracketSizeSearchTerm})";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.NameSearchTerm.IsNullOrEmpty() == false)
            {
                var dbWhere = $"[{TTournamentFields.Name}] LIKE '%{queryPageObject.NameSearchTerm}%'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.YearSearchTerm != -1)
            {
                var dbWhere =
                    $"[{TTournamentFields.DateTimeStart}] >= DATEFROMPARTS({queryPageObject.YearSearchTerm}, 1, 1) AND [{TTournamentFields.DateTimeStart}] <  DATEFROMPARTS({queryPageObject.YearSearchTerm} + 1, 1, 1)";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.IsActiveSearchTerm != null && queryPageObject.IsActiveSearchTerm.Value)
            {
                var dbWhere = $"'{dateTimeNow}' > [{TTournamentFields.DateTimeStart}] AND ([{TTournamentFields.DateTimeEnd}] > '{dateTimeNow}' OR  [{TTournamentFields.DateTimeEnd}] IS NULL)";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.IsCurrentSearchTerm != null && queryPageObject.IsCurrentSearchTerm.Value)
            {
                var dbWhere = $"[{TTournamentFields.DateTimeEnd}] > '{dateTimeNow}' OR [{TTournamentFields.DateTimeEnd}] = '{dateTimeNow}' OR  [{TTournamentFields.DateTimeEnd}] IS NULL";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.IsPastSearchTerm != null && queryPageObject.IsPastSearchTerm.Value)
            {
                var dbWhere = $"'{dateTimeNow}' > [{TTournamentFields.DateTimeEnd}] AND [{TTournamentFields.DateTimeEnd}] IS NOT NULL";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.IsNotStartedSearchTerm != null && queryPageObject.IsNotStartedSearchTerm.Value)
            {
                var dbWhere = $"'{dateTimeNow}' < [{TTournamentFields.DateTimeStart}]";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.IsOpenForNewEntriesSearchTerm != null && queryPageObject.IsOpenForNewEntriesSearchTerm.Value)
            {
                var dbWhere =
                    $"[{TTournamentFields.EntryStartDateTime}] <= '{DateTime.Now.ToSqlString()}' AND[{TTournamentFields.EntryEndDateTime}] >= '{DateTime.Now.ToSqlString()}'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.IsPublishedSearchTerm != null)
            {
                var dbWhere = queryPageObject.IsPublishedSearchTerm.Value
                    ? $"[{TTournamentFields.IsPublished}] = 1"
                    : $"[{TTournamentFields.IsPublished}] = 0";
                predict = AppendCondition(predict, dbWhere);
            }

            return predict;
        }

        /// <summary>
        /// Creates GroupToTournament entries for system group for all 3 GameTypes
        /// </summary>
        /// <param name="tournamentKey">Tournament key</param>
        /// <param name="tournament">Tournament DTO with game type settings</param>
        /// <returns></returns>
        private async Task CreateSystemGroupToTournamentEntries(Guid tournamentKey, TournamentDTO tournament)
        {
            // System Group Key from EntityConstants
            var systemGroupKey = EntityConstants.SystemGroups.SystemGroup;
            var currentUser = tournament.CreatedBy;

            // Find the corresponding game type settings from OfficialTournamentToGameTypeDTOList
            var traditionalGameType = tournament.OfficialTournamentToGameTypeDTOList.FirstOrDefault(g => g.TGameTypeKey == EntityConstants.GameTypes.Traditional);
            var fantasyGameType = tournament.OfficialTournamentToGameTypeDTOList.FirstOrDefault(g => g.TGameTypeKey == EntityConstants.GameTypes.Fantasy);
            var randomPickGameType = tournament.OfficialTournamentToGameTypeDTOList.FirstOrDefault(g => g.TGameTypeKey == EntityConstants.GameTypes.RandomPick);

            // Create GroupToTournament entry for Traditional GameType
            if (traditionalGameType != null)
            {
                // Create message board for this group-tournament connection
                var traditionalMessageBoard = new TMessageBoard()
                {
                    CreatedBy = currentUser
                };
                await traditionalMessageBoard.InsertAsync(true);

                var traditionalEntry = new TGroupToTournament
                {
                    TGroupKey = systemGroupKey,
                    TTournamentKey = tournamentKey,
                    TGameTypeKey = EntityConstants.GameTypes.Traditional,
                    TMessageBoard = traditionalMessageBoard.Key!.Value,
                    MaxEntriesPerPlayer = tournament.MaxEntriesPerPlayer,
                    IncludesPrizePool = traditionalGameType.IsPlayableOfficially,
                    EntryPaymentMethod = "Official",
                    EntryPrice = 0.00m,
                    CreatedBy = currentUser,
                    LastUpdatedBy = currentUser,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };

                await traditionalEntry.InsertAsync(true);
            }

            // Create GroupToTournament entry for Fantasy GameType
            if (fantasyGameType != null)
            {
                // Create message board for this group-tournament connection
                var fantasyMessageBoard = new TMessageBoard()
                {
                    CreatedBy = currentUser
                };
                await fantasyMessageBoard.InsertAsync(true);

                var fantasyEntry = new TGroupToTournament
                {
                    TGroupKey = systemGroupKey,
                    TTournamentKey = tournamentKey,
                    TGameTypeKey = EntityConstants.GameTypes.Fantasy,
                    TMessageBoard = fantasyMessageBoard.Key!.Value,
                    MaxEntriesPerPlayer = tournament.MaxEntriesPerPlayer,
                    IncludesPrizePool = fantasyGameType.IsPlayableOfficially,
                    EntryPaymentMethod = "Official",
                    EntryPrice = 0.00m,
                    CreatedBy = currentUser,
                    LastUpdatedBy = currentUser,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };
                await fantasyEntry.InsertAsync(true);
            }

            // Create GroupToTournament entry for RandomPick GameType
            if (randomPickGameType != null)
            {
                // Create message board for this group-tournament connection
                var randomPickMessageBoard = new TMessageBoard()
                {
                    CreatedBy = currentUser
                };
                await randomPickMessageBoard.InsertAsync(true);

                var randomPickEntry = new TGroupToTournament
                {
                    TGroupKey = systemGroupKey,
                    TTournamentKey = tournamentKey,
                    TGameTypeKey = EntityConstants.GameTypes.RandomPick,
                    TMessageBoard = randomPickMessageBoard.Key!.Value,
                    MaxEntriesPerPlayer = tournament.MaxEntriesPerPlayer,
                    IncludesPrizePool = randomPickGameType.IsPlayableOfficially,
                    EntryPaymentMethod = "Official",
                    EntryPrice = 0.00m,
                    CreatedBy = currentUser,
                    LastUpdatedBy = currentUser,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };

                await randomPickEntry.InsertAsync(true);
            }
        }
    }
}
