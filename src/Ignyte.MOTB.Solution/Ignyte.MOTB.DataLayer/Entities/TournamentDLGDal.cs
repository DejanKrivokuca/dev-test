using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.SharedModels;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Models;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class TournamentDLGDal : ITournamentDal
    {
        private ILogger<TournamentDLGDal> _logger;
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
                throw new DataNotFoundException("Project");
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
                throw new DataNotFoundException("Project");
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
                        Year = tournament.Year,
                        TSportKey = tournament.TSportKey,
                        MasterTBracketKey = dbBracket.Key!.Value,
                        TBracketSizeKey = tournament.TBracketSizeKey,
                        MaxEntriesPerPlayer = tournament.MaxEntriesPerPlayer,
                        CreatedBy = tournament.CreatedBy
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
                        CreatedBy = tournament.CreatedBy
                    };

                    await dbTOfficialTournamentToGameType.InsertAsync(true);
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Insert failed with {ex}");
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
                _logger.LogError($"Update failed with {ex}");
                throw;
            }


            return await Task.FromResult(tournament);
        }

        /// <summary>
        /// Async delete
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TTournament.ExistsAsync(new TTournamentPrimaryKey(key)))
            {
                return await TTournament.DeleteAsync(new TTournamentPrimaryKey(key));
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
            var dbTournamentToTeams = TTournamentToTeam.SelectByField("TTournamentKey", tournament.Key);
            var dbOfficialTournamentToGameTypes = TOfficialTournamentToGameType.SelectByField("TTournamentKey", tournament.Key);

            var retVal =  new TournamentDTO()
            {
                Key = tournament.Key,
                Name = tournament.Name,
                DateTimeStart = tournament.DateTimeStart,
                DateTimeEnd = tournament.DateTimeEnd,
                Year = tournament.Year,
                TSportKey = tournament.TSportKey,
                SportName = dbSport?.Name ?? "",
                MasterTBracketKey = tournament.MasterTBracketKey,
                TBracketSizeKey = tournament.TBracketSizeKey,
                BracketSize = dbBracketSize?.Size ?? 0,
                MaxEntriesPerPlayer = tournament.MaxEntriesPerPlayer ?? 1,
                IsStarted = tournament.IsStarted,
                IsFinished = tournament.IsFinished,
                OfficialTournamentToGameTypeDTOList = dbOfficialTournamentToGameTypes.Select(a => new OfficialTournamentToGameTypeDTO()
                {
                    Key = a.Key,
                    TGameTypeKey = a.TGameTypeKey,
                    IsPlayableByGroup = a.IsPlayableByGroup,
                    IsPlayableOfficially = a.IsPlayableOfficially,
                    Prizepool = a.Prizepool,
                    FantasySalaryCup = a.FantasySalaryCup
                }).ToList()
            };

            Console.WriteLine(JsonConvert.SerializeObject(retVal));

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
        /// Create predict
        /// </summary>
        /// <param name="tournamentListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(TournamentListQueryPageObject tournamentListQueryPageObject)
        {

            //select *
            //    from TTournament
            //where TSportKey in (select ts.[Key] from TSport ts where ts.[Name] like '%ll%') and TBracketSizeKey in (select tb.[Key] from TBracketSize tb where tb.[Size] in (12))

            var dbSports = TSport.SelectByPredict($"[Name] LIKE '%{tournamentListQueryPageObject.SportSearchTerm}%'");

            var dbBracketSizes = TBracketSize.SelectByPredict($"[Size] IN ({tournamentListQueryPageObject.BracketSizeSearchTerm})");

            var dbSportsWhere = "";
            if (dbSports is { Count: > 0 })
            {
                var dbSportsList = string.Join(", ", dbSports.Select(s => $"'{s.Key}'"));
                dbSportsWhere = $" AND [TSportKey] IN ({dbSportsList})";
            }

            var dbBracketSizesWhere = "";
            if (dbBracketSizes is { Count: > 0 })
            {
                var dbBracketSizesList = string.Join(", ", dbBracketSizes.Select(s => $"'{s.Key}'"));
                dbBracketSizesWhere = $" AND [TBracketSizeKey] IN ({dbBracketSizesList})";
            }

            var dbActiveTournamentsWhere = String.Empty;
            if(tournamentListQueryPageObject.IsActive != null)
            {
                var sqlDatePattern = "yyyy-MM-dd HH:mm:ss.fff";
                dbActiveTournamentsWhere = $" AND {TTournamentFields.DateTimeStart} < '{DateTime.Now.ToString(sqlDatePattern)}' AND  ({TTournamentFields.DateTimeEnd} > '{DateTime.Now.ToString(sqlDatePattern)}' OR  {TTournamentFields.DateTimeEnd} IS NULL)";
            }

            //return $"[Name] LIKE '%{settingListQueryPageObject.NameSearchTerm}%' AND [Value] LIKE '%{settingListQueryPageObject.ValueSearchTerm}%' AND [Description] LIKE '%{settingListQueryPageObject.DescriptionSearchTerm}%'";
            return $"[Name] LIKE '%{tournamentListQueryPageObject.NameSearchTerm}%'{dbSportsWhere}{dbBracketSizesWhere}{dbActiveTournamentsWhere}";
        }
    }
}
