using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ignyte.MOTB.DataAccess.Entries;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToUsers;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataAccess.Tournaments;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Strategies
{
    /// <summary>
    /// Hybrid tournament loading strategy combining membership and entry-based approaches.
    ///
    /// LOGIC:
    /// - For NON-SYSTEM GROUPS: User membership is sufficient (shows all group tournaments)
    /// - For SYSTEM GROUP: User MUST have an entry (shows only tournaments with entries)
    ///
    /// REQUIRES:
    /// - Non-system groups: Leadership or membership in TGroup/TGroupToUser
    /// - System group: Actual entry (Traditional/Fantasy/RandomPick)
    ///
    /// USE CASE:
    /// - Balanced approach for different group types
    /// - Private groups: Members see all tournaments immediately
    /// - System group: Users see only tournaments they're actively playing
    /// - Prevents system group tournament spam while allowing group flexibility
    ///
    /// RECOMMENDED:
    /// This is the recommended default strategy as it provides the best balance
    /// between accessibility (private groups) and intentionality (system group).
    /// </summary>
    public class HybridTournamentStrategy : ITournamentLoadingStrategy
    {
        private readonly ILogger<HybridTournamentStrategy> _logger;

        public string StrategyName => "Hybrid (Recommended)";

        public string StrategyDescription =>
            "Non-system groups: Membership grants access to all tournaments. " +
            "System group: Requires actual entry (Traditional/Fantasy/RandomPick). " +
            "Balanced approach combining flexibility and intentionality.";

        public HybridTournamentStrategy(ILogger<HybridTournamentStrategy> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<Dictionary<Guid, string>> GetTournamentsForUsersAsync(List<Guid> userIds)
        {
            if (!userIds.Any())
            {
                return new Dictionary<Guid, string>();
            }

            var systemGroupKey = EntityConstants.SystemGroups.SystemGroup;
            var tournamentsByUser = new Dictionary<Guid, HashSet<string>>();
            const int batchSize = 20;

            // ===== PART 1: NON-SYSTEM GROUPS (membership-based) =====

            // STEP 1: Batch load NON-SYSTEM groups where users are leaders
            var userToLeaderGroups = new Dictionary<Guid, List<Guid>>();
            for (int i = 0; i < userIds.Count; i += batchSize)
            {
                var batch = userIds.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"LeaderTIdentityUserId IN ('{idList}') AND [Key] != '{systemGroupKey}'";

                var groups = await TGroup.SelectByPredictAsync(predict);
                foreach (var group in groups)
                {
                    var userId = group.LeaderTIdentityUserId;
                    if (userId != Guid.Empty && group.Key.HasValue && batch.Contains(userId))
                    {
                        if (!userToLeaderGroups.ContainsKey(userId))
                        {
                            userToLeaderGroups[userId] = new List<Guid>();
                        }
                        userToLeaderGroups[userId].Add(group.Key.Value);
                    }
                }
            }

            // STEP 2: Batch load NON-SYSTEM group memberships
            var userToMemberGroups = new Dictionary<Guid, List<Guid>>();
            for (int i = 0; i < userIds.Count; i += batchSize)
            {
                var batch = userIds.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"TIdentityUserId IN ('{idList}') AND TGroupKey != '{systemGroupKey}'";

                var groupToUsers = await TGroupToUser.SelectByPredictAsync(predict);
                foreach (var g2u in groupToUsers)
                {
                    var userId = g2u.TIdentityUserId;
                    if (batch.Contains(userId))
                    {
                        if (!userToMemberGroups.ContainsKey(userId))
                        {
                            userToMemberGroups[userId] = new List<Guid>();
                        }
                        userToMemberGroups[userId].Add(g2u.TGroupKey);
                    }
                }
            }

            // STEP 3: Collect all NON-SYSTEM group keys
            var nonSystemGroupKeys = userToLeaderGroups.Values.SelectMany(x => x)
                .Union(userToMemberGroups.Values.SelectMany(x => x))
                .Distinct()
                .ToList();

            // STEP 4: Load GroupToTournament for NON-SYSTEM groups
            var nonSystemGroupToTournamentKeys = new Dictionary<Guid, List<Guid>>();
            for (int i = 0; i < nonSystemGroupKeys.Count; i += batchSize)
            {
                var batch = nonSystemGroupKeys.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"TGroupKey IN ('{idList}')";

                var g2tRecords = await TGroupToTournament.SelectByPredictAsync(predict);
                foreach (var g2t in g2tRecords)
                {
                    var groupKey = g2t.TGroupKey;
                    if (batch.Contains(groupKey) && g2t.TTournamentKey != Guid.Empty)
                    {
                        if (!nonSystemGroupToTournamentKeys.ContainsKey(groupKey))
                        {
                            nonSystemGroupToTournamentKeys[groupKey] = new List<Guid>();
                        }
                        nonSystemGroupToTournamentKeys[groupKey].Add(g2t.TTournamentKey);
                    }
                }
            }

            // ===== PART 2: SYSTEM GROUP (entry-based) =====

            // STEP 5: Batch load entries for all users
            var allEntries = new List<VEntry>();
            for (int i = 0; i < userIds.Count; i += batchSize)
            {
                var batch = userIds.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"TIdentityUserId IN ('{idList}')";

                var batchEntries = await VEntry.SelectByPredictAsync(predict);
                allEntries.AddRange(batchEntries);
            }

            // STEP 6: Extract TGroupToTournamentKeys from entries (for later filtering)
            var entryGroupToTournamentKeys = allEntries
                .Where(e => e.TGroupToTournamentKey.HasValue)
                .Select(e => e.TGroupToTournamentKey!.Value)
                .Distinct()
                .ToList();

            // STEP 7: Load TGroupToTournament records and filter ONLY SYSTEM GROUP entries
            var systemGroupToTournamentRecords = new List<TGroupToTournament>();
            for (int i = 0; i < entryGroupToTournamentKeys.Count; i += batchSize)
            {
                var batch = entryGroupToTournamentKeys.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"[Key] IN ('{idList}') AND TGroupKey = '{systemGroupKey}'";

                var batchRecords = await TGroupToTournament.SelectByPredictAsync(predict);
                systemGroupToTournamentRecords.AddRange(batchRecords);
            }

            // Map TGroupToTournamentKey -> TTournamentKey (for system group only)
            var systemGroupToTournamentMap = systemGroupToTournamentRecords
                .Where(g2t => g2t.Key != Guid.Empty && g2t.TTournamentKey != Guid.Empty)
                .ToDictionary(g2t => g2t.Key, g2t => g2t.TTournamentKey);

            // ===== PART 3: COMBINE AND LOAD TOURNAMENT DETAILS =====

            // STEP 8: Collect all unique tournament keys from BOTH sources
            var allTournamentKeys = nonSystemGroupToTournamentKeys.Values.SelectMany(x => x)
                .Union(systemGroupToTournamentMap.Values)
                .Distinct()
                .ToList();

            if (!allTournamentKeys.Any())
            {
                return userIds.ToDictionary(uid => uid, uid => string.Empty);
            }

            // STEP 9: Batch load tournament details
            var tournamentInfo = new Dictionary<Guid, string>();
            for (int i = 0; i < allTournamentKeys.Count; i += batchSize)
            {
                var batch = allTournamentKeys.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"[Key] IN ('{idList}')";

                var tournaments = await TTournament.SelectByPredictAsync(predict);
                foreach (var tournament in tournaments)
                {
                    if (tournament.Key.HasValue)
                    {
                        tournamentInfo[tournament.Key.Value] = $"{tournament.Name} ({tournament.Year})";
                    }
                }
            }

            // STEP 10: Map users to their tournaments
            foreach (var userId in userIds)
            {
                var tournamentSet = new HashSet<string>();

                // From NON-SYSTEM leader groups
                if (userToLeaderGroups.TryGetValue(userId, out var leaderGroupKeys))
                {
                    foreach (var groupKey in leaderGroupKeys)
                    {
                        if (nonSystemGroupToTournamentKeys.TryGetValue(groupKey, out var tournamentKeys))
                        {
                            foreach (var tKey in tournamentKeys)
                            {
                                if (tournamentInfo.TryGetValue(tKey, out var tName))
                                {
                                    tournamentSet.Add(tName);
                                }
                            }
                        }
                    }
                }

                // From NON-SYSTEM member groups
                if (userToMemberGroups.TryGetValue(userId, out var memberGroupKeys))
                {
                    foreach (var groupKey in memberGroupKeys)
                    {
                        if (nonSystemGroupToTournamentKeys.TryGetValue(groupKey, out var tournamentKeys))
                        {
                            foreach (var tKey in tournamentKeys)
                            {
                                if (tournamentInfo.TryGetValue(tKey, out var tName))
                                {
                                    tournamentSet.Add(tName);
                                }
                            }
                        }
                    }
                }

                // From SYSTEM GROUP entries (entry-based, not membership-based)
                var userSystemEntries = allEntries.Where(e => e.TIdentityUserId == userId);
                foreach (var entry in userSystemEntries)
                {
                    if (entry.TGroupToTournamentKey.HasValue)
                    {
                        var g2tKey = entry.TGroupToTournamentKey.Value;
                        if (systemGroupToTournamentMap.TryGetValue(g2tKey, out var tournamentKey) &&
                            tournamentInfo.TryGetValue(tournamentKey, out var tournamentName))
                        {
                            tournamentSet.Add(tournamentName);
                        }
                    }
                }

                tournamentsByUser[userId] = tournamentSet;
            }

            // STEP 11: Format results
            var result = new Dictionary<Guid, string>();
            foreach (var userId in userIds)
            {
                if (tournamentsByUser.TryGetValue(userId, out var tournaments) && tournaments.Any())
                {
                    result[userId] = string.Join(", ", tournaments.OrderBy(t => t));
                }
                else
                {
                    result[userId] = string.Empty;
                }
            }

            _logger.LogDebug("Loaded tournament info for {Count} users using hybrid strategy", userIds.Count);
            return result;
        }

        public Dictionary<Guid, string> GetTournamentsForUsers(List<Guid> userIds)
        {
            if (!userIds.Any())
            {
                return new Dictionary<Guid, string>();
            }

            var systemGroupKey = EntityConstants.SystemGroups.SystemGroup;
            var tournamentsByUser = new Dictionary<Guid, HashSet<string>>();
            const int batchSize = 20;

            // ===== PART 1: NON-SYSTEM GROUPS (membership-based) =====

            // STEP 1: Batch load NON-SYSTEM groups where users are leaders
            var userToLeaderGroups = new Dictionary<Guid, List<Guid>>();
            for (int i = 0; i < userIds.Count; i += batchSize)
            {
                var batch = userIds.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"LeaderTIdentityUserId IN ('{idList}') AND [Key] != '{systemGroupKey}'";

                var groups = TGroup.SelectByPredict(predict);
                foreach (var group in groups)
                {
                    var userId = group.LeaderTIdentityUserId;
                    if (userId != Guid.Empty && group.Key.HasValue && batch.Contains(userId))
                    {
                        if (!userToLeaderGroups.ContainsKey(userId))
                        {
                            userToLeaderGroups[userId] = new List<Guid>();
                        }
                        userToLeaderGroups[userId].Add(group.Key.Value);
                    }
                }
            }

            // STEP 2: Batch load NON-SYSTEM group memberships
            var userToMemberGroups = new Dictionary<Guid, List<Guid>>();
            for (int i = 0; i < userIds.Count; i += batchSize)
            {
                var batch = userIds.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"TIdentityUserId IN ('{idList}') AND TGroupKey != '{systemGroupKey}'";

                var groupToUsers = TGroupToUser.SelectByPredict(predict);
                foreach (var g2u in groupToUsers)
                {
                    var userId = g2u.TIdentityUserId;
                    if (batch.Contains(userId))
                    {
                        if (!userToMemberGroups.ContainsKey(userId))
                        {
                            userToMemberGroups[userId] = new List<Guid>();
                        }
                        userToMemberGroups[userId].Add(g2u.TGroupKey);
                    }
                }
            }

            // STEP 3: Collect all NON-SYSTEM group keys
            var nonSystemGroupKeys = userToLeaderGroups.Values.SelectMany(x => x)
                .Union(userToMemberGroups.Values.SelectMany(x => x))
                .Distinct()
                .ToList();

            // STEP 4: Load GroupToTournament for NON-SYSTEM groups
            var nonSystemGroupToTournamentKeys = new Dictionary<Guid, List<Guid>>();
            for (int i = 0; i < nonSystemGroupKeys.Count; i += batchSize)
            {
                var batch = nonSystemGroupKeys.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"TGroupKey IN ('{idList}')";

                var g2tRecords = TGroupToTournament.SelectByPredict(predict);
                foreach (var g2t in g2tRecords)
                {
                    var groupKey = g2t.TGroupKey;
                    if (batch.Contains(groupKey) && g2t.TTournamentKey != Guid.Empty)
                    {
                        if (!nonSystemGroupToTournamentKeys.ContainsKey(groupKey))
                        {
                            nonSystemGroupToTournamentKeys[groupKey] = new List<Guid>();
                        }
                        nonSystemGroupToTournamentKeys[groupKey].Add(g2t.TTournamentKey);
                    }
                }
            }

            // ===== PART 2: SYSTEM GROUP (entry-based) =====

            // STEP 5: Batch load entries for all users
            var allEntries = new List<VEntry>();
            for (int i = 0; i < userIds.Count; i += batchSize)
            {
                var batch = userIds.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"TIdentityUserId IN ('{idList}')";

                var batchEntries = VEntry.SelectByPredict(predict);
                allEntries.AddRange(batchEntries);
            }

            // STEP 6: Extract TGroupToTournamentKeys from entries (for later filtering)
            var entryGroupToTournamentKeys = allEntries
                .Where(e => e.TGroupToTournamentKey.HasValue)
                .Select(e => e.TGroupToTournamentKey!.Value)
                .Distinct()
                .ToList();

            // STEP 7: Load TGroupToTournament records and filter ONLY SYSTEM GROUP entries
            var systemGroupToTournamentRecords = new List<TGroupToTournament>();
            for (int i = 0; i < entryGroupToTournamentKeys.Count; i += batchSize)
            {
                var batch = entryGroupToTournamentKeys.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"[Key] IN ('{idList}') AND TGroupKey = '{systemGroupKey}'";

                var batchRecords = TGroupToTournament.SelectByPredict(predict);
                systemGroupToTournamentRecords.AddRange(batchRecords);
            }

            // Map TGroupToTournamentKey -> TTournamentKey (for system group only)
            var systemGroupToTournamentMap = systemGroupToTournamentRecords
                .Where(g2t => g2t.Key != Guid.Empty && g2t.TTournamentKey != Guid.Empty)
                .ToDictionary(g2t => g2t.Key, g2t => g2t.TTournamentKey);

            // ===== PART 3: COMBINE AND LOAD TOURNAMENT DETAILS =====

            // STEP 8: Collect all unique tournament keys from BOTH sources
            var allTournamentKeys = nonSystemGroupToTournamentKeys.Values.SelectMany(x => x)
                .Union(systemGroupToTournamentMap.Values)
                .Distinct()
                .ToList();

            if (!allTournamentKeys.Any())
            {
                return userIds.ToDictionary(uid => uid, uid => string.Empty);
            }

            // STEP 9: Batch load tournament details
            var tournamentInfo = new Dictionary<Guid, string>();
            for (int i = 0; i < allTournamentKeys.Count; i += batchSize)
            {
                var batch = allTournamentKeys.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"[Key] IN ('{idList}')";

                var tournaments = TTournament.SelectByPredict(predict);
                foreach (var tournament in tournaments)
                {
                    if (tournament.Key.HasValue)
                    {
                        tournamentInfo[tournament.Key.Value] = $"{tournament.Name} ({tournament.Year})";
                    }
                }
            }

            // STEP 10: Map users to their tournaments
            foreach (var userId in userIds)
            {
                var tournamentSet = new HashSet<string>();

                // From NON-SYSTEM leader groups
                if (userToLeaderGroups.TryGetValue(userId, out var leaderGroupKeys))
                {
                    foreach (var groupKey in leaderGroupKeys)
                    {
                        if (nonSystemGroupToTournamentKeys.TryGetValue(groupKey, out var tournamentKeys))
                        {
                            foreach (var tKey in tournamentKeys)
                            {
                                if (tournamentInfo.TryGetValue(tKey, out var tName))
                                {
                                    tournamentSet.Add(tName);
                                }
                            }
                        }
                    }
                }

                // From NON-SYSTEM member groups
                if (userToMemberGroups.TryGetValue(userId, out var memberGroupKeys))
                {
                    foreach (var groupKey in memberGroupKeys)
                    {
                        if (nonSystemGroupToTournamentKeys.TryGetValue(groupKey, out var tournamentKeys))
                        {
                            foreach (var tKey in tournamentKeys)
                            {
                                if (tournamentInfo.TryGetValue(tKey, out var tName))
                                {
                                    tournamentSet.Add(tName);
                                }
                            }
                        }
                    }
                }

                // From SYSTEM GROUP entries (entry-based, not membership-based)
                var userSystemEntries = allEntries.Where(e => e.TIdentityUserId == userId);
                foreach (var entry in userSystemEntries)
                {
                    if (entry.TGroupToTournamentKey.HasValue)
                    {
                        var g2tKey = entry.TGroupToTournamentKey.Value;
                        if (systemGroupToTournamentMap.TryGetValue(g2tKey, out var tournamentKey) &&
                            tournamentInfo.TryGetValue(tournamentKey, out var tournamentName))
                        {
                            tournamentSet.Add(tournamentName);
                        }
                    }
                }

                tournamentsByUser[userId] = tournamentSet;
            }

            // STEP 11: Format results
            var result = new Dictionary<Guid, string>();
            foreach (var userId in userIds)
            {
                if (tournamentsByUser.TryGetValue(userId, out var tournaments) && tournaments.Any())
                {
                    result[userId] = string.Join(", ", tournaments.OrderBy(t => t));
                }
                else
                {
                    result[userId] = string.Empty;
                }
            }

            _logger.LogDebug("Loaded tournament info for {Count} users using hybrid strategy", userIds.Count);
            return result;
        }
    }
}
