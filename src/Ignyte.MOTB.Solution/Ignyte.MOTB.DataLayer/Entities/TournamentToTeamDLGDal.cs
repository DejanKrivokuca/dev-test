using Ignyte.MOTB.DataAccess;
using System.Data.Odbc;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.Teams;
using Ignyte.MOTB.DataAccess.Teams.Query;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams.Model;
using Ignyte.MOTB.DataAccess.TournamentToTeams.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class TournamentToTeamDLGDal : ITournamentToTeamDal
    {
        private ILogger<TournamentToTeamDLGDal> _logger;
        public TournamentToTeamDLGDal(ILogger<TournamentToTeamDLGDal> logger)
        {
            _logger = logger;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<TournamentToTeamDTO>> FetchAsync()
        {
            var dbTournamentToTeams = await TTournamentToTeam.SelectAllAsync();
            var result = from dbTournamentToTeam in dbTournamentToTeams
                select CreateDTOForFetch(dbTournamentToTeam);
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<TournamentToTeamDTO> Fetch()
        {
            var dbTournamentToTeams = TTournamentToTeam.SelectAll();
            var result = from dbTournamentToTeam in dbTournamentToTeams
                select CreateDTOForFetch(dbTournamentToTeam);
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<TournamentToTeamDTO>> FetchAsync(string nameFilter)
        {
            var dbTournamentToTeams = await TTournamentToTeam.SelectByFieldAsync("Name", nameFilter);
            var result = from dbTournamentToTeam in dbTournamentToTeams
                select CreateDTOForFetch(dbTournamentToTeam);
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<TournamentToTeamDTO> Fetch(string nameFilter)
        {
            var dbTournamentToTeams = TTournamentToTeam.SelectByField("Name", nameFilter);
            var result = from dbTournamentToTeam in dbTournamentToTeams
                select CreateDTOForFetch(dbTournamentToTeam);
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<TournamentToTeamDTO> FetchAsync(Guid key)
        {
            var dbTournamentToTeam = await TTournamentToTeam.SelectOneAsync(new TTournamentToTeamPrimaryKey(key));
            if (dbTournamentToTeam == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTOForFetch(dbTournamentToTeam);

            return result;
        }

        public async Task<List<TournamentToTeamDTO>> FetchByTournamentKeyAsync(Guid key)
        {
            List<TournamentToTeamDTO> resultList = new List<TournamentToTeamDTO>();

            var dbTournamentToTeams = (await TTournamentToTeam.SelectAllByForeignKeyTTournamentKeyAsync( new TTournamentPrimaryKey(key)));
            if (dbTournamentToTeams == null)
                throw new DataNotFoundException("Project");

            foreach (var dbTournamentToTeam in dbTournamentToTeams)
            {
                resultList.Add(CreateDTOForFetch(dbTournamentToTeam));
            }

            return resultList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public TournamentToTeamDTO Fetch(Guid key)
        {
            var dbTournamentToTeam = TTournamentToTeam.SelectOne(new TTournamentToTeamPrimaryKey(key));
            if (dbTournamentToTeam == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTOForFetch(dbTournamentToTeam);

            return result;
        }

        public List<TournamentToTeamDTO> FetchByTournamentKey(Guid key)
        {
            List<TournamentToTeamDTO> resultList = new List<TournamentToTeamDTO>();
            var dbTournamentToTeams = TTournamentToTeam.SelectAllByForeignKeyTTournamentKey(new TTournamentPrimaryKey(key));
            if (dbTournamentToTeams == null)
                throw new DataNotFoundException("Project");
            foreach (var dbTournamentToTeam in dbTournamentToTeams)
            {
                resultList.Add(CreateDTOForFetch(dbTournamentToTeam));
            }

            return resultList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeamListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TournamentToTeamListWithTotalCountModel> FetchAsyncPaged(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject)
        {
            if (tournamentToTeamListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (tournamentToTeamListQueryPageObject.Take <= 0) return new TournamentToTeamListWithTotalCountModel();

                var predict = CreatePredict(tournamentToTeamListQueryPageObject);
                var dbTournamentToTeamTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(tournamentToTeamListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbTournamentToTeamTotalCount / (int)tournamentToTeamListQueryPageObject.Take);

                var pageSize = tournamentToTeamListQueryPageObject.Take;
                var goToPage = (tournamentToTeamListQueryPageObject.Take + tournamentToTeamListQueryPageObject.Skip) /
                               tournamentToTeamListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbTournamentToTeamDTOList = await GetListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new TournamentToTeamListWithTotalCountModel()
                    { TotalCount = dbTournamentToTeamTotalCount, TournamentToTeamList = dbTournamentToTeamDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {tournamentToTeamListQueryPageObject.Take}, pageCountParameter: {tournamentToTeamListQueryPageObject.Skip}");
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeamListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public TournamentToTeamListWithTotalCountModel FetchPaged(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject)
        {
            if (tournamentToTeamListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (tournamentToTeamListQueryPageObject.Take <= 0) return new TournamentToTeamListWithTotalCountModel();

                var predict = CreatePredict(tournamentToTeamListQueryPageObject);
                var dbTournamentToTeamTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(tournamentToTeamListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbTournamentToTeamTotalCount / (int)tournamentToTeamListQueryPageObject.Take);

                var pageSize = tournamentToTeamListQueryPageObject.Take;
                var goToPage = (tournamentToTeamListQueryPageObject.Take + tournamentToTeamListQueryPageObject.Skip) /
                               tournamentToTeamListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbTournamentToTeamDTOList = GetListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new TournamentToTeamListWithTotalCountModel()
                    { TotalCount = dbTournamentToTeamTotalCount, TournamentToTeamList = dbTournamentToTeamDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {tournamentToTeamListQueryPageObject.Take}, pageCountParameter: {tournamentToTeamListQueryPageObject.Skip}");
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeamListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject)
        {
            if (tournamentToTeamListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (tournamentToTeamListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(tournamentToTeamListQueryPageObject);
                
                return await GetCountOverPredictAsync(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {tournamentToTeamListQueryPageObject.Take}, pageCountParameter: {tournamentToTeamListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeamListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject)
        {
            if (tournamentToTeamListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {   
                if (tournamentToTeamListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(tournamentToTeamListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {tournamentToTeamListQueryPageObject.Take}, pageCountParameter: {tournamentToTeamListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        /// <returns></returns>
        public async Task<TournamentToTeamDTO> InsertAsync(TournamentToTeamDTO tournamentToTeam)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbTournamentToTeam = new TTournamentToTeam()
                {
                    TTeamKey = tournamentToTeam.TTeamKey,
                    TTournamentKey = tournamentToTeam.TTournamentKey,
                    Conference = tournamentToTeam.Conference,
                    OverallRecord = tournamentToTeam.OverallRecord,
                    ConferenceRecord = tournamentToTeam.ConferenceRecord,
                    Seed = tournamentToTeam.Seed,
                    FantasyValue = tournamentToTeam.FantasyValue,
                    CreatedBy = tournamentToTeam.CreatedBy
                };

                await dbTournamentToTeam.InsertAsync(true);
                tournamentToTeam.Key = dbTournamentToTeam.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                throw;
            }


            return await Task.FromResult(tournamentToTeam);
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        /// <returns></returns>
        public async Task<TournamentToTeamDTO> InsertWithTeamAsync(TournamentToTeamDTO tournamentToTeam)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                var teamExist = await TTeam.ExistsAsync(new TTeamPrimaryKey(tournamentToTeam.TTeamKey));
                if (!teamExist)
                {
                    var dbTeam = new TTeam()
                    {
                        ShortName = tournamentToTeam.TeamShortName,
                        Name = tournamentToTeam.TeamName,
                        Icon = tournamentToTeam.TeamIcon,
                        CreatedBy = tournamentToTeam.CreatedBy
                    };
                    await dbTeam.InsertAsync(true);
                    tournamentToTeam.TTeamKey = dbTeam.Key!.Value;
                }

                var dbTournamentToTeam = new TTournamentToTeam()
                {
                    TTeamKey = tournamentToTeam.TTeamKey,
                    TTournamentKey = tournamentToTeam.TTournamentKey,
                    Conference = tournamentToTeam.Conference,
                    OverallRecord = tournamentToTeam.OverallRecord,
                    ConferenceRecord = tournamentToTeam.ConferenceRecord,
                    Seed = tournamentToTeam.Seed,
                    FantasyValue = tournamentToTeam.FantasyValue,
                    CreatedBy = tournamentToTeam.CreatedBy
                };
                await dbTournamentToTeam.InsertAsync(true);
                tournamentToTeam.Key = dbTournamentToTeam.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Insert failed with {ex}");
                throw;
            }

            return await Task.FromResult(tournamentToTeam);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        /// <returns></returns>
        public async Task<TournamentToTeamDTO> UpdateAsync(TournamentToTeamDTO tournamentToTeam)
        {
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TTournamentToTeam.ExistsAsync(new TTournamentToTeamPrimaryKey(tournamentToTeam.Key)))
                {
                    var dbTournamentToTeam =
                        await TTournamentToTeam.SelectOneAsync(new TTournamentToTeamPrimaryKey(tournamentToTeam.Key));
                    if (dbTournamentToTeam != null)
                    {
                        dbTournamentToTeam.TTeamKey = tournamentToTeam.TTeamKey;
                        dbTournamentToTeam.TTournamentKey = tournamentToTeam.TTournamentKey;
                        dbTournamentToTeam.Conference = tournamentToTeam.Conference;
                        dbTournamentToTeam.OverallRecord = tournamentToTeam.OverallRecord;
                        dbTournamentToTeam.ConferenceRecord = tournamentToTeam.ConferenceRecord;
                        dbTournamentToTeam.Seed = tournamentToTeam.Seed;
                        dbTournamentToTeam.FantasyValue = tournamentToTeam.FantasyValue;
                        dbTournamentToTeam.LastUpdatedBy = tournamentToTeam.LastUpdatedBy;

                        await dbTournamentToTeam.UpdateAsync();
                    }
                }
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update Team failed with {ex}");
                throw;
            }

            return await Task.FromResult(tournamentToTeam);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentToTeam"></param>
        /// <returns></returns>
        public async Task<TournamentToTeamDTO> UpdateWithTeamAsync(TournamentToTeamDTO tournamentToTeam)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                var teamExist = await TTeam.ExistsAsync(new TTeamPrimaryKey(tournamentToTeam.TTeamKey));
                if (teamExist)
                {
                    var dbTeam = await TTeam.SelectOneAsync(new TTeamPrimaryKey(tournamentToTeam.TTeamKey));
                    if (dbTeam != null)
                    {
                        dbTeam.ShortName = tournamentToTeam.TeamShortName;
                        dbTeam.Name = tournamentToTeam.TeamName;
                        dbTeam.Icon = tournamentToTeam.TeamIcon;
                        dbTeam.LastUpdatedBy = tournamentToTeam.LastUpdatedBy;
                        await dbTeam.UpdateAsync();
                    }
                }

                if (await TTournamentToTeam.ExistsAsync(new TTournamentToTeamPrimaryKey(tournamentToTeam.Key)))
                {
                    var dbTournamentToTeam =
                        await TTournamentToTeam.SelectOneAsync(new TTournamentToTeamPrimaryKey(tournamentToTeam.Key));
                    if (dbTournamentToTeam != null)
                    {
                        dbTournamentToTeam.TTeamKey = tournamentToTeam.TTeamKey;
                        dbTournamentToTeam.TTournamentKey = tournamentToTeam.TTournamentKey;
                        dbTournamentToTeam.Conference = tournamentToTeam.Conference;
                        dbTournamentToTeam.OverallRecord = tournamentToTeam.OverallRecord;
                        dbTournamentToTeam.ConferenceRecord = tournamentToTeam.ConferenceRecord;
                        dbTournamentToTeam.Seed = tournamentToTeam.Seed;
                        dbTournamentToTeam.FantasyValue = tournamentToTeam.FantasyValue;
                        dbTournamentToTeam.LastUpdatedBy = tournamentToTeam.LastUpdatedBy;

                        await dbTournamentToTeam.UpdateAsync();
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

            return await Task.FromResult(tournamentToTeam);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TTournamentToTeam.ExistsAsync(new TTournamentToTeamPrimaryKey(key)))
            {
                return await TTournamentToTeam.DeleteAsync(new TTournamentToTeamPrimaryKey(key));
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> ExistsAsync(Guid key)
        {
            return await TTournamentToTeam.ExistsAsync(new TTournamentToTeamPrimaryKey(key));
        }

        /// <summary>
        /// Fetch tournament teams that are actually used in the master bracket's games.
        /// Used to filter available teams for Fantasy and RandomPick entry creation.
        /// </summary>
        public async Task<List<TournamentToTeamDTO>> FetchByMasterBracketAsync(Guid tournamentKey)
        {
            try
            {
                var data = await TTournamentToTeam.SelectByMasterBracketAsync(tournamentKey);
                return data.Select(row => new TournamentToTeamDTO
                {
                    Key = row.Key,
                    TTournamentKey = row.TTournamentKey,
                    TTeamKey = row.TTeamKey,
                    TeamName = row.TeamName,
                    TeamShortName = row.TeamShortName,
                    TeamIcon = row.TeamIcon,
                    Seed = row.Seed,
                    Conference = row.Conference,
                    OverallRecord = row.OverallRecord,
                    ConferenceRecord = row.ConferenceRecord,
                    FantasyValue = row.FantasyValue,
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError("FetchByMasterBracketAsync failed with {ExceptionObject}", ex);
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static async Task<List<TournamentToTeamDTO>> GetListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TTournamentToTeam.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(dbTournamentToTeam => CreateDTOForFetch(dbTournamentToTeam))
                    .ToList();
            }
            else
            {
                return (await TTournamentToTeam.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(dbTournamentToTeam =>  CreateDTOForFetch(dbTournamentToTeam))
                    .ToList();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static List<TournamentToTeamDTO> GetListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TTournamentToTeam.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(dbTournamentToTeam => CreateDTOForFetch(dbTournamentToTeam))
                    .ToList();
            }
            else
            {
                return TTournamentToTeam.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(dbTournamentToTeam => CreateDTOForFetch(dbTournamentToTeam))
                    .ToList();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbTournamentToTeam"></param>
        /// <returns></returns>
        private static TournamentToTeamDTO CreateDTOForFetch(TTournamentToTeam dbTournamentToTeam)
        {
            var dbTeam = TTeam.SelectOne(new TTeamPrimaryKey(dbTournamentToTeam.TTeamKey));

            return new TournamentToTeamDTO
            {
                Key = dbTournamentToTeam.Key,
                TTeamKey = dbTournamentToTeam.TTeamKey,
                TTournamentKey = dbTournamentToTeam.TTournamentKey,
                Conference = dbTournamentToTeam.Conference,
                OverallRecord = dbTournamentToTeam.OverallRecord,
                ConferenceRecord = dbTournamentToTeam.ConferenceRecord,
                Seed = dbTournamentToTeam.Seed,
                FantasyValue = dbTournamentToTeam.FantasyValue,
                TeamName = dbTeam is not null ? dbTeam.Name : "",
                TeamShortName = dbTeam is not null ? dbTeam.ShortName : "",
                TeamIcon = dbTeam?.Icon,
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="predict"></param>
        /// <returns></returns>
        private static async Task<int> GetCountOverPredictAsync(string predict)
        {
            if (predict.IsNullOrEmpty())
            {
                return await TTournamentToTeam.SelectAllCountAsync();
            }
            else
            { 
                return await TTournamentToTeam.SelectAllCountByPredictAsync(predict);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="predict"></param>
        /// <returns></returns>
        private static int GetCountOverPredict(string predict)
        {
            if (predict.IsNullOrEmpty())
            {
                return TTournamentToTeam.SelectAllCount();
            }
            else
            {
                return TTournamentToTeam.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="tournamentToTeamListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(tournamentToTeamListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{tournamentToTeamListQueryPageObject.SortBy}]{GetSortDirection(tournamentToTeamListQueryPageObject.SortDirection)}";
        }

        /// <summary>
        /// 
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
        /// <param name="tournamentToTeamListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject)
        {
            // $"[Name] LIKE '%{tournamentToTeamListQueryPageObject.NameSearchTerm}%' AND [Value] LIKE '%{tournamentToTeamListQueryPageObject.ValueSearchTerm}%' AND [Description] LIKE '%{tournamentToTeamListQueryPageObject.DescriptionSearchTerm}%'";
            return $"";
        }
    }
}

