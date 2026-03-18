using Ignyte.MOTB.DataAccess;
using System.Data.Odbc;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;
using System.Security.Cryptography.X509Certificates;
using System;
using System.Diagnostics;
using Ignyte.MOTB.DataAccess.Groups.Models;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.Groups;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Ignyte.MOTB.DataAccess.Tournaments;
using System.Diagnostics.Metrics;
using Ignyte.MOTB.DataAccess.GroupToUsers;
using Newtonsoft.Json;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GroupToUserDLGDal : IGroupToUserDal
    {

        private ILogger<GroupToUserDLGDal> _logger;

        public GroupToUserDLGDal(ILogger<GroupToUserDLGDal> logger)
        {
            _logger = logger;
        }

        public List<GroupToUserDTO> Fetch()
        {
            throw new NotImplementedException();
        }

        public List<GroupToUserDTO> Fetch(string nameFilter)
        {
            throw new NotImplementedException();
        }

        public Task<List<GroupToUserDTO>> FetchAsync(string nameFilter)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<GroupToUserDTO> FetchByUserId(Guid userId)
        {
            var dbGroupsToUser = TGroupToUser.SelectAll();
            var groupUsers = dbGroupsToUser.Where(x => x.TIdentityUserId == userId).Select(a => new GroupToUserDTO()
            {
                Key = a.Key,
                TGroupKey = a.TGroupKey,
                TIdentityUserId = a.TIdentityUserId
            });

            return groupUsers.ToList();
        }

        /// <summary>
        /// Checks if the group's subscription is expired.
        /// Returns true only if group is in subscription mode AND subscription is not active.
        /// Free groups return false.
        /// </summary>
        private bool IsGroupSubscriptionExpired(Guid groupKey)
        {
            var dbGroup = TGroup.SelectOne(new TGroupPrimaryKey(groupKey));
            if (dbGroup?.SubscrptionTStripePlanKey == null) return false;

            var records = TPaymentRecord.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(dbGroup.Key));
            return !(records?.Any(pr => pr.PaymentType == "Subscription" && pr.SubscriptionValidTo > DateTime.Now) ?? false);
        }

        /// <summary>
        /// Checks if the group is a system group.
        /// </summary>
        /// <param name="groupKey"></param>
        /// <returns></returns>
        private bool IsSystemGroup(Guid groupKey)
        {
            var dbGroup = TGroup.SelectOne(new TGroupPrimaryKey(groupKey));
            return dbGroup != null && (dbGroup.IsSystem ?? false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="groupToUser"></param>
        /// <returns></returns>
        /// <summary>
        /// Gets pre-delete information for a member removal confirmation dialog.
        /// Counts all entries, leaderboard records, and invites that will be deleted.
        /// </summary>
        public async Task<GroupMemberRemovalInfoDTO> GetMemberRemovalInfoAsync(Guid groupKey, Guid userId)
        {
            var info = new GroupMemberRemovalInfoDTO();

            var groupToTournaments = await TGroupToTournament.SelectAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(groupKey));

            foreach (var gtt in groupToTournaments)
            {
                var gttKey = gtt.Key ?? Guid.Empty;

                // Count Traditional entries
                var tradEntries = TTraditionalEntry.SelectByPredict($"[TIdentityUserId]='{userId}' AND [TGroupToTournamentKey]='{gttKey}'");
                info.TraditionalEntryCount += tradEntries.Count();

                foreach (var entry in tradEntries)
                {
                    var lrs = TLeaderboardRecord.SelectAllByForeignKeyTTraditionalEntryKey(entry.Key);
                    info.LeaderboardRecordCount += lrs.Count();
                }

                // Count Fantasy entries
                var fantasyEntries = TFantasyEntry.SelectByPredict($"[TIdentityUserId]='{userId}' AND [TGroupToTournamentKey]='{gttKey}'");
                info.FantasyEntryCount += fantasyEntries.Count();

                foreach (var entry in fantasyEntries)
                {
                    var lrs = TLeaderboardRecord.SelectAllByForeignKeyTFantasyEntryKey(entry.Key);
                    info.LeaderboardRecordCount += lrs.Count();
                }

                // Count RandomPick entries
                var rpEntries = TRandomPickEntry.SelectByPredict($"[TIdentityUserId]='{userId}' AND [TGroupToTournamentKey]='{gttKey}'");
                info.RandomPickEntryCount += rpEntries.Count();

                foreach (var entry in rpEntries)
                {
                    var lrs = TLeaderboardRecord.SelectAllByForeignKeyTRandomPickEntryKey(entry.Key);
                    info.LeaderboardRecordCount += lrs.Count();
                }
            }

            // Count invites for this user in this group
            var dbUser = await TIdentityUser.SelectOneAsync(new TIdentityUserPrimaryKey(userId));
            if (dbUser != null)
            {
                var invites = await TGroupUserInvite.SelectAllAsync(builder => builder
                    .Where(TGroupUserInviteFields.Email, Operator.Equal, dbUser.Email)
                    .And(TGroupUserInviteFields.TGroupKey, Operator.Equal, groupKey));
                info.InviteCount = invites.Count();
            }

            return info;
        }

        /// <summary>
        /// Deletes a member from a group with full cascade delete of all related data.
        /// FK-safe delete order: LeaderboardRecordPerRound → LeaderboardRecord → FantasyDraftedTeam →
        /// TGame → Entry → TBracket → GroupUserInvite → GroupToUser.
        /// After deletion, recalculates leaderboard for affected tournaments.
        /// </summary>
        public async Task<bool> DeleteMemberFromGroupAsync(Guid groupKey, Guid userId)
        {
            // Validate: cannot remove the group leader
            var dbGroup = TGroup.SelectOne(new TGroupPrimaryKey(groupKey));
            if (dbGroup == null)
                throw new InvalidOperationException("Group not found.");
            if (dbGroup.LeaderTIdentityUserId == userId)
                throw new InvalidOperationException("The group leader cannot be removed.");

            TransactionHelper.BeginTransaction();
            try
            {
                var masterBracketKeys = new HashSet<Guid>();
                var groupToTournaments = await TGroupToTournament.SelectAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(groupKey));

                foreach (var gtt in groupToTournaments)
                {
                    var gttKey = gtt.Key ?? Guid.Empty;

                    // Collect master bracket key for leaderboard recalculation
                    var tournament = await TTournament.SelectOneAsync(new TTournamentPrimaryKey(gtt.TTournamentKey));
                    if (tournament != null)
                        masterBracketKeys.Add(tournament.MasterTBracketKey);

                    // --- Traditional entries ---
                    // Note: SelectByPredict (sync) disposes its DatabaseHelper after returning.
                    // Instance DeleteAsync() would fail with NullReferenceException on CurrentConnection.
                    // Use static delete methods instead — they create a fresh DatabaseHelper that picks up the transaction.
                    var tradEntries = TTraditionalEntry.SelectByPredict($"[TIdentityUserId]='{userId}' AND [TGroupToTournamentKey]='{gttKey}'");
                    foreach (var entry in tradEntries)
                    {
                        var entryKey = entry.Key;
                        var bracketKey = entry.TBracketKey;

                        // Delete leaderboard records (per-round first, then record)
                        var lrs = TLeaderboardRecord.SelectAllByForeignKeyTTraditionalEntryKey(entryKey);
                        foreach (var lr in lrs)
                        {
                            await TLeaderboardRecordPerRound.DeleteAllByForeignKeyTLeaderboardRecordKeyAsync(lr.Key);
                            await TLeaderboardRecord.DeleteAsync(lr.Key);
                        }

                        // Delete games under the entry's bracket
                        await TGame.DeleteAllByForeignKeyTBracketKeyAsync(new TBracketPrimaryKey(bracketKey));

                        // Delete the entry (static method — creates fresh DH with transaction)
                        await TTraditionalEntry.DeleteAsync(new TTraditionalEntryPrimaryKey(entryKey));

                        // Delete the entry's bracket (now safe after entry + games removed)
                        await TBracket.DeleteAsync(new TBracketPrimaryKey(bracketKey));
                    }

                    // --- Fantasy entries ---
                    var fantasyEntries = TFantasyEntry.SelectByPredict($"[TIdentityUserId]='{userId}' AND [TGroupToTournamentKey]='{gttKey}'");
                    foreach (var entry in fantasyEntries)
                    {
                        var entryKey = entry.Key;

                        // Delete leaderboard records (per-round first, then record)
                        var lrs = TLeaderboardRecord.SelectAllByForeignKeyTFantasyEntryKey(entryKey);
                        foreach (var lr in lrs)
                        {
                            await TLeaderboardRecordPerRound.DeleteAllByForeignKeyTLeaderboardRecordKeyAsync(lr.Key);
                            await TLeaderboardRecord.DeleteAsync(lr.Key);
                        }

                        // Delete drafted teams
                        await TFantasyDraftedTeam.DeleteAllByForeignKeyTFantasyEntryKeyAsync(new TFantasyEntryPrimaryKey(entryKey));

                        // Delete the entry (static method)
                        await TFantasyEntry.DeleteAsync(new TFantasyEntryPrimaryKey(entryKey));
                    }

                    // --- RandomPick entries ---
                    var rpEntries = TRandomPickEntry.SelectByPredict($"[TIdentityUserId]='{userId}' AND [TGroupToTournamentKey]='{gttKey}'");
                    foreach (var entry in rpEntries)
                    {
                        var entryKey = entry.Key;

                        // Delete leaderboard records (per-round first, then record)
                        var lrs = TLeaderboardRecord.SelectAllByForeignKeyTRandomPickEntryKey(entryKey);
                        foreach (var lr in lrs)
                        {
                            await TLeaderboardRecordPerRound.DeleteAllByForeignKeyTLeaderboardRecordKeyAsync(lr.Key);
                            await TLeaderboardRecord.DeleteAsync(lr.Key);
                        }

                        // Delete the entry (static method)
                        await TRandomPickEntry.DeleteAsync(new TRandomPickEntryPrimaryKey(entryKey));
                    }
                }

                // Delete invites for this user in this group
                var dbUser = await TIdentityUser.SelectOneAsync(new TIdentityUserPrimaryKey(userId));
                if (dbUser != null)
                {
                    var invites = await TGroupUserInvite.SelectAllAsync(builder => builder
                        .Where(TGroupUserInviteFields.Email, Operator.Equal, dbUser.Email)
                        .And(TGroupUserInviteFields.TGroupKey, Operator.Equal, groupKey));
                    foreach (var invite in invites)
                    {
                        await TGroupUserInvite.DeleteAsync(new TGroupUserInvitePrimaryKey(invite.Key));
                    }
                }

                // Delete the membership record
                await TGroupToUser.DeleteOneByUQ_TGroupToUser_TGroupKeyTUserKeyAsync(groupKey, userId);

                // Recalculate leaderboard for all affected tournaments
                foreach (var masterBracketKey in masterBracketKeys)
                {
                    await TBracket.RecalculatePoints(masterBracketKey);
                }

                TransactionHelper.CommitTransaction();
                return true;
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("DeleteMemberFromGroupAsync failed for GroupKey={GroupKey}, UserId={UserId}: {Exception}", groupKey, userId, ex);
                throw;
            }
        }

        public async Task<GroupToUserDTO> InsertAsync(GroupToUserDTO groupToUser)
        {
            // Check subscription expiration before allowing member add
            if (IsGroupSubscriptionExpired(groupToUser.TGroupKey))
            {
                throw new InvalidOperationException("Cannot add members: group subscription has expired.");
            }

            // No members can be added to System group
            if (IsSystemGroup(groupToUser.TGroupKey))
            {
                throw new InvalidOperationException("Cannot add members to System group.");
            }

            TransactionHelper.BeginTransaction();

            try
            {
                var dbIdentityUser =
                    await TIdentityUser.SelectOneAsync(new TIdentityUserPrimaryKey(groupToUser.TIdentityUserId));

                if (dbIdentityUser != null)
                {
                    // MOTB-12691: Filter by both Email AND TGroupKey to only mark the specific group's invite as accepted
                    var dbGroupUserInvitations =
                        await TGroupUserInvite.SelectAllAsync(builder => builder
                            .Where(TGroupUserInviteFields.Email, Operator.Equal, dbIdentityUser.Email)
                            .And(TGroupUserInviteFields.TGroupKey, Operator.Equal, groupToUser.TGroupKey));

                    if (dbGroupUserInvitations.Any())
                    {
                        var dateAccepted = DateTime.Now;
                        foreach (var dbGroupUserInvitation in dbGroupUserInvitations)
                        {
                            dbGroupUserInvitation.DateAccepted = dateAccepted;
                            dbGroupUserInvitation.IsAccepted = true;
                            dbGroupUserInvitation.TStamp = dateAccepted;
                            dbGroupUserInvitation.LastUpdatedBy = dbIdentityUser.Username;
                            await dbGroupUserInvitation.UpdateAsync();
                        }
                    }
                }

                var dbGroupToUser = new TGroupToUser()
                {
                    TGroupKey = groupToUser.TGroupKey,
                    TIdentityUserId = groupToUser.TIdentityUserId,
                    CreatedBy = groupToUser.CreatedBy,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };


                await dbGroupToUser.InsertAsync(true);
                groupToUser.Key = dbGroupToUser.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert Async failed for {GroupToUserDTO} with: {ExceptionObject}", JsonConvert.SerializeObject(groupToUser), ex);
                throw;
            }

            return await Task.FromResult(groupToUser);
        }
    }
}
