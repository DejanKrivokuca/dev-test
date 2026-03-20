using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Leaderboards;
using Ignyte.MOTB.DataAccess.Leaderboards.Model;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class LeaderboardDLGDal : ILeaderboardDal
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<LeaderboardDTO>> FetchAsync()
        {
            var dbLeaderboards = await TLeaderboardRecord.SelectAllAsync();
            var dbUsers = await TIdentityUser.SelectAllAsync();
            var dbTournamentToGameTypes = await TOfficialTournamentToGameType.SelectAllAsync();
            var dbGameTypes = await TGameType.SelectAllAsync();
            var dbTournaments = await TTournament.SelectAllAsync();
            var dbSports = await TSport.SelectAllAsync();

            var result = from r in dbLeaderboards
                         join u in dbUsers on r.TIdentityUserId equals u.Id into userGroup
                         from user in userGroup.DefaultIfEmpty()
                         join t in dbTournamentToGameTypes on r.TOfficialTournamentToGameTypeKey equals t.Key into tournamentGroup
                         from tournament in tournamentGroup.DefaultIfEmpty()
                         join g in dbGameTypes on tournament.TGameTypeKey equals g.Key into gameTypeGroup
                         from gameType in gameTypeGroup.DefaultIfEmpty()
                         join tr in dbTournaments on tournament.TTournamentKey equals tr.Key into tournamentKeyGroup
                         from tournamentKey in tournamentKeyGroup.DefaultIfEmpty()
                         join s in dbSports on tournamentKey.TSportKey equals s.Key into sportGroup
                         from sport in sportGroup.DefaultIfEmpty()
                         select new LeaderboardDTO()
                         {
                             Key = r.Key,
                             EntryName = r.EntryName,
                             TournamentName = r.TournamentName,
                             TournamentKey = tournament.Key,
                             Year = tournamentKey != null ? tournamentKey.Year.ToString() : string.Empty,
                             Username = user != null ? user.Username : string.Empty,
                             Points = r.Points,
                             Position = r.Position,
                             PossiblePoints = r.PossiblePoints ?? 0,
                             GameType = gameType != null ? gameType.Name : string.Empty,
                             Sport = sport != null ? sport.Name : string.Empty,
                             TraditionalEntryKey = r.TTraditionalEntryKey,
                             FantasyEntryKey = r.TFantasyEntryKey,
                             RandomPickEntryKey = r.TRandomPickEntryKey,
                             EntryEndDateTime = tournamentKey?.EntryEndDateTime
                         };

            return result.ToList();
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public List<LeaderboardDTO> Fetch()
        {
            var dbLeaderboards = TLeaderboardRecord.SelectAll();
            var dbUsers = TIdentityUser.SelectAll();
            var dbTournamentToGameTypes = TOfficialTournamentToGameType.SelectAll();
            var dbGameTypes = TGameType.SelectAll();
            var dbTournaments = TTournament.SelectAll();
            var dbSports = TSport.SelectAll();

            var result = from r in dbLeaderboards
                         join u in dbUsers on r.TIdentityUserId equals u.Id into userGroup
                         from user in userGroup.DefaultIfEmpty()
                         join t in dbTournamentToGameTypes on r.TOfficialTournamentToGameTypeKey equals t.Key into tournamentGroup
                         from tournament in tournamentGroup.DefaultIfEmpty()
                         join g in dbGameTypes on tournament.TGameTypeKey equals g.Key into gameTypeGroup
                         from gameType in gameTypeGroup.DefaultIfEmpty()
                         join tr in dbTournaments on tournament.TTournamentKey equals tr.Key into tournamentKeyGroup
                         from tournamentKey in tournamentKeyGroup.DefaultIfEmpty()
                         join s in dbSports on tournamentKey.TSportKey equals s.Key into sportGroup
                         from sport in sportGroup.DefaultIfEmpty()
                         select new LeaderboardDTO()
                         {
                             Key = r.Key,
                             EntryName = r.EntryName,
                             TournamentName = r.TournamentName,
                             TournamentKey = tournament.Key,
                             Year = tournamentKey != null ? tournamentKey.Year.ToString() : string.Empty,
                             Username = user != null ? user.Username : string.Empty,
                             Points = r.Points,
                             Position = r.Position,
                             PossiblePoints = r.PossiblePoints ?? 0,
                             GameType = gameType != null ? gameType.Name : string.Empty,
                             Sport = sport != null ? sport.Name : string.Empty,
                             TraditionalEntryKey = r.TTraditionalEntryKey,
                             FantasyEntryKey = r.TFantasyEntryKey,
                             RandomPickEntryKey = r.TRandomPickEntryKey,
                             EntryEndDateTime = tournamentKey?.EntryEndDateTime
                         };

            return result.ToList();
        }

        //TODO Get Username
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<LeaderboardDTO>> FetchAsync(string nameFilter)
        {
            var dbLeaderboards = await TLeaderboardRecord.SelectByFieldAsync("Name", nameFilter);
            if (dbLeaderboards == null)
                throw new DataNotFoundException("Project");

            var result = new List<LeaderboardDTO>();

            foreach (var dbLeaderboard in dbLeaderboards)
            {
                var dto = await ProcessLeaderboardAsync(dbLeaderboard);
                result.Add(dto);
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbLeaderboard"></param>
        /// <returns></returns>
        private async Task<LeaderboardDTO> ProcessLeaderboardAsync(TLeaderboardRecord dbLeaderboard)
        {
            var dbOfficialTournamentToGameType = await TOfficialTournamentToGameType.SelectOneAsync(
                new TOfficialTournamentToGameTypePrimaryKey(dbLeaderboard.TOfficialTournamentToGameTypeKey));

            TTournament? dbTournament = null;

            if (dbOfficialTournamentToGameType != null)
            {
                dbTournament = await TTournament.SelectOneAsync(
                    new TTournamentPrimaryKey(dbOfficialTournamentToGameType.TTournamentKey));
            }

            return new LeaderboardDTO()
            {
                Key = dbLeaderboard.Key,
                EntryName = dbLeaderboard.EntryName,
                TournamentName = dbLeaderboard.TournamentName,
                TournamentKey = dbTournament.Key,
                Year = dbTournament != null ? dbTournament.Year.ToString() : string.Empty,
                Username = dbLeaderboard.Username,
                Points = dbLeaderboard.Points,
                Position = dbLeaderboard.Position,
                PossiblePoints = 100,
                TraditionalEntryKey = dbLeaderboard.TTraditionalEntryKey,
                FantasyEntryKey = dbLeaderboard.TFantasyEntryKey,
                RandomPickEntryKey = dbLeaderboard.TRandomPickEntryKey,
                EntryEndDateTime = dbTournament?.EntryEndDateTime
            };
        }

        //TODO Get Username and other columns
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<LeaderboardDTO> Fetch(string nameFilter)
        {
            var dbLeaderboards = TLeaderboardRecord.SelectByField("Name", nameFilter);
            if (dbLeaderboards == null)
                throw new DataNotFoundException("Project");

            var result = dbLeaderboards.Select(dbLeaderboard =>
            {
                var dbOfficialTournamentToGameType = TOfficialTournamentToGameType.SelectOne(
                    new TOfficialTournamentToGameTypePrimaryKey(dbLeaderboard.TOfficialTournamentToGameTypeKey));

                TTournament? dbTournament = null;

                if (dbOfficialTournamentToGameType != null)
                {
                    dbTournament =
                        TTournament.SelectOne(new TTournamentPrimaryKey(dbOfficialTournamentToGameType.TTournamentKey));
                }

                return new LeaderboardDTO()
                {
                    Key = dbLeaderboard.Key,
                    EntryName = dbLeaderboard.EntryName,
                    TournamentName = dbLeaderboard.TournamentName,
                    TournamentKey = dbTournament.Key,
                    Year = dbTournament != null ? dbTournament.Year.ToString() : string.Empty,
                    Username = dbLeaderboard.Username,
                    Points = dbLeaderboard.Points,
                    Position = dbLeaderboard.Position,
                    PossiblePoints = dbLeaderboard.PossiblePoints ?? 0,
                    TraditionalEntryKey = dbLeaderboard.TTraditionalEntryKey,
                    FantasyEntryKey = dbLeaderboard.TFantasyEntryKey,
                    RandomPickEntryKey = dbLeaderboard.TRandomPickEntryKey,
                    EntryEndDateTime = dbTournament?.EntryEndDateTime
                };
            }).ToList();

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="leaderboardListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<LeaderboardListWithTotalCountModel> FetchAsyncPaged(LeaderboardListQueryPageObject leaderboardListQueryPageObject)
        {
            if (leaderboardListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (leaderboardListQueryPageObject.Take <= 0) return new LeaderboardListWithTotalCountModel();

                var predict = CreatePredict(leaderboardListQueryPageObject);

                var dbLeaderboardTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = string.IsNullOrWhiteSpace(leaderboardListQueryPageObject.SortBy)
                    ? string.Empty
                    : $"[{leaderboardListQueryPageObject.SortBy}]{GetSortDirection(leaderboardListQueryPageObject.SortDirection)}";

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbLeaderboardTotalCount / (int)leaderboardListQueryPageObject.Take);

                var pageSize = leaderboardListQueryPageObject.Take;
                var goToPage = (leaderboardListQueryPageObject.Take + leaderboardListQueryPageObject.Skip) /
                               leaderboardListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbLeaderboardDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);
                return new LeaderboardListWithTotalCountModel()
                { TotalCount = dbLeaderboardTotalCount, LeaderboardList = dbLeaderboardDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardListQueryPageObject.Take}, pageCountParameter: {leaderboardListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="leaderboardListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public LeaderboardListWithTotalCountModel FetchPaged(LeaderboardListQueryPageObject leaderboardListQueryPageObject)
        {
            if (leaderboardListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (leaderboardListQueryPageObject.Take <= 0) return new LeaderboardListWithTotalCountModel();

                var predict = CreatePredict(leaderboardListQueryPageObject);

                var dbLeaderboardTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = string.IsNullOrWhiteSpace(leaderboardListQueryPageObject.SortBy)
                    ? string.Empty
                    : $"[{leaderboardListQueryPageObject.SortBy}]{GetSortDirection(leaderboardListQueryPageObject.SortDirection)}";

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbLeaderboardTotalCount / (int)leaderboardListQueryPageObject.Take);

                var pageSize = leaderboardListQueryPageObject.Take;
                var goToPage = (leaderboardListQueryPageObject.Take + leaderboardListQueryPageObject.Skip) /
                               leaderboardListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbLeaderboardDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new LeaderboardListWithTotalCountModel()
                { TotalCount = dbLeaderboardTotalCount, LeaderboardList = dbLeaderboardDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardListQueryPageObject.Take}, pageCountParameter: {leaderboardListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="leaderboardListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(LeaderboardListQueryPageObject leaderboardListQueryPageObject)
        {
            if (leaderboardListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (leaderboardListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(leaderboardListQueryPageObject);

                return await GetCountOverPredictAsync(predict);

            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardListQueryPageObject.Take}, pageCountParameter: {leaderboardListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="leaderboardListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(LeaderboardListQueryPageObject leaderboardListQueryPageObject)
        {
            if (leaderboardListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (leaderboardListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(leaderboardListQueryPageObject);

                return GetCountOverPredict(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {leaderboardListQueryPageObject.Take}, pageCountParameter: {leaderboardListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<LeaderboardDTO> FetchAsync(Guid key)
        {
            var dbLeaderboard = await TLeaderboardRecord.SelectOneAsync(new TLeaderboardRecordPrimaryKey(key));
            if (dbLeaderboard == null)
                throw new DataNotFoundException("Project");

            var dbOfficialTournamentToGameType = await TOfficialTournamentToGameType.SelectOneAsync(
                new TOfficialTournamentToGameTypePrimaryKey(dbLeaderboard.TOfficialTournamentToGameTypeKey));

            TTournament? dbTournament = null;

            if (dbOfficialTournamentToGameType != null)
            {
                dbTournament =
                    await TTournament.SelectOneAsync(new TTournamentPrimaryKey(dbOfficialTournamentToGameType.TTournamentKey));
            }

            var result =
                new LeaderboardDTO
                {
                    Key = dbLeaderboard.Key,
                    EntryName = dbLeaderboard.EntryName,
                    TournamentName = dbLeaderboard.TournamentName,
                    TournamentKey = dbTournament.Key,
                    Year = dbTournament != null ? dbTournament.Year.ToString() : string.Empty,
                    Username = dbLeaderboard.Username,
                    Points = dbLeaderboard.Points,
                    Position = dbLeaderboard.Position,
                    PossiblePoints = dbLeaderboard.PossiblePoints ?? 0,
                    TraditionalEntryKey = dbLeaderboard.TTraditionalEntryKey,
                    FantasyEntryKey = dbLeaderboard.TFantasyEntryKey,
                    RandomPickEntryKey = dbLeaderboard.TRandomPickEntryKey,
                    EntryEndDateTime = dbTournament?.EntryEndDateTime
                };

            return result;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public LeaderboardDTO Fetch(Guid key)
        {
            var dbLeaderboard = TLeaderboardRecord.SelectOne(new TLeaderboardRecordPrimaryKey(key));
            if (dbLeaderboard == null)
                throw new DataNotFoundException("Project");

            var dbOfficialTournamentToGameType = TOfficialTournamentToGameType.SelectOne(
                new TOfficialTournamentToGameTypePrimaryKey(dbLeaderboard.TOfficialTournamentToGameTypeKey));

            TTournament? dbTournament = null;

            if (dbOfficialTournamentToGameType != null)
            {
                dbTournament =
                    TTournament.SelectOne(new TTournamentPrimaryKey(dbOfficialTournamentToGameType.TTournamentKey));
            }

            var result =
                new LeaderboardDTO
                {
                    Key = dbLeaderboard.Key,
                    EntryName = dbLeaderboard.EntryName,
                    TournamentName = dbLeaderboard.TournamentName,
                    TournamentKey = dbTournament.Key,
                    Year = dbTournament != null ? dbTournament.Year.ToString() : string.Empty,
                    Username = dbLeaderboard.Username,
                    Points = dbLeaderboard.Points,
                    Position = dbLeaderboard.Position,
                    PossiblePoints = dbLeaderboard.PossiblePoints ?? 0,
                    TraditionalEntryKey = dbLeaderboard.TTraditionalEntryKey,
                    FantasyEntryKey = dbLeaderboard.TFantasyEntryKey,
                    RandomPickEntryKey = dbLeaderboard.TRandomPickEntryKey,
                    EntryEndDateTime = dbTournament?.EntryEndDateTime
                };

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<int>> FetchTournamentYearsAsync()
        {
            var dbTournaments = await TTournament.SelectByPredictAsync(
                "[Key] in (select ottgt.TTournamentKey from [TOfficialTournamentToGameType] ottgt where ottgt.[Key] in ( SELECT lr.[TOfficialTournamentToGameTypeKey] FROM [TLeaderboardRecord] lr))");
            if (dbTournaments != null && dbTournaments.Any())
            {
                return dbTournaments.Select(tournament => tournament.Year).Order().ToList();
            }
            else
            {
                return new List<int>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<int> FetchTournamentYears()
        {
            var dbTournaments = TTournament.SelectByPredict(
                "[Key] in (select ottgt.TTournamentKey from [TOfficialTournamentToGameType] ottgt where ottgt.[Key] in ( SELECT lr.[TOfficialTournamentToGameTypeKey] FROM [TLeaderboardRecord] lr))");

            if (dbTournaments != null && dbTournaments.Any())
            {
                return dbTournaments.Select(tournament => tournament.Year).Order().ToList();
            }
            else
            {
                return new List<int>();
            }
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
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
        /// Async get count of elements filtered by predict if exist otherwise get count of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <returns></returns>
        private static async Task<int> GetCountOverPredictAsync(string predict)
        {
            if (predict.IsNullOrEmpty())
            {
                return await TLeaderboardRecord.SelectAllCountAsync();
            }
            else
            {
                return await TLeaderboardRecord.SelectAllCountByPredictAsync(predict);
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
                return TLeaderboardRecord.SelectAllCount();
            }
            else
            {
                return TLeaderboardRecord.SelectAllCountByPredict(predict);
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
        private static async Task<List<LeaderboardDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            var dbUsers = await TIdentityUser.SelectAllAsync();
            var dbTournamentToGameTypes = await TOfficialTournamentToGameType.SelectAllAsync();
            var dbGameTypes = await TGameType.SelectAllAsync();
            var dbTournaments = await TTournament.SelectAllAsync();
            var dbSports = await TSport.SelectAllAsync();

            if (predict.IsNullOrEmpty())
            {
                return TLeaderboardRecord.SelectAllPaged(
                        (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element =>
                    {
                        var user = dbUsers.FirstOrDefault(u => u.Id == element.TIdentityUserId);
                        var tournamentToGameType = dbTournamentToGameTypes.FirstOrDefault(t => t.Key == element.TOfficialTournamentToGameTypeKey);
                        var gameType = tournamentToGameType != null
                            ? dbGameTypes.FirstOrDefault(g => g.Key == tournamentToGameType.TGameTypeKey)
                            : null;
                        var tournament = tournamentToGameType != null
                            ? dbTournaments.FirstOrDefault(tr => tr.Key == tournamentToGameType.TTournamentKey)
                            : null;
                        var sport = tournament != null
                            ? dbSports.FirstOrDefault(s => s.Key == tournament.TSportKey)
                            : null;

                        return new LeaderboardDTO()
                        {
                            EntryName = element.EntryName,
                            TournamentName = element.TournamentName,
                            TournamentKey = tournament.Key,
                            Year = tournament != null ? tournament.Year.ToString() : string.Empty,
                            Username = user != null ? user.Username : string.Empty,
                            Points = element.Points,
                            Position = element.Position,
                            PossiblePoints = element.PossiblePoints ?? 0,
                            GameType = gameType != null ? gameType.Name : string.Empty,
                            Sport = sport != null ? sport.Name : string.Empty,
                            Key = element.Key,
                            TraditionalEntryKey = element.TTraditionalEntryKey,
                            FantasyEntryKey = element.TFantasyEntryKey,
                            RandomPickEntryKey = element.TRandomPickEntryKey,
                            EntryEndDateTime = tournament?.EntryEndDateTime
                        };
                    }).ToList();
            }
            else
            {
                return TLeaderboardRecord.SelectByPredictPaged(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element =>
                    {
                        var user = dbUsers.FirstOrDefault(u => u.Id == element.TIdentityUserId);
                        var tournamentToGameType = dbTournamentToGameTypes.FirstOrDefault(t => t.Key == element.TOfficialTournamentToGameTypeKey);
                        var gameType = tournamentToGameType != null
                            ? dbGameTypes.FirstOrDefault(g => g.Key == tournamentToGameType.TGameTypeKey)
                            : null;
                        var tournament = tournamentToGameType != null
                            ? dbTournaments.FirstOrDefault(tr => tr.Key == tournamentToGameType.TTournamentKey)
                            : null;
                        var sport = tournament != null
                            ? dbSports.FirstOrDefault(s => s.Key == tournament.TSportKey)
                            : null;

                        return new LeaderboardDTO()
                        {
                            EntryName = element.EntryName,
                            TournamentName = element.TournamentName,
                            TournamentKey = tournament.Key,
                            Year = tournament != null ? tournament.Year.ToString() : string.Empty,
                            Username = user != null ? user.Username : string.Empty,
                            Points = element.Points,
                            Position = element.Position,
                            PossiblePoints = element.PossiblePoints ?? 0,
                            GameType = gameType != null ? gameType.Name : string.Empty,
                            Sport = sport != null ? sport.Name : string.Empty,
                            Key = element.Key,
                            TraditionalEntryKey = element.TTraditionalEntryKey,
                            FantasyEntryKey = element.TFantasyEntryKey,
                            RandomPickEntryKey = element.TRandomPickEntryKey,
                            EntryEndDateTime = tournament?.EntryEndDateTime
                        };
                    }).ToList();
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
        private static List<LeaderboardDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            var dbUsers = TIdentityUser.SelectAll();
            var dbTournamentToGameTypes = TOfficialTournamentToGameType.SelectAll();
            var dbGameTypes = TGameType.SelectAll();
            var dbTournaments = TTournament.SelectAll();
            var dbSports = TSport.SelectAll();

            if (predict.IsNullOrEmpty())
            {
                return TLeaderboardRecord.SelectAllPaged(
                        (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element =>
                    {
                        var user = dbUsers.FirstOrDefault(u => u.Id == element.TIdentityUserId);
                        var tournamentToGameType = dbTournamentToGameTypes.FirstOrDefault(t => t.Key == element.TOfficialTournamentToGameTypeKey);
                        var gameType = tournamentToGameType != null
                            ? dbGameTypes.FirstOrDefault(g => g.Key == tournamentToGameType.TGameTypeKey)
                            : null;
                        var tournament = tournamentToGameType != null
                            ? dbTournaments.FirstOrDefault(tr => tr.Key == tournamentToGameType.TTournamentKey)
                            : null;
                        var sport = tournament != null
                            ? dbSports.FirstOrDefault(s => s.Key == tournament.TSportKey)
                            : null;

                        if (tournament != null)
                        {
                            Console.WriteLine($"Tour: {tournament.Name}, ElemTour: {element.TournamentName}, Year: {tournament.Year}");
                        }

                        return new LeaderboardDTO()
                        {
                            EntryName = element.EntryName,
                            TournamentName = element.TournamentName,
                            TournamentKey = tournament.Key,
                            Year = tournament != null ? tournament.Year.ToString() : string.Empty,
                            Username = user != null ? user.Username : string.Empty,
                            Points = element.Points,
                            Position = element.Position,
                            PossiblePoints = element.PossiblePoints ?? 0,
                            GameType = gameType != null ? gameType.Name : string.Empty,
                            Sport = sport != null ? sport.Name : string.Empty,
                            Key = element.Key,
                            TraditionalEntryKey = element.TTraditionalEntryKey,
                            FantasyEntryKey = element.TFantasyEntryKey,
                            RandomPickEntryKey = element.TRandomPickEntryKey,
                            EntryEndDateTime = tournament?.EntryEndDateTime
                        };
                    }).ToList();
            }
            else
            {
                return TLeaderboardRecord.SelectByPredictPaged(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element =>
                    {
                        var user = dbUsers.FirstOrDefault(u => u.Id == element.TIdentityUserId);
                        var tournamentToGameType = dbTournamentToGameTypes.FirstOrDefault(t => t.Key == element.TOfficialTournamentToGameTypeKey);
                        var gameType = tournamentToGameType != null
                            ? dbGameTypes.FirstOrDefault(g => g.Key == tournamentToGameType.TGameTypeKey)
                            : null;
                        var tournament = tournamentToGameType != null
                            ? dbTournaments.FirstOrDefault(tr => tr.Key == tournamentToGameType.TTournamentKey)
                            : null;
                        var sport = tournament != null
                            ? dbSports.FirstOrDefault(s => s.Key == tournament.TSportKey)
                            : null;

                        if (tournament != null)
                        {
                            Console.WriteLine($"Tour: {tournament.Name}, ElemTour: {element.TournamentName}, Year: {tournament.Year}");
                        }

                        return new LeaderboardDTO()
                        {
                            EntryName = element.EntryName,
                            TournamentName = element.TournamentName,
                            TournamentKey = tournament.Key,
                            Year = tournament != null ? tournament.Year.ToString() : string.Empty,
                            Username = user != null ? user.Username : string.Empty,
                            Points = element.Points,
                            Position = element.Position,
                            PossiblePoints = element.PossiblePoints ?? 0,
                            GameType = gameType != null ? gameType.Name : string.Empty,
                            Sport = sport != null ? sport.Name : string.Empty,
                            Key = element.Key,
                            TraditionalEntryKey = element.TTraditionalEntryKey,
                            FantasyEntryKey = element.TFantasyEntryKey,
                            RandomPickEntryKey = element.TRandomPickEntryKey,
                            EntryEndDateTime = tournament?.EntryEndDateTime
                        };
                    }).ToList();
            }
        }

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
        /// <param name="leaderboardListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(LeaderboardListQueryPageObject leaderboardListQueryPageObject)
        {
            var predict = string.Empty;

            if (!leaderboardListQueryPageObject.EntryNameSearchTerm.IsNullOrEmpty())
            {
                var dbWhere = $"[EntryName] LIKE '%{leaderboardListQueryPageObject.EntryNameSearchTerm}%'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (!leaderboardListQueryPageObject.TournamentNameSearchTerm.IsNullOrEmpty())
            {
                var dbWhere = $"[TournamentName] LIKE '%{leaderboardListQueryPageObject.TournamentNameSearchTerm}%'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (!leaderboardListQueryPageObject.UsernameSearchTerm.IsNullOrEmpty())
            {
                var dbWhere = $"[Username] LIKE '%{leaderboardListQueryPageObject.UsernameSearchTerm}%'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (!leaderboardListQueryPageObject.GameTypeSearchTerm.Equals(Guid.Empty) && leaderboardListQueryPageObject.GameTypeSearchTerm != null)
            {
                var dbWhere =
                    $"[TOfficialTournamentToGameTypeKey] IN (select ottgt.[Key] from TOfficialTournamentToGameType ottgt where ottgt.TGameTypeKey in ('{leaderboardListQueryPageObject.GameTypeSearchTerm}'))";
                predict = AppendCondition(predict, dbWhere);
            }


            if (!leaderboardListQueryPageObject.TournamentKeySearchTerm.Equals(Guid.Empty) && leaderboardListQueryPageObject.TournamentKeySearchTerm != null)
            {
                var dbWhere =
                    $"[TOfficialTournamentToGameTypeKey] IN (select ottgt.[Key] from TOfficialTournamentToGameType ottgt where ottgt.TTournamentKey = '{leaderboardListQueryPageObject.TournamentKeySearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (!leaderboardListQueryPageObject.SportSearchTerm.Equals(Guid.Empty) && leaderboardListQueryPageObject.SportSearchTerm != null)
            {
                var dbWhere =
                    $"[TOfficialTournamentToGameTypeKey] IN (select ottgt.[Key] from TOfficialTournamentToGameType ottgt where ottgt.TTournamentKey in (select t.[Key] from TTournament t where t.[TSportKey] in ('{leaderboardListQueryPageObject.SportSearchTerm}')))";
                predict = AppendCondition(predict, dbWhere);
            }

            if (leaderboardListQueryPageObject.TournamentYearSearchTerm != null)
            {
                var dbWhere =
                    $"[TOfficialTournamentToGameTypeKey] IN (select ottgt.[Key] from TOfficialTournamentToGameType ottgt where ottgt.TTournamentKey in (select t.[Key] from TTournament t where t.[Year] in ('{leaderboardListQueryPageObject.TournamentYearSearchTerm}')))";
                predict = AppendCondition(predict, dbWhere);
            }

            if (leaderboardListQueryPageObject.GroupToTournamentKey != null)
            {
                var dbWhere =
                    $"({TLeaderboardRecordFields.TTraditionalEntryKey} IN (" +
                    $"select [{TTraditionalEntryFields.Key}] from [{TTraditionalEntry.TableName}] where {TTraditionalEntryFields.TGroupToTournamentKey} = '{leaderboardListQueryPageObject.GroupToTournamentKey}')) " +
                    $"OR " +
                    $"({TLeaderboardRecordFields.TFantasyEntryKey} IN (" +
                    $"select [{TFantasyEntryFields.Key}] from [{TFantasyEntry.TableName}] where {TFantasyEntryFields.TGroupToTournamentKey} = '{leaderboardListQueryPageObject.GroupToTournamentKey}'))";
                predict = AppendCondition(predict, dbWhere);
            }

            return predict;
        }
    }
}
