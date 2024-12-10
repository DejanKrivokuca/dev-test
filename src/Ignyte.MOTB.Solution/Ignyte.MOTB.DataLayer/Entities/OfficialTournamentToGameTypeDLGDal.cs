using Ignyte.MOTB.DataAccess;
using System.Data.Odbc;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.Teams;
using Ignyte.MOTB.DataAccess.Teams.Query;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes.Models;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class OfficialTournamentToGameTypeDLGDal : IOfficialTournamentToGameTypeDal
    {
        private ILogger<OfficialTournamentToGameTypeDLGDal> _logger;
        public OfficialTournamentToGameTypeDLGDal(ILogger<OfficialTournamentToGameTypeDLGDal> logger)
        {
            _logger = logger;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<OfficialTournamentToGameTypeDTO>> FetchAsync()
        {
            var dbOfficialTournamentToGameTypes = await TOfficialTournamentToGameType.SelectAllAsync();
            var result = from dbOfficialTournamentToGameType in dbOfficialTournamentToGameTypes
                select CreateDTOForFetch(dbOfficialTournamentToGameType);
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<OfficialTournamentToGameTypeDTO> Fetch()
        {
            var dbOfficialTournamentToGameTypes = TOfficialTournamentToGameType.SelectAll();
            var result = from dbOfficialTournamentToGameType in dbOfficialTournamentToGameTypes
                select CreateDTOForFetch(dbOfficialTournamentToGameType);
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<OfficialTournamentToGameTypeDTO>> FetchAsync(string nameFilter)
        {
            var dbOfficialTournamentToGameTypes = await TOfficialTournamentToGameType.SelectByFieldAsync("Name", nameFilter);
            var result = from dbOfficialTournamentToGameType in dbOfficialTournamentToGameTypes
                select CreateDTOForFetch(dbOfficialTournamentToGameType);
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<OfficialTournamentToGameTypeDTO> Fetch(string nameFilter)
        {
            var dbOfficialTournamentToGameTypes = TOfficialTournamentToGameType.SelectByField("Name", nameFilter);
            var result = from dbOfficialTournamentToGameType in dbOfficialTournamentToGameTypes
                select CreateDTOForFetch(dbOfficialTournamentToGameType);
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<OfficialTournamentToGameTypeDTO> FetchAsync(Guid key)
        {
            var dbOfficialTournamentToGameType = await TOfficialTournamentToGameType.SelectOneAsync(new TOfficialTournamentToGameTypePrimaryKey(key));
            if (dbOfficialTournamentToGameType == null)
                throw new DataNotFoundException("OfficialTournamentToGameType");
            var result = CreateDTOForFetch(dbOfficialTournamentToGameType);

            return result;
        }

        public async Task<List<OfficialTournamentToGameTypeDTO>> FetchByOfficialTournamentToGameTypeKeyAsync(Guid key)
        {
            List<OfficialTournamentToGameTypeDTO> resultList = new List<OfficialTournamentToGameTypeDTO>();

            var dbOfficialTournamentToGameTypes = (await TOfficialTournamentToGameType.SelectAllByForeignKeyTTournamentKeyAsync( new TTournamentPrimaryKey(key)));
            if (dbOfficialTournamentToGameTypes == null)
                throw new DataNotFoundException("OfficialTournamentToGameType");

            foreach (var dbOfficialTournamentToGameType in dbOfficialTournamentToGameTypes)
            {
                resultList.Add(CreateDTOForFetch(dbOfficialTournamentToGameType));
            }

            return resultList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public OfficialTournamentToGameTypeDTO Fetch(Guid key)
        {
            var dbOfficialTournamentToGameType = TOfficialTournamentToGameType.SelectOne(new TOfficialTournamentToGameTypePrimaryKey(key));
            if (dbOfficialTournamentToGameType == null)
                throw new DataNotFoundException("OfficialTournamentToGameType");
            var result = CreateDTOForFetch(dbOfficialTournamentToGameType);

            return result;
        }

        public List<OfficialTournamentToGameTypeDTO> FetchByTournamentKey(Guid key)
        {
            List<OfficialTournamentToGameTypeDTO> resultList = new List<OfficialTournamentToGameTypeDTO>();
            var dbOfficialTournamentToGameTypes = TOfficialTournamentToGameType.SelectAllByForeignKeyTTournamentKey(new TTournamentPrimaryKey(key));
            if (dbOfficialTournamentToGameTypes == null)
                throw new DataNotFoundException("OfficialTournamentToGameType");
            foreach (var dbOfficialTournamentToGameType in dbOfficialTournamentToGameTypes)
            {
                resultList.Add(CreateDTOForFetch(dbOfficialTournamentToGameType));
            }

            return resultList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="officialTournamentToGameTypeListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<OfficialTournamentToGameTypeListWithTotalCountModel> FetchAsyncPaged(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject)
        {
            if (officialTournamentToGameTypeListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (officialTournamentToGameTypeListQueryPageObject.Take <= 0) return new OfficialTournamentToGameTypeListWithTotalCountModel();

                var predict = CreatePredict(officialTournamentToGameTypeListQueryPageObject);
                var dbOfficialTournamentToGameTypeTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(officialTournamentToGameTypeListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbOfficialTournamentToGameTypeTotalCount / (int)officialTournamentToGameTypeListQueryPageObject.Take);

                var pageSize = officialTournamentToGameTypeListQueryPageObject.Take;
                var goToPage = (officialTournamentToGameTypeListQueryPageObject.Take + officialTournamentToGameTypeListQueryPageObject.Skip) /
                               officialTournamentToGameTypeListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbOfficialTournamentToGameTypeDTOList = await GetListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new OfficialTournamentToGameTypeListWithTotalCountModel()
                    { TotalCount = dbOfficialTournamentToGameTypeTotalCount, OfficialTournamentToGameTypeList = dbOfficialTournamentToGameTypeDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {officialTournamentToGameTypeListQueryPageObject.Take}, pageCountParameter: {officialTournamentToGameTypeListQueryPageObject.Skip}");
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="officialTournamentToGameTypeListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public OfficialTournamentToGameTypeListWithTotalCountModel FetchPaged(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject)
        {
            if (officialTournamentToGameTypeListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (officialTournamentToGameTypeListQueryPageObject.Take <= 0) return new OfficialTournamentToGameTypeListWithTotalCountModel();

                var predict = CreatePredict(officialTournamentToGameTypeListQueryPageObject);
                var dbOfficialTournamentToGameTypeTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(officialTournamentToGameTypeListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbOfficialTournamentToGameTypeTotalCount / (int)officialTournamentToGameTypeListQueryPageObject.Take);

                var pageSize = officialTournamentToGameTypeListQueryPageObject.Take;
                var goToPage = (officialTournamentToGameTypeListQueryPageObject.Take + officialTournamentToGameTypeListQueryPageObject.Skip) /
                               officialTournamentToGameTypeListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbOfficialTournamentToGameTypeDTOList = GetListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new OfficialTournamentToGameTypeListWithTotalCountModel()
                    { TotalCount = dbOfficialTournamentToGameTypeTotalCount, OfficialTournamentToGameTypeList = dbOfficialTournamentToGameTypeDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {officialTournamentToGameTypeListQueryPageObject.Take}, pageCountParameter: {officialTournamentToGameTypeListQueryPageObject.Skip}");
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="officialTournamentToGameTypeListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject)
        {
            if (officialTournamentToGameTypeListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (officialTournamentToGameTypeListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(officialTournamentToGameTypeListQueryPageObject);
                
                return await GetCountOverPredictAsync(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {officialTournamentToGameTypeListQueryPageObject.Take}, pageCountParameter: {officialTournamentToGameTypeListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="officialTournamentToGameTypeListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject)
        {
            if (officialTournamentToGameTypeListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {   
                if (officialTournamentToGameTypeListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(officialTournamentToGameTypeListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {officialTournamentToGameTypeListQueryPageObject.Take}, pageCountParameter: {officialTournamentToGameTypeListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="officialTournamentToGameType"></param>
        /// <returns></returns>
        public async Task<OfficialTournamentToGameTypeDTO> InsertAsync(OfficialTournamentToGameTypeDTO officialTournamentToGameType)
        {
            var dbOfficialTournamentToGameType = new TOfficialTournamentToGameType()
            {
                TTournamentKey = officialTournamentToGameType.TTournamentKey,
                TGameTypeKey = officialTournamentToGameType.TGameTypeKey,
                TMessageBoard = officialTournamentToGameType.TMessageBoard,
                Prizepool = officialTournamentToGameType.Prizepool,
                FantasySalaryCup = officialTournamentToGameType.FantasySalaryCup,
                IsPlayableOfficially = officialTournamentToGameType.IsPlayableOfficially,
                IsPlayableByGroup = officialTournamentToGameType.IsPlayableByGroup,
            };
            await dbOfficialTournamentToGameType.InsertAsync(true);
            officialTournamentToGameType.Key = dbOfficialTournamentToGameType.Key;



            return await Task.FromResult(officialTournamentToGameType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="officialTournamentToGameType"></param>
        /// <returns></returns>
        //public async Task<OfficialTournamentToGameTypeDTO> InsertWithTeamAsync(OfficialTournamentToGameTypeDTO officialTournamentToGameType)
        //{
        //      TODOI
        //    // Begin the transaction context
        //    TransactionHelper.BeginTransaction();
        //    try
        //    {
        //        var teamExist = await TTeam.ExistsAsync(new TTeamPrimaryKey(officialTournamentToGameType.TTeamKey));
        //        if (!teamExist)
        //        {
        //            var dbTeam = new TTeam()
        //            {
        //                ShortName = officialTournamentToGameType.TeamShortName,
        //                Name = officialTournamentToGameType.TeamName
        //            };
        //            await dbTeam.InsertAsync(true);
        //            officialTournamentToGameType.TTeamKey = dbTeam.Key!.Value;
        //        }

        //        var dbOfficialTournamentToGameType = new TOfficialTournamentToGameType()
        //        {
        //            TTeamKey = officialTournamentToGameType.TTeamKey,
        //            TTournamentKey = officialTournamentToGameType.TTournamentKey,
        //            Conference = officialTournamentToGameType.Conference,
        //            OverallRecord = officialTournamentToGameType.OverallRecord,
        //            ConferenceRecord = officialTournamentToGameType.ConferenceRecord,
        //            Seed = officialTournamentToGameType.Seed,
        //            FantasyValue = officialTournamentToGameType.FantasyValue
        //        };
        //        await dbOfficialTournamentToGameType.InsertAsync(true);
        //        officialTournamentToGameType.Key = dbOfficialTournamentToGameType.Key;

        //        TransactionHelper.CommitTransaction();
        //    }
        //    catch (Exception ex)
        //    {
        //        // Rollback is automatic if scope.Complete() is not called
        //        TransactionHelper.RollbackTransaction();
        //        _logger.LogError($"Insert failed with {ex}");
        //        throw;
        //    }

        //    return await Task.FromResult(officialTournamentToGameType);
        //}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="officialTournamentToGameType"></param>
        /// <returns></returns>
        public async Task<OfficialTournamentToGameTypeDTO> UpdateAsync(OfficialTournamentToGameTypeDTO officialTournamentToGameType)
        {
            if (await TOfficialTournamentToGameType.ExistsAsync(new TOfficialTournamentToGameTypePrimaryKey(officialTournamentToGameType.Key)))
            {
                var dbOfficialTournamentToGameType =
                    await TOfficialTournamentToGameType.SelectOneAsync(new TOfficialTournamentToGameTypePrimaryKey(officialTournamentToGameType.Key));
                if (dbOfficialTournamentToGameType != null)
                {
                    dbOfficialTournamentToGameType.TTournamentKey = officialTournamentToGameType.TTournamentKey;
                    dbOfficialTournamentToGameType.TGameTypeKey = officialTournamentToGameType.TGameTypeKey;
                    dbOfficialTournamentToGameType.TMessageBoard = officialTournamentToGameType.TMessageBoard;
                    dbOfficialTournamentToGameType.Prizepool = officialTournamentToGameType.Prizepool;
                    dbOfficialTournamentToGameType.FantasySalaryCup = officialTournamentToGameType.FantasySalaryCup;
                    dbOfficialTournamentToGameType.IsPlayableOfficially = officialTournamentToGameType.IsPlayableOfficially;
                    dbOfficialTournamentToGameType.IsPlayableByGroup = officialTournamentToGameType.IsPlayableByGroup;

                    await dbOfficialTournamentToGameType.UpdateAsync();
                }
            }


            return await Task.FromResult(officialTournamentToGameType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="officialTournamentToGameType"></param>
        /// <returns></returns>
        //public async Task<OfficialTournamentToGameTypeDTO> UpdateWithTeamAsync(OfficialTournamentToGameTypeDTO officialTournamentToGameType)
        //{
        // TODOI
        //    // Begin the transaction context
        //    TransactionHelper.BeginTransaction();
        //    try
        //    {
        //        var teamExist = await TTeam.ExistsAsync(new TTeamPrimaryKey(officialTournamentToGameType.TTeamKey));
        //        if (teamExist)
        //        {
        //            var dbTeam = await TTeam.SelectOneAsync(new TTeamPrimaryKey(officialTournamentToGameType.TTeamKey));
        //            if (dbTeam != null)
        //            {
        //                dbTeam.ShortName = officialTournamentToGameType.TeamShortName;
        //                dbTeam.Name = officialTournamentToGameType.TeamName;
        //                await dbTeam.UpdateAsync();
        //            }
        //        }

        //        if (await TOfficialTournamentToGameType.ExistsAsync(new TOfficialTournamentToGameTypePrimaryKey(officialTournamentToGameType.Key)))
        //        {
        //            var dbOfficialTournamentToGameType =
        //                await TOfficialTournamentToGameType.SelectOneAsync(new TOfficialTournamentToGameTypePrimaryKey(officialTournamentToGameType.Key));
        //            if (dbOfficialTournamentToGameType != null)
        //            {
        //                dbOfficialTournamentToGameType.TTeamKey = officialTournamentToGameType.TTeamKey;
        //                dbOfficialTournamentToGameType.TTournamentKey = officialTournamentToGameType.TTournamentKey;
        //                dbOfficialTournamentToGameType.Conference = officialTournamentToGameType.Conference;
        //                dbOfficialTournamentToGameType.OverallRecord = officialTournamentToGameType.OverallRecord;
        //                dbOfficialTournamentToGameType.ConferenceRecord = officialTournamentToGameType.ConferenceRecord;
        //                dbOfficialTournamentToGameType.Seed = officialTournamentToGameType.Seed;
        //                dbOfficialTournamentToGameType.FantasyValue = officialTournamentToGameType.FantasyValue;

        //                await dbOfficialTournamentToGameType.UpdateAsync();
        //            }
        //        }

        //        TransactionHelper.CommitTransaction();
        //    }
        //    catch (Exception ex)
        //    {
        //        // Rollback is automatic if scope.Complete() is not called
        //        TransactionHelper.RollbackTransaction();
        //        _logger.LogError($"Update failed with {ex}");
        //        throw;
        //    }

        //    return await Task.FromResult(officialTournamentToGameType);
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TOfficialTournamentToGameType.ExistsAsync(new TOfficialTournamentToGameTypePrimaryKey(key)))
            {
                return await TOfficialTournamentToGameType.DeleteAsync(new TOfficialTournamentToGameTypePrimaryKey(key));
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
            return await TOfficialTournamentToGameType.ExistsAsync(new TOfficialTournamentToGameTypePrimaryKey(key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static async Task<List<OfficialTournamentToGameTypeDTO>> GetListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TOfficialTournamentToGameType.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(dbOfficialTournamentToGameType => CreateDTOForFetch(dbOfficialTournamentToGameType))
                    .ToList();
            }
            else
            {
                return (await TOfficialTournamentToGameType.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(dbOfficialTournamentToGameType =>  CreateDTOForFetch(dbOfficialTournamentToGameType))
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
        private static List<OfficialTournamentToGameTypeDTO> GetListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TOfficialTournamentToGameType.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(dbOfficialTournamentToGameType => CreateDTOForFetch(dbOfficialTournamentToGameType))
                    .ToList();
            }
            else
            {
                return TOfficialTournamentToGameType.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(dbOfficialTournamentToGameType => CreateDTOForFetch(dbOfficialTournamentToGameType))
                    .ToList();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbOfficialTournamentToGameType"></param>
        /// <returns></returns>
        private static OfficialTournamentToGameTypeDTO CreateDTOForFetch(TOfficialTournamentToGameType dbOfficialTournamentToGameType)
        {
            // var dbTeam = TTeam.SelectOne(new TTeamPrimaryKey(dbOfficialTournamentToGameType.TTeamKey));

            return new OfficialTournamentToGameTypeDTO
            {
                Key = dbOfficialTournamentToGameType.Key,
                //TTeamKey = dbOfficialTournamentToGameType.TTeamKey,
                //TTournamentKey = dbOfficialTournamentToGameType.TTournamentKey,
                //Conference = dbOfficialTournamentToGameType.Conference,
                //OverallRecord = dbOfficialTournamentToGameType.OverallRecord,
                //ConferenceRecord = dbOfficialTournamentToGameType.ConferenceRecord,
                //Seed = dbOfficialTournamentToGameType.Seed,
                //FantasyValue = dbOfficialTournamentToGameType.FantasyValue,
                //TeamName = dbTeam is not null ? dbTeam.Name : "",
                //TeamShortName = dbTeam is not null ? dbTeam.ShortName : ""


                TTournamentKey = dbOfficialTournamentToGameType.TTournamentKey,
                TGameTypeKey = dbOfficialTournamentToGameType.TGameTypeKey,
                TMessageBoard = dbOfficialTournamentToGameType.TMessageBoard,
                Prizepool = dbOfficialTournamentToGameType.Prizepool,
                FantasySalaryCup = dbOfficialTournamentToGameType.FantasySalaryCup,
                IsPlayableOfficially = dbOfficialTournamentToGameType.IsPlayableOfficially,
                IsPlayableByGroup = dbOfficialTournamentToGameType.IsPlayableByGroup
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
                return await TOfficialTournamentToGameType.SelectAllCountAsync();
            }
            else
            { 
                return await TOfficialTournamentToGameType.SelectAllCountByPredictAsync(predict);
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
                return TOfficialTournamentToGameType.SelectAllCount();
            }
            else
            {
                return TOfficialTournamentToGameType.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="officialTournamentToGameTypeListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(officialTournamentToGameTypeListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{officialTournamentToGameTypeListQueryPageObject.SortBy}]{GetSortDirection(officialTournamentToGameTypeListQueryPageObject.SortDirection)}";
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
        /// <param name="officialTournamentToGameTypeListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(OfficialTournamentToGameTypeListQueryPageObject officialTournamentToGameTypeListQueryPageObject)
        {
			// $"[Name] LIKE '%{officialTournamentToGameTypeListQueryPageObject.NameSearchTerm}%' AND [Value] LIKE '%{officialTournamentToGameTypeListQueryPageObject.ValueSearchTerm}%' AND [Description] LIKE '%{officialTournamentToGameTypeListQueryPageObject.DescriptionSearchTerm}%'";
            return $"";
        }

      
    }
}

