using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Ignyte.MOTB.DataAccess.Games;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class FantasyDraftedTeamDLGDal : IFantasyDraftedTeamDal
    {
        private ILogger<FantasyDraftedTeamDLGDal> _logger;

        public FantasyDraftedTeamDLGDal(ILogger<FantasyDraftedTeamDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<FantasyDraftedTeamDTO>> FetchAsync()
        {
            var dbFantasyDraftedTeam = await TFantasyDraftedTeam.SelectAllAsync();
            var result = from r in dbFantasyDraftedTeam
                         select new FantasyDraftedTeamDTO()
                         {
                             Key = r.Key,
                             FantasyEntryKey = r.TFantasyEntryKey,
                             TeamKey = r.TTeamKey,
                             CreatedBy = r.CreatedBy,
                             LastUpdatedBy = r.LastUpdatedBy
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<FantasyDraftedTeamDTO> Fetch()
        {
            var dbFantasyDraftedTeam = TFantasyDraftedTeam.SelectAll();
            var result = from r in dbFantasyDraftedTeam
                         select new FantasyDraftedTeamDTO()
                         {
                             Key = r.Key,
                             FantasyEntryKey = r.TFantasyEntryKey,
                             TeamKey = r.TTeamKey,
                             CreatedBy = r.CreatedBy,
                             LastUpdatedBy = r.LastUpdatedBy
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public FantasyDraftedTeamDTO Fetch(Guid key)
        {
            var dbFantasyDraftedTeam = TFantasyDraftedTeam.SelectOne(new TFantasyDraftedTeamPrimaryKey(key));
            if (dbFantasyDraftedTeam == null)
                throw new DataNotFoundException("Fantasy Entry");
            var result =
                new FantasyDraftedTeamDTO
                {
                    Key = dbFantasyDraftedTeam.Key,
                    FantasyEntryKey = dbFantasyDraftedTeam.TFantasyEntryKey,
                    TeamKey = dbFantasyDraftedTeam.TTeamKey,
                    CreatedBy = dbFantasyDraftedTeam.CreatedBy,
                    LastUpdatedBy = dbFantasyDraftedTeam.LastUpdatedBy
                };

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="FantasyDraftedTeam"></param>
        /// <returns></returns>
        public async Task<FantasyDraftedTeamDTO> InsertAsync(FantasyDraftedTeamDTO entry)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbFantasyDraftedTeam = new TFantasyDraftedTeam()
                {
                    TFantasyEntryKey = entry.FantasyEntryKey,
                    TTeamKey = entry.TeamKey,
                    CreatedBy = entry.CreatedBy,
                };
                await dbFantasyDraftedTeam.InsertAsync(true);

                entry.Key = dbFantasyDraftedTeam.Key;
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                throw ex;
            }

            return await Task.FromResult(entry);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="FantasyDraftedTeam"></param>
        /// <returns></returns>
        public async Task<FantasyDraftedTeamDTO> UpdateAsync(FantasyDraftedTeamDTO entry)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {

                if (await TFantasyDraftedTeam.ExistsAsync(new TFantasyDraftedTeamPrimaryKey(entry.Key)))
                {
                    var dbFantasyDraftedTeam = await TFantasyDraftedTeam.SelectOneAsync(new TFantasyDraftedTeamPrimaryKey(entry.Key));
                    if (dbFantasyDraftedTeam != null)
                    {
                        dbFantasyDraftedTeam.TFantasyEntryKey = entry.FantasyEntryKey;
                        dbFantasyDraftedTeam.TTeamKey = entry.TeamKey;
                        dbFantasyDraftedTeam.LastUpdatedBy = entry.LastUpdatedBy;
                        await dbFantasyDraftedTeam.UpdateAsync();
                    }
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update Fantasy Drafted Team failed with {ex}");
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
            if (await TFantasyDraftedTeam.ExistsAsync(new TFantasyDraftedTeamPrimaryKey(key)))
            {
                return await TFantasyDraftedTeam.DeleteAsync(new TFantasyDraftedTeamPrimaryKey(key));
            }

            return await Task.FromResult(false);
        }

        public async Task<List<FantasyDraftedTeamDTO>> FetchListAsync(Guid fantasyEntryKey)
        {
            var fantasyDraftedTeamDTOs = new List<FantasyDraftedTeamDTO>();
            TFantasyDraftedTeams fantasyDraftedTeams = await TFantasyDraftedTeam.SelectByFieldAsync("TFantasyEntryKey", fantasyEntryKey);

            foreach (TFantasyDraftedTeam fantasyDraftedTeam in fantasyDraftedTeams)
            {
                TTeam? tTeam = fantasyDraftedTeam.TTeamKey != null ?
                                await TTeam.SelectOneAsync(new TTeamPrimaryKey(fantasyDraftedTeam.TTeamKey))
                                : null;

                if (fantasyDraftedTeam != null)
                {
                    FantasyDraftedTeamDTO fantasyDraftedTeamDTO = new FantasyDraftedTeamDTO()
                    {
                        Key = fantasyDraftedTeam.Key,
                        FantasyEntryKey = fantasyDraftedTeam.TFantasyEntryKey,
                        TeamKey = fantasyDraftedTeam.TTeamKey,
                        CreatedBy = fantasyDraftedTeam.CreatedBy ?? "",
                        LastUpdatedBy = fantasyDraftedTeam.LastUpdatedBy,
                        TeamName = tTeam?.Name
                    };

                    fantasyDraftedTeamDTOs.Add(fantasyDraftedTeamDTO);
                }
                else
                {
                    throw new DataNotFoundException($"Game with key \"{fantasyDraftedTeam.Key}\" not found");
                }
            }

            return fantasyDraftedTeamDTOs;
        }
    }
}
