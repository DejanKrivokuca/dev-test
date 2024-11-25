using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.SharedModels;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Models;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.Groups;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GroupToTournamentDLGDal : IGroupToTournamentDal
    {
        /// <summary>
        /// Async insert
        /// </summary>
        /// <param name="groupToTournament"></param>
        /// <returns></returns>
        public async Task<GroupToTournamentDTO> InsertAsync(GroupToTournamentDTO groupToTournament)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbMessageBoard = new TMessageBoard()
                {
                    CreatedBy = EntityConstants.TIdentityUsername,
                    LastUpdatedBy = EntityConstants.TIdentityUsername
                };
                await dbMessageBoard.InsertAsync(true);

                var dbGroup = new TGroup()
                {
                    Name = groupToTournament.Name,
                    IsPublic = groupToTournament.IsPublic,
                    ShortName = groupToTournament.ShortName,
                    LeaderTIdentityUserId = EntityConstants.TIdentityUserId,
                    TMessageBoardKey = (Guid)dbMessageBoard.Key
                };

                await dbGroup.InsertAsync(true);
                groupToTournament.Key = dbGroup.Key;

                var dbGroupToTournament = new TGroupToTournament()
                {
                    TGroupKey = dbGroup.Key!.Value,
                    TTournamentKey = groupToTournament.TTournamentKey,
                    TGameTypeKey = groupToTournament.TGameTypeKey,
                    TMessageBoard = dbMessageBoard.Key!.Value,
                    MaxEntriesPerPlayer = 1,
                    IncludesPrizePool = false,
                    EntryPaymentMethod = string.Empty,
                    EntryPrice = 0.00m,
                    TStamp = DateTime.UtcNow,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = Environment.UserName,
                    LastUpdatedBy = null,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };

                // Insert new row into TGroupToUser table
                var dbGroupToUser = new TGroupToUser()
                {
                    TGroupKey = dbGroup.Key.Value,
                    TIdentityUserId = EntityConstants.TIdentityUserId,
                    TStamp = DateTime.UtcNow,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = Environment.UserName,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };


                await dbGroupToUser.InsertAsync(true);
                await dbGroupToTournament.InsertAsync(true);

                groupToTournament.Key = dbGroupToTournament.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                throw ex;
            }

            return await Task.FromResult(groupToTournament);
        }    
    }
}
