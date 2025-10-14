using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ignyte.MOTB.DataAccess.Entries;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.Tournaments;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Strategies
{
    /// <summary>
    /// Entry-based tournament loading strategy.
    ///
    /// LOGIC:
    /// - User sees ONLY tournaments where they have created an entry
    /// - Entry types: TTraditionalEntry, TFantasyEntry, TRandomPickEntry
    /// - Group membership alone is NOT sufficient
    ///
    /// REQUIRES:
    /// - User must have an active entry (any type) for the tournament
    ///
    /// USE CASE:
    /// - Strict access model for active participation tracking
    /// - Shows only tournaments user is actively playing
    /// - Useful for "My Tournaments" or "Active Tournaments" views
    ///
    /// NOTE: This approach prevents users from seeing available tournaments
    /// until they create entries, which may be too restrictive for some use cases.
    /// </summary>
    public class EntryBasedTournamentStrategy : ITournamentLoadingStrategy
    {
        private readonly ILogger<EntryBasedTournamentStrategy> _logger;

        public string StrategyName => "Entry-Based";

        public string StrategyDescription =>
            "Users see ONLY tournaments where they have created entries. " +
            "Group membership alone is not sufficient. " +
            "Requires actual participation (Traditional/Fantasy/RandomPick entry).";

        public EntryBasedTournamentStrategy(ILogger<EntryBasedTournamentStrategy> logger)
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

            // STEP 1: Batch load entries for all users
            // VEntry is a view that unions TTraditionalEntry, TFantasyEntry, and TRandomPickEntry
            const int batchSize = 20; // Process in batches to avoid query length limits
            var allEntries = new List<VEntry>();

            for (int i = 0; i < userIds.Count; i += batchSize)
            {
                var batch = userIds.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"TIdentityUserId IN ('{idList}')";

                var batchEntries = await VEntry.SelectByPredictAsync(predict);
                allEntries.AddRange(batchEntries);
            }

            if (!allEntries.Any())
            {
                // No entries found for any user - return empty strings for all
                return userIds.ToDictionary(uid => uid, uid => string.Empty);
            }

            // STEP 2: Extract unique TGroupToTournamentKeys from entries
            var groupToTournamentKeys = allEntries
                .Where(e => e.TGroupToTournamentKey.HasValue)
                .Select(e => e.TGroupToTournamentKey!.Value)
                .Distinct()
                .ToList();

            if (!groupToTournamentKeys.Any())
            {
                return userIds.ToDictionary(uid => uid, uid => string.Empty);
            }

            // STEP 3: Batch load TGroupToTournament records to get tournament keys
            var groupToTournamentRecords = new List<TGroupToTournament>();
            for (int i = 0; i < groupToTournamentKeys.Count; i += batchSize)
            {
                var batch = groupToTournamentKeys.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"[Key] IN ('{idList}')";

                var batchRecords = await TGroupToTournament.SelectByPredictAsync(predict);
                groupToTournamentRecords.AddRange(batchRecords);
            }

            // Map TGroupToTournamentKey -> TTournamentKey
            var groupToTournamentMap = groupToTournamentRecords
                .Where(g2t => g2t.Key != Guid.Empty && g2t.TTournamentKey != Guid.Empty)
                .ToDictionary(g2t => g2t.Key, g2t => g2t.TTournamentKey);

            // STEP 4: Extract unique tournament keys
            var tournamentKeys = groupToTournamentMap.Values.Distinct().ToList();

            if (!tournamentKeys.Any())
            {
                return userIds.ToDictionary(uid => uid, uid => string.Empty);
            }

            // STEP 5: Batch load tournament details
            var tournamentInfo = new Dictionary<Guid, string>(); // tournamentKey -> "Name (Year)"
            for (int i = 0; i < tournamentKeys.Count; i += batchSize)
            {
                var batch = tournamentKeys.Skip(i).Take(batchSize).ToList();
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

            // STEP 6: Map users to their tournaments based on entries
            foreach (var userId in userIds)
            {
                var tournamentSet = new HashSet<string>();

                // Find all entries for this user
                var userEntries = allEntries.Where(e => e.TIdentityUserId == userId);

                foreach (var entry in userEntries)
                {
                    if (entry.TGroupToTournamentKey.HasValue)
                    {
                        var g2tKey = entry.TGroupToTournamentKey.Value;
                        if (groupToTournamentMap.TryGetValue(g2tKey, out var tournamentKey) &&
                            tournamentInfo.TryGetValue(tournamentKey, out var tournamentName))
                        {
                            tournamentSet.Add(tournamentName);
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

            _logger.LogDebug("Loaded tournament info for {Count} users using entry-based strategy", userIds.Count);
            return result;
        }

        public Dictionary<Guid, string> GetTournamentsForUsers(List<Guid> userIds)
        {
            if (!userIds.Any())
            {
                return new Dictionary<Guid, string>();
            }

            var tournamentsByUser = new Dictionary<Guid, HashSet<string>>();

            // STEP 1: Batch load entries for all users
            // VEntry is a view that unions TTraditionalEntry, TFantasyEntry, and TRandomPickEntry
            const int batchSize = 20; // Process in batches to avoid query length limits
            var allEntries = new List<VEntry>();

            for (int i = 0; i < userIds.Count; i += batchSize)
            {
                var batch = userIds.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"TIdentityUserId IN ('{idList}')";

                var batchEntries = VEntry.SelectByPredict(predict);
                allEntries.AddRange(batchEntries);
            }

            if (!allEntries.Any())
            {
                // No entries found for any user - return empty strings for all
                return userIds.ToDictionary(uid => uid, uid => string.Empty);
            }

            // STEP 2: Extract unique TGroupToTournamentKeys from entries
            var groupToTournamentKeys = allEntries
                .Where(e => e.TGroupToTournamentKey.HasValue)
                .Select(e => e.TGroupToTournamentKey!.Value)
                .Distinct()
                .ToList();

            if (!groupToTournamentKeys.Any())
            {
                return userIds.ToDictionary(uid => uid, uid => string.Empty);
            }

            // STEP 3: Batch load TGroupToTournament records to get tournament keys
            var groupToTournamentRecords = new List<TGroupToTournament>();
            for (int i = 0; i < groupToTournamentKeys.Count; i += batchSize)
            {
                var batch = groupToTournamentKeys.Skip(i).Take(batchSize).ToList();
                string idList = string.Join("','", batch.Select(id => id.ToString()));
                string predict = $"[Key] IN ('{idList}')";

                var batchRecords = TGroupToTournament.SelectByPredict(predict);
                groupToTournamentRecords.AddRange(batchRecords);
            }

            // Map TGroupToTournamentKey -> TTournamentKey
            var groupToTournamentMap = groupToTournamentRecords
                .Where(g2t => g2t.Key != Guid.Empty && g2t.TTournamentKey != Guid.Empty)
                .ToDictionary(g2t => g2t.Key, g2t => g2t.TTournamentKey);

            // STEP 4: Extract unique tournament keys
            var tournamentKeys = groupToTournamentMap.Values.Distinct().ToList();

            if (!tournamentKeys.Any())
            {
                return userIds.ToDictionary(uid => uid, uid => string.Empty);
            }

            // STEP 5: Batch load tournament details
            var tournamentInfo = new Dictionary<Guid, string>(); // tournamentKey -> "Name (Year)"
            for (int i = 0; i < tournamentKeys.Count; i += batchSize)
            {
                var batch = tournamentKeys.Skip(i).Take(batchSize).ToList();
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

            // STEP 6: Map users to their tournaments based on entries
            foreach (var userId in userIds)
            {
                var tournamentSet = new HashSet<string>();

                // Find all entries for this user
                var userEntries = allEntries.Where(e => e.TIdentityUserId == userId);

                foreach (var entry in userEntries)
                {
                    if (entry.TGroupToTournamentKey.HasValue)
                    {
                        var g2tKey = entry.TGroupToTournamentKey.Value;
                        if (groupToTournamentMap.TryGetValue(g2tKey, out var tournamentKey) &&
                            tournamentInfo.TryGetValue(tournamentKey, out var tournamentName))
                        {
                            tournamentSet.Add(tournamentName);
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

            _logger.LogDebug("Loaded tournament info for {Count} users using entry-based strategy", userIds.Count);
            return result;
        }
    }
}
