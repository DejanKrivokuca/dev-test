using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToUsers;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataAccess.Tournaments;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Strategies
{
    /// <summary>
    /// Membership-based tournament loading strategy.
    ///
    /// LOGIC:
    /// - User sees tournaments from groups where they are a LEADER
    /// - User sees tournaments from groups where they are a MEMBER
    /// - System Group is included (all users see system group tournaments)
    ///
    /// DOES NOT REQUIRE:
    /// - User to have created entries for tournaments
    ///
    /// USE CASE:
    /// - Simple access model where group membership grants tournament visibility
    /// - Users can browse available tournaments without participating
    ///
    /// NOTE: This was the original implementation before entry-based filtering was added.
    /// </summary>
    public class MembershipBasedTournamentStrategy : ITournamentLoadingStrategy
    {
        private readonly ILogger<MembershipBasedTournamentStrategy> _logger;

        public string StrategyName => "Membership-Based";

        public string StrategyDescription =>
            "Users see tournaments from groups where they are leaders or members. " +
            "System Group tournaments are visible to all users. " +
            "No entry requirement.";

        public MembershipBasedTournamentStrategy(ILogger<MembershipBasedTournamentStrategy> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<Dictionary<Guid, string>> GetTournamentsForUsersAsync(List<Guid> userIds)
        {
            if (!userIds.Any())
            {
                return new Dictionary<Guid, string>();
            }

            var tournamentsByUser = new Dictionary<Guid, HashSet<string>>();

            // STEP 1: Batch load groups where users are leaders
            var userToLeaderGroups = new Dictionary<Guid, List<Guid>>(); // userId -> List<groupKey>
            foreach (var userId in userIds)
            {
                var groups = await TGroup.SelectByFieldAsync("LeaderTIdentityUserId", userId);
                if (groups.Any())
                {
                    userToLeaderGroups[userId] = groups
                        .Where(g => g.Key.HasValue)
                        .Select(g => g.Key.Value)
                        .ToList();
                }
            }

            // STEP 2: Batch load group memberships for users
            var userToMemberGroups = new Dictionary<Guid, List<Guid>>(); // userId -> List<groupKey>
            foreach (var userId in userIds)
            {
                var g2u = await TGroupToUser.SelectByFieldAsync("TIdentityUserId", userId);
                if (g2u.Any())
                {
                    userToMemberGroups[userId] = g2u.Select(m => m.TGroupKey).ToList();
                }
            }

            // STEP 3: Collect all unique group keys
            var allGroupKeys = userToLeaderGroups.Values.SelectMany(x => x)
                .Union(userToMemberGroups.Values.SelectMany(x => x))
                .Distinct()
                .ToList();

            // STEP 3.5: ALWAYS include System Group so all users can see tournaments
            // System Group is automatically connected to all tournaments at creation time
            // This allows users to play without needing to join any groups
            var systemGroupKey = EntityConstants.SystemGroups.SystemGroup;
            if (!allGroupKeys.Contains(systemGroupKey))
            {
                allGroupKeys.Add(systemGroupKey);
            }

            // STEP 4: Load GroupToTournament for all groups
            var groupToTournamentKeys = new Dictionary<Guid, List<Guid>>(); // groupKey -> List<tournamentKey>
            foreach (var groupKey in allGroupKeys)
            {
                var g2t = await TGroupToTournament.SelectByFieldAsync("TGroupKey", groupKey);
                if (g2t.Any())
                {
                    groupToTournamentKeys[groupKey] = g2t.Select(x => x.TTournamentKey).ToList();
                }
            }

            // STEP 5: Load all unique tournaments
            var allTournamentKeys = groupToTournamentKeys.Values
                .SelectMany(x => x)
                .Distinct()
                .ToList();

            var tournamentInfo = new Dictionary<Guid, string>(); // tournamentKey -> "Name (Year)"
            foreach (var tKey in allTournamentKeys)
            {
                var tournament = await TTournament.SelectOneAsync(new TTournamentPrimaryKey(tKey));
                if (tournament != null)
                {
                    tournamentInfo[tKey] = $"{tournament.Name} ({tournament.Year})";
                }
            }

            // STEP 6: Map users to tournaments
            foreach (var userId in userIds)
            {
                var tournamentSet = new HashSet<string>();

                // From leader groups
                if (userToLeaderGroups.TryGetValue(userId, out var leaderGroupKeys))
                {
                    foreach (var groupKey in leaderGroupKeys)
                    {
                        if (groupToTournamentKeys.TryGetValue(groupKey, out var tournamentKeys))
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

                // From member groups
                if (userToMemberGroups.TryGetValue(userId, out var memberGroupKeys))
                {
                    foreach (var groupKey in memberGroupKeys)
                    {
                        if (groupToTournamentKeys.TryGetValue(groupKey, out var tournamentKeys))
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

                // From System Group (available to ALL users)
                if (groupToTournamentKeys.TryGetValue(systemGroupKey, out var systemTournamentKeys))
                {
                    foreach (var tKey in systemTournamentKeys)
                    {
                        if (tournamentInfo.TryGetValue(tKey, out var tName))
                        {
                            tournamentSet.Add(tName);
                        }
                    }
                }

                tournamentsByUser[userId] = tournamentSet;
            }

            // STEP 7: Format results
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

            _logger.LogDebug("Loaded tournament info for {Count} users using membership-based strategy", userIds.Count);
            return result;
        }

        public Dictionary<Guid, string> GetTournamentsForUsers(List<Guid> userIds)
        {
            if (!userIds.Any())
            {
                return new Dictionary<Guid, string>();
            }

            var tournamentsByUser = new Dictionary<Guid, HashSet<string>>();

            // STEP 1: Batch load groups where users are leaders
            var userToLeaderGroups = new Dictionary<Guid, List<Guid>>(); // userId -> List<groupKey>
            foreach (var userId in userIds)
            {
                var groups = TGroup.SelectByField("LeaderTIdentityUserId", userId);
                if (groups.Any())
                {
                    userToLeaderGroups[userId] = groups
                        .Where(g => g.Key.HasValue)
                        .Select(g => g.Key.Value)
                        .ToList();
                }
            }

            // STEP 2: Batch load group memberships for users
            var userToMemberGroups = new Dictionary<Guid, List<Guid>>(); // userId -> List<groupKey>
            foreach (var userId in userIds)
            {
                var g2u = TGroupToUser.SelectByField("TIdentityUserId", userId);
                if (g2u.Any())
                {
                    userToMemberGroups[userId] = g2u.Select(m => m.TGroupKey).ToList();
                }
            }

            // STEP 3: Collect all unique group keys
            var allGroupKeys = userToLeaderGroups.Values.SelectMany(x => x)
                .Union(userToMemberGroups.Values.SelectMany(x => x))
                .Distinct()
                .ToList();

            // STEP 3.5: ALWAYS include System Group so all users can see tournaments
            // System Group is automatically connected to all tournaments at creation time
            // This allows users to play without needing to join any groups
            var systemGroupKey = EntityConstants.SystemGroups.SystemGroup;
            if (!allGroupKeys.Contains(systemGroupKey))
            {
                allGroupKeys.Add(systemGroupKey);
            }

            // STEP 4: Load GroupToTournament for all groups
            var groupToTournamentKeys = new Dictionary<Guid, List<Guid>>(); // groupKey -> List<tournamentKey>
            foreach (var groupKey in allGroupKeys)
            {
                var g2t = TGroupToTournament.SelectByField("TGroupKey", groupKey);
                if (g2t.Any())
                {
                    groupToTournamentKeys[groupKey] = g2t.Select(x => x.TTournamentKey).ToList();
                }
            }

            // STEP 5: Load all unique tournaments
            var allTournamentKeys = groupToTournamentKeys.Values
                .SelectMany(x => x)
                .Distinct()
                .ToList();

            var tournamentInfo = new Dictionary<Guid, string>(); // tournamentKey -> "Name (Year)"
            foreach (var tKey in allTournamentKeys)
            {
                var tournament = TTournament.SelectOne(new TTournamentPrimaryKey(tKey));
                if (tournament != null)
                {
                    tournamentInfo[tKey] = $"{tournament.Name} ({tournament.Year})";
                }
            }

            // STEP 6: Map users to tournaments
            foreach (var userId in userIds)
            {
                var tournamentSet = new HashSet<string>();

                // From leader groups
                if (userToLeaderGroups.TryGetValue(userId, out var leaderGroupKeys))
                {
                    foreach (var groupKey in leaderGroupKeys)
                    {
                        if (groupToTournamentKeys.TryGetValue(groupKey, out var tournamentKeys))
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

                // From member groups
                if (userToMemberGroups.TryGetValue(userId, out var memberGroupKeys))
                {
                    foreach (var groupKey in memberGroupKeys)
                    {
                        if (groupToTournamentKeys.TryGetValue(groupKey, out var tournamentKeys))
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

                // From System Group (available to ALL users)
                if (groupToTournamentKeys.TryGetValue(systemGroupKey, out var systemTournamentKeys))
                {
                    foreach (var tKey in systemTournamentKeys)
                    {
                        if (tournamentInfo.TryGetValue(tKey, out var tName))
                        {
                            tournamentSet.Add(tName);
                        }
                    }
                }

                tournamentsByUser[userId] = tournamentSet;
            }

            // STEP 7: Format results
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

            _logger.LogDebug("Loaded tournament info for {Count} users using membership-based strategy", userIds.Count);
            return result;
        }
    }
}
