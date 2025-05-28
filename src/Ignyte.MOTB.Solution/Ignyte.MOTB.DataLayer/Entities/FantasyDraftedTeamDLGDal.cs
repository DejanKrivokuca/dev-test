using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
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
            var result = dbFantasyDraftedTeam.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<FantasyDraftedTeamDTO> Fetch()
        {
            var dbFantasyDraftedTeam = TFantasyDraftedTeam.SelectAll();
            var result = dbFantasyDraftedTeam.Select(r => CreateDTO(r));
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
                throw new DataNotFoundException("Fantasy Drafted Team");
            var result =CreateDTO(dbFantasyDraftedTeam);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fantasyEntryKey"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<List<FantasyDraftedTeamDTO>> FetchListAsync(Guid fantasyEntryKey)
        {
            var fantasyDraftedTeamDTOs = new List<FantasyDraftedTeamDTO>();
            TFantasyDraftedTeams dbFantasyDraftedTeams = await TFantasyDraftedTeam.SelectByFieldAsync("TFantasyEntryKey", fantasyEntryKey);

            foreach (TFantasyDraftedTeam dbFantasyDraftedTeam in dbFantasyDraftedTeams)
            {
                if (dbFantasyDraftedTeam != null)
                {
                    FantasyDraftedTeamDTO fantasyDraftedTeamDTO = CreateDTO(dbFantasyDraftedTeam);
                    fantasyDraftedTeamDTOs.Add(fantasyDraftedTeamDTO);
                }
                else
                {
                    throw new DataNotFoundException($"Game with key {dbFantasyDraftedTeam?.Key} not found");
                }
            }

            return fantasyDraftedTeamDTOs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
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
                throw;
            }

            return await Task.FromResult(entry);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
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
            var elementDeleted = false;

            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TFantasyDraftedTeam.ExistsAsync(new TFantasyDraftedTeamPrimaryKey(key)))
                {
                    return await TFantasyDraftedTeam.DeleteAsync(new TFantasyDraftedTeamPrimaryKey(key));
                }

                TransactionHelper.CommitTransaction();
                elementDeleted = true;
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete Fantasy Drafted Team failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(elementDeleted);
        }

        /// <summary>
        /// Creates a FantasyEntryDTO from a TFantasyEntry entity.
        /// </summary>
        /// <param name="entry">The TFantasyEntry entity.</param>
        /// <returns>A new FantasyEntryDTO instance.</returns>
        private static FantasyDraftedTeamDTO CreateDTO(TFantasyDraftedTeam entry)
        {
            TTeam? tTeam = entry.TTeamKey != null ?
                TTeam.SelectOne(new TTeamPrimaryKey(entry.TTeamKey))
                : null;
            return new FantasyDraftedTeamDTO
            {
                Key = entry.Key,
                FantasyEntryKey = entry.TFantasyEntryKey,
                TeamKey = entry.TTeamKey,
                CreatedBy = entry.CreatedBy,
                LastUpdatedBy = entry.LastUpdatedBy,
                TeamName = tTeam?.Name ?? string.Empty,
            };
        }


    }
}
