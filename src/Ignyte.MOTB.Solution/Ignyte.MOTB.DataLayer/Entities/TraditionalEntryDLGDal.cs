using Ignyte.MOTB.DataAccess.Countries;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntry;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Messages;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Logging;
using System.Runtime.InteropServices;
using Ignyte.MOTB.DataAccess.Games;
using System.Security.Cryptography.Xml;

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
            var result = from r in dbEntries
                         select new TraditionalEntryDTO()
                         {
                             Key = r.Key,
                             TIdentityUserId = r.TIdentityUserId,
                             TBracketKey = r.TBracketKey,
                             TOfficialTournamentToGameTypeKey = r.TOfficialTournamentToGameTypeKey,
                             TGroupToTournamentKey = r.TGroupToTournamentKey,
                             Name = r.Name,
                             DateTimeEntered = r.DateTimeEntered,
                             DateTimeUpdated = r.DateTimeUpdated
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<TraditionalEntryDTO> Fetch()
        {
            var dbEntries = TTraditionalEntry.SelectAll();
            var result = from r in dbEntries
                         select new TraditionalEntryDTO()
                         {
                             Key = r.Key,
                             TIdentityUserId = r.TIdentityUserId,
                             TBracketKey = r.TBracketKey,
                             TOfficialTournamentToGameTypeKey = r.TOfficialTournamentToGameTypeKey,
                             TGroupToTournamentKey = r.TGroupToTournamentKey,
                             Name = r.Name,
                             DateTimeEntered = r.DateTimeEntered,
                             DateTimeUpdated = r.DateTimeUpdated
                         };
            return result.ToList();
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
        /// <param name="TraditionalEntry"></param>
        /// <returns></returns>
        public async Task<TraditionalEntryDTO> InsertAsync(TraditionalEntryDTO entry)
        {
            TransactionHelper.BeginTransaction();

            try
            {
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
                    DateTimeUpdated = entry.DateTimeUpdated,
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

                // Validate input data, compare if masterbracketId from dto is same as it is from tournament
                // TODOI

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
        /// <param name="TraditionalEntry"></param>
        /// <returns></returns>
        public async Task<TraditionalEntryDTO> UpdateAsync(TraditionalEntryDTO entry)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {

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
                        dbEntry.DateTimeUpdated = entry.DateTimeUpdated;
                        dbEntry.LastUpdatedBy = entry.LastUpdatedBy;
                        await dbEntry.UpdateAsync();
                    }
                }

                foreach (var game in entry.GameList)
                {
                    await _gameDal.UpdateAsync(game);
                }
                
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update Traditional Entry failed with {ex}");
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
            if (await TTraditionalEntry.ExistsAsync(new TTraditionalEntryPrimaryKey(key)))
            {
                return await TTraditionalEntry.DeleteAsync(new TTraditionalEntryPrimaryKey(key));
            }

            return await Task.FromResult(false);
        }
    }
}
