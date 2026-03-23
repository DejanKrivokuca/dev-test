using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Teams;
using Ignyte.MOTB.DataAccess.Teams.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.Teams.Models;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class TeamDLGDal : ITeamDal
    {
        private ILogger<TeamDLGDal> _logger;

        public TeamDLGDal(ILogger<TeamDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Async fetch of all elements
        /// </summary>
        /// <returns></returns>
        public async Task<List<TeamDTO>> FetchAsync()
        {
            var dbTeams = await TTeam.SelectAllAsync();
            var result = from dbTeam in dbTeams
                         select CreateDTOForFetch(dbTeam);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of all elements
        /// </summary>
        /// <returns></returns>
        public List<TeamDTO> Fetch()
        {
            var dbTeams = TTeam.SelectAll();
            var result = from dbTeam in dbTeams
                         select CreateDTOForFetch(dbTeam);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<TeamDTO>> FetchAsync(string nameFilter)
        {
            var dbTeams = await TTeam.SelectByFieldAsync("Name", nameFilter);
            var result = from dbTeam in dbTeams
                         select CreateDTOForFetch(dbTeam);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<TeamDTO> Fetch(string nameFilter)
        {
            var dbTeams = TTeam.SelectByField("Name", nameFilter);
            var result = from dbTeam in dbTeams
                         select CreateDTOForFetch(dbTeam);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<TeamDTO> FetchAsync(Guid key)
        {
            var dbTeam = await TTeam.SelectOneAsync(new TTeamPrimaryKey(key));
            if (dbTeam == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTOForFetch(dbTeam);

            return result;
        }

        /// <summary>
        /// Fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public TeamDTO Fetch(Guid key)
        {
            var dbTeam = TTeam.SelectOne(new TTeamPrimaryKey(key));
            if (dbTeam == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTOForFetch(dbTeam);

            return result;
        }

        /// <summary>
        /// Async paged fetch filtered by predict
        /// </summary>
        /// <param name="teamListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TeamListWithTotalCountModel> FetchPagedAsync(TeamListQueryPageObject teamListQueryPageObject)
        {
            if (teamListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (teamListQueryPageObject.Take <= 0) return new TeamListWithTotalCountModel();

                var predict = CreatePredict(teamListQueryPageObject);

                var dbTeamTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(teamListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbTeamTotalCount / (int)teamListQueryPageObject.Take);

                var pageSize = teamListQueryPageObject.Take;
                var goToPage = (teamListQueryPageObject.Take + teamListQueryPageObject.Skip) /
                               teamListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbTeamDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new TeamListWithTotalCountModel()
                { TotalCount = dbTeamTotalCount, TeamList = dbTeamDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {teamListQueryPageObject.Take}, pageCountParameter: {teamListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Paged fetch filtered by predict
        /// </summary>
        /// <param name="teamListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public TeamListWithTotalCountModel FetchPaged(TeamListQueryPageObject teamListQueryPageObject)
        {
            if (teamListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (teamListQueryPageObject.Take <= 0) return new TeamListWithTotalCountModel();

                var predict = CreatePredict(teamListQueryPageObject);
                var dbTeamTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(teamListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbTeamTotalCount / (int)teamListQueryPageObject.Take);

                var pageSize = teamListQueryPageObject.Take;
                var goToPage = (teamListQueryPageObject.Take + teamListQueryPageObject.Skip) /
                               teamListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbTeamDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new TeamListWithTotalCountModel()
                { TotalCount = dbTeamTotalCount, TeamList = dbTeamDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {teamListQueryPageObject.Take}, pageCountParameter: {teamListQueryPageObject.Skip}");
        }


        /// <summary>
        /// Async fetch of total count filtered by predict
        /// </summary>
        /// <param name="teamListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(TeamListQueryPageObject teamListQueryPageObject)
        {
            if (teamListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (teamListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(teamListQueryPageObject);

                return await GetCountOverPredictAsync(predict);

            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {teamListQueryPageObject.Take}, pageCountParameter: {teamListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Fetch of total count filtered by predict
        /// </summary>
        /// <param name="teamListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(TeamListQueryPageObject teamListQueryPageObject)
        {
            if (teamListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (teamListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(teamListQueryPageObject);
                return GetCountOverPredict(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {teamListQueryPageObject.Take}, pageCountParameter: {teamListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Async insert
        /// </summary>
        /// <param name="team"></param>
        /// <returns></returns>
        public async Task<TeamDTO> InsertAsync(TeamDTO team)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbTeam =
                new TTeam()
                {
                    Name = team.Name,
                    ShortName = team.ShortName,
                    CreatedBy = team.CreatedBy,
                    Icon = team.Icon
                };

                await dbTeam.InsertAsync(true);
                team.Key = dbTeam.Key;
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                throw;
            }

            return await Task.FromResult(team);
        }

        /// <summary>
        /// Async update
        /// </summary>
        /// <param name="team"></param>
        /// <returns></returns>
        public async Task<TeamDTO> UpdateAsync(TeamDTO team)
        {
            TransactionHelper.BeginTransaction();
            try
            {

                if (await TTeam.ExistsAsync(new TTeamPrimaryKey(team.Key)))
                {
                    var dbTeam = await TTeam.SelectOneAsync(new TTeamPrimaryKey(team.Key));
                    if (dbTeam != null)
                    {
                        dbTeam.Name = team.Name;
                        dbTeam.ShortName = team.ShortName;
                        dbTeam.LastUpdatedBy = team.LastUpdatedBy;
                        dbTeam.Icon = team.Icon;

                        await dbTeam.UpdateAsync();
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

            return await Task.FromResult(team);
        }

        /// <summary>
        /// Async delete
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
                if (await TTeam.ExistsAsync(new TTeamPrimaryKey(key)))
                {
                    await TTeam.DeleteAsync(new TTeamPrimaryKey(key));
                }

                TransactionHelper.CommitTransaction();
                elementDeleted = true;
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete Team failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(elementDeleted);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> ExistsAsync(Guid key)
        {
            return await TTeam.ExistsAsync(new TTeamPrimaryKey(key));
        }

        /// <summary>
        /// Swap a placeholder team with the actual winner team across all tournament data
        /// (master bracket, user brackets, fantasy drafts, random picks).
        /// Recalculates leaderboard after swap.
        /// </summary>
        public async Task<bool> SwapTeamInTournamentAsync(Guid tournamentKey, Guid oldTeamKey, Guid newTeamKey)
        {
            // SP handles its own transaction — no DAL-level TransactionHelper to avoid
            // double-nested transaction rollback issues.
            var result = await TTeam.SwapTeamInTournamentAsync(tournamentKey, oldTeamKey, newTeamKey);

            // Recalculate leaderboard after swap
            var tournament = await TTournament.SelectOneAsync(new TTournamentPrimaryKey(tournamentKey));
            if (tournament != null)
            {
                var calculationResult = await TBracket.RecalculatePoints(tournament.MasterTBracketKey);
                if (calculationResult > 0)
                {
                    throw new Exception($"Master bracket point calculation failed. Error code {calculationResult}");
                }
            }

            return result;
        }

        /// <summary>
        /// Async create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static async Task<List<TeamDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TTeam.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(dbTeam => CreateDTOForFetch(dbTeam)).ToList();
            }
            else
            {
                return (await TTeam.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(dbTeam => CreateDTOForFetch(dbTeam)).ToList();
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
        private static List<TeamDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TTeam.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(dbTeam => CreateDTOForFetch(dbTeam))
                    .ToList();
            }
            else
            {
                return TTeam.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(dbTeam => CreateDTOForFetch(dbTeam))
                    .ToList();
            }
        }

        /// <summary>
        /// Create DTO as separate method
        /// </summary>
        /// <param name="team"></param>
        /// <returns></returns>
        private static TeamDTO CreateDTOForFetch(TTeam team)
        {
            return new TeamDTO()
            {
                Key = team.Key,
                Name = team.Name,
                ShortName = team.ShortName,
                Icon = team.Icon,
                DataCollectorId = team.DataCollectorId ?? "",
            };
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
                return await TTeam.SelectAllCountAsync();
            }
            else
            {
                return await TTeam.SelectAllCountByPredictAsync(predict);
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
                return TTeam.SelectAllCount();
            }
            else
            {
                return TTeam.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="teamListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(TeamListQueryPageObject teamListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(teamListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{teamListQueryPageObject.SortBy}]{GetSortDirection(teamListQueryPageObject.SortDirection)}";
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
        /// <param name="teamListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(TeamListQueryPageObject teamListQueryPageObject)
        {
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(teamListQueryPageObject.NameSearchTerm))
                parts.Add($"[{TTeamFields.Name}] LIKE '%{teamListQueryPageObject.NameSearchTerm}%'");
            if (!string.IsNullOrEmpty(teamListQueryPageObject.DataCollectorIdSearchTerm))
                parts.Add($"[{TTeamFields.DataCollectorId}] LIKE '%{teamListQueryPageObject.DataCollectorIdSearchTerm}%'");
            return parts.Count > 0 ? string.Join(" AND ", parts) : "";
        }
    }
}

