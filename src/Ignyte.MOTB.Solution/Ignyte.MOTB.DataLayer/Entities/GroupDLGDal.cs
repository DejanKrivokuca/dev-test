using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Groups.Models;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.Tournaments;

using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using Newtonsoft.Json;

using System.Diagnostics.CodeAnalysis;
using System.Net.WebSockets;
using System.Xml.Linq;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GroupDLGDal : IGroupDal
    {

        private ILogger<GroupDLGDal> _logger;

        public GroupDLGDal(ILogger<GroupDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<GroupDTO> Fetch()
        {
            var dbGroups = TGroup.SelectAll();
            var result = dbGroups.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<GroupDTO>> FetchAsync()
        {

            var dbGroups = await TGroup.SelectAllAsync();
            var result = dbGroups.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<GroupDTO> FetchByName(string nameFilter)
        {
            var dbGroups = TGroup.SelectByField(TGroupFields.Name, nameFilter);
            var result = dbGroups.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<GroupDTO>> FetchByNameAsync(string nameFilter)
        {
            var dbGroups = await TGroup.SelectByFieldAsync(TGroupFields.Name, nameFilter);
            var result = dbGroups.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortNameFilter"></param>
        /// <returns></returns>
        public List<GroupDTO> FetchByShortName(string shortNameFilter)
        {
            var dbGroups = TGroup.SelectByField(TGroupFields.ShortName, shortNameFilter);
            var result = dbGroups.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortNameFilter"></param>
        /// <returns></returns>
        public async Task<List<GroupDTO>> FetchByShortNameAsync(string shortNameFilter)
        {
            var dbGroups = await TGroup.SelectByFieldAsync(TGroupFields.ShortName, shortNameFilter);
            var result = dbGroups.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>stripePaymentStandard
        /// <exception cref="DataNotFoundException"></exception>
        public GroupDTO Fetch(Guid key)
        {
            var dbGroup = TGroup.SelectOne(new TGroupPrimaryKey(key));
            if (dbGroup == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "Group not found");
                throw new DataNotFoundException("Group not found");
            }

            var result =CreateDTO(dbGroup);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<GroupDTO> FetchAsync(Guid key)
        {
            var dbGroup = await TGroup.SelectOneAsync(new TGroupPrimaryKey(key));
            if (dbGroup == null)
            {
                _logger.LogError("Fetch(Guid key) failed with {ExceptionObject}", "Group not found");
                throw new DataNotFoundException("Group not found");
            }

            var result = CreateDTO(dbGroup);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public GroupListWithTotalCountModel FetchPaged(GroupListQueryPageObject groupListQueryPageObject)
        {
            if (groupListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupListQueryPageObject.Take <= 0) return new GroupListWithTotalCountModel();

                var predict = CreatePredict(groupListQueryPageObject);

                var dbGroupTotalCount =GetCountOverPredict(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = GetSortByWithDirection(groupListQueryPageObject);


                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbGroupTotalCount / (int)groupListQueryPageObject.Take);

                var pageSize = groupListQueryPageObject.Take;
                var goToPage = (groupListQueryPageObject.Take + groupListQueryPageObject.Skip) /
                               groupListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGroupDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new GroupListWithTotalCountModel()
                    { TotalCount = dbGroupTotalCount, GroupList = dbGroupDTOList };
            }

            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<GroupListWithTotalCountModel> FetchPagedAsync(GroupListQueryPageObject groupListQueryPageObject)
        {
            if (groupListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupListQueryPageObject.Take <= 0) return new GroupListWithTotalCountModel();

                var predict = CreatePredict(groupListQueryPageObject);

                var dbGroupTotalCount = await GetCountOverPredictAsync(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = GetSortByWithDirection(groupListQueryPageObject); ;

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbGroupTotalCount / (int)groupListQueryPageObject.Take);

                var pageSize = groupListQueryPageObject.Take;
                var goToPage = (groupListQueryPageObject.Take + groupListQueryPageObject.Skip) /
                               groupListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGroupDTOList =
                    await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);
                return new GroupListWithTotalCountModel()
                { TotalCount = dbGroupTotalCount, GroupList = dbGroupDTOList };
            }
            _logger.LogError("FetchPaged failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(GroupListQueryPageObject groupListQueryPageObject)
        {
            if (groupListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(groupListQueryPageObject);
                return GetCountOverPredict(predict);

            }
            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(GroupListQueryPageObject groupListQueryPageObject)
        {
            if (groupListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(groupListQueryPageObject);
                return await GetCountOverPredictAsync(predict);
            }

            _logger.LogError("FetchPagedTotalCount failed with {ExceptionObject}", $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userIdFilter"></param>
        /// <returns></returns>
        public List<GroupDTO> FetchByUserId(Guid userIdFilter)
        {
            var dbGroupsToUser = TGroupToUser.SelectAll();
            var dbGroupToTournament = TGroupToTournament.SelectAll();
            var dbTournaments = TTournament.SelectAll();
            var dbLeaderboardRecords = TLeaderboardRecord.SelectAll();
            var dbOfficialTournaments = TOfficialTournamentToGameType.SelectAll();

            // Calculate member counts per group
            var groupMemberCounts = dbGroupsToUser
                .GroupBy(gu => gu.TGroupKey)
                .Select(group => new
                {
                    TGroupKey = group.Key,
                    NumberOfMembers = group.Select(gu => gu.TIdentityUserId).Distinct().Count()
                })
                .ToDictionary(x => x.TGroupKey, x => x.NumberOfMembers);

            // Calculate tournament counts and tournament name if only one tournament
            var groupTournamentData = dbGroupToTournament
                .GroupBy(gt => gt.TGroupKey)
                .Select(group => new
                {
                    TGroupKey = group.Key,
                    NumberOfTournaments = group.Select(gt => gt.TTournamentKey).Distinct().Count(),
                    TournamentName = group.Select(gt => gt.TTournamentKey).Distinct().Count() == 1
                        ? dbTournaments.FirstOrDefault(t => t.Key == group.Select(gt => gt.TTournamentKey).FirstOrDefault())?.Name
                        : null,
                    TournamentEntryPrice = group.Select(gt => gt.EntryPrice).FirstOrDefault()
                })
                .ToDictionary(x => x.TGroupKey, x => new
                {
                    x.NumberOfTournaments,
                    x.TournamentName,
                    x.TournamentEntryPrice
                });

            // Calculate ranga (Place)
            var groupLeaderboardData = dbGroupToTournament
                .Join(dbOfficialTournaments,
                    gt => gt.TTournamentKey,
                    ot => ot.TTournamentKey,
                    (gt, ot) => new { gt.TGroupKey, ot.Key }) // ot.Key je TOfficialTournamentToGameTypeKey
                .Join(dbLeaderboardRecords,
                    temp => temp.Key,
                    lr => lr.TOfficialTournamentToGameTypeKey,
                    (temp, lr) => new { temp.TGroupKey, lr.Position })
                .GroupBy(x => x.TGroupKey)
                .Select(group => new
                {
                    TGroupKey = group.Key,
                    Place = groupTournamentData.ContainsKey(group.Key) && groupTournamentData[group.Key].NumberOfTournaments == 1
                        ? group.First().Position
                        : (int)Math.Round(group.Average(g => g.Position))
                })
                .ToDictionary(x => x.TGroupKey, x => x.Place);

            // Pre-fetch subscription status for all user's groups to avoid multiple DB calls
            var userGroupKeys = dbGroupsToUser
                .Where(gu => gu.TIdentityUserId == userIdFilter)
                .Select(gu => gu.TGroupKey)
                .Distinct()
                .ToList();

            var groupSubscriptionStatus = userGroupKeys.ToDictionary(
                gKey => gKey,
                gKey => IsSubscriptionActiveOnGroup(gKey)
            );

            // Helper to get subscription active status from pre-fetched dictionary
            bool GetSubscriptionActive(Guid groupKey) =>
                groupSubscriptionStatus.TryGetValue(groupKey, out var isActive) && isActive;

            var dbGroups = from gu in dbGroupsToUser
                join g in TGroup.SelectAll() on gu.TGroupKey equals g.Key
                where gu.TIdentityUserId == userIdFilter
                let isSubActive = GetSubscriptionActive((Guid)g.Key)
                select new GroupDTO
                {
                    Key = g.Key,
                    MessageBoardKey = g.TMessageBoardKey,
                    Name = g.Name,
                    IsPublic = g.IsPublic,
                    ShortName = g.ShortName,
                    IsOfficial = g.IsOfficial ?? false,
                    IsSystem = g.IsSystem ?? false,
                    IsSubscriptionActive = isSubActive,
                    IsSubscriptionExpired = IsSubscriptionExpiredOnGroup(g.SubscrptionTStripePlanKey, isSubActive),
                    LeaderTIdentityUserId = g.LeaderTIdentityUserId,
                    SubscriptionTStripePlanKey = g.SubscrptionTStripePlanKey,
                    NumberOfMembers = groupMemberCounts.ContainsKey((Guid)g.Key) ? groupMemberCounts[(Guid)g.Key] : 0,
                    NumberOfTournaments = groupTournamentData.ContainsKey((Guid)g.Key) ? groupTournamentData[(Guid)g.Key].NumberOfTournaments : 0,
                    TournamentName = groupTournamentData.ContainsKey((Guid)g.Key) && groupTournamentData[(Guid)g.Key].NumberOfTournaments == 1
                        ? groupTournamentData[(Guid)g.Key].TournamentName
                        : null,
                    TournamentEntryPrice = groupTournamentData.ContainsKey((Guid)g.Key) ? groupTournamentData[(Guid)g.Key].TournamentEntryPrice : 0m,
                    Place = groupLeaderboardData.ContainsKey((Guid)g.Key) ? groupLeaderboardData[(Guid)g.Key] : 0,
                    AllActiveTournamentsPaid = AllActiveTournamentsPaid(g),
                    AllActiveTournamentsPerGameTypePaid = AllActiveTournamentsPerGameTypePaid(g),
                    NumberOfActiveTournaments = GetNumberOfActiveTournaments(g),
                };

            return dbGroups.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        private int GetNumberOfActiveTournaments(TGroup group)
        {
            var groupToTournaments = TGroupToTournament.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(group.Key));

            var allActiveTournamentsForGroupCount = 0;

            foreach (var element in groupToTournaments)
            {
                var tournament = TTournament.SelectOne(element.TTournamentKey);
                if (tournament != null && (
                        (tournament.EntryStartDateTime <= DateTime.Now &&
                         tournament.EntryEndDateTime >= DateTime.Now) || !tournament.IsFinished))
                {
                    allActiveTournamentsForGroupCount++;
                }
            }

            return allActiveTournamentsForGroupCount;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        private TTournaments GetActiveTournamentsPerGroup(TGroup group)
        {
            var groupToTournaments = TGroupToTournament.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(group.Key));

            TTournaments activeTournaments = [];

            foreach (var element in groupToTournaments)
            {
                var tournament = TTournament.SelectOne(element.TTournamentKey);
                if (tournament != null && (
                        (tournament.EntryStartDateTime <= DateTime.Now &&
                         tournament.EntryEndDateTime >= DateTime.Now) || !tournament.IsFinished))
                {
                    activeTournaments.Add(tournament);
                }
            }

            return activeTournaments;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        private bool AllActiveTournamentsPaid(TGroup group)
        {
            var groupToTournaments = TGroupToTournament.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(group.Key));

            TTournaments allActiveTournamentsForGroup = [];
           
            foreach (var element in groupToTournaments)
            {
                var tournament = TTournament.SelectOne(element.TTournamentKey);
                if (tournament != null && 
                    tournament.EntryStartDateTime <= DateTime.Now &&
                    tournament.EntryEndDateTime >= DateTime.Now)
                {
                    allActiveTournamentsForGroup.Add(tournament);
                }
            }

            var paidTournamentList = TPaymentRecord.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(group.Key))
                .Where(pr => pr.TTournamentKey is not null && IsPaymentTypeOneTimeFee(pr.PaymentType))
                .Select(pr => pr.TTournamentKey).Distinct().ToList();

            var allTournamentsPaid = false;
            if (paidTournamentList is { Count: > 0 })
            {
                // 5. If all tournaments in the group are paid, we can invite new members.
                allTournamentsPaid = allActiveTournamentsForGroup
                    .All(gtt => paidTournamentList.Contains(gtt.Key));
            }
            var isSubscriptionActive = IsSubscriptionActiveOnGroup(group.Key);
            return allTournamentsPaid && !isSubscriptionActive;
        }

        /// <summary>
        /// Determines if all active tournaments for a group are paid, using pre-loaded data.
        /// </summary>
        private bool AllActiveTournamentsPaid(
            TGroupToTournaments groupGTTs,
            Dictionary<Guid?, TTournament> tournamentLookup,
            TPaymentRecords paymentRecords,
            bool isSubscriptionActive)
        {
            // Get active tournaments (within entry date range only — no !IsFinished check)
            var activeTournamentKeys = new List<Guid?>();
            foreach (var gtt in groupGTTs)
            {
                if (tournamentLookup.TryGetValue(gtt.TTournamentKey, out var tournament))
                {
                    if (tournament.EntryStartDateTime <= DateTime.Now &&
                        tournament.EntryEndDateTime >= DateTime.Now)
                    {
                        activeTournamentKeys.Add(tournament.Key);
                    }
                }
            }

            var paidTournamentKeys = paymentRecords
                .Where(pr => pr.TTournamentKey is not null && IsPaymentTypeOneTimeFee(pr.PaymentType))
                .Select(pr => pr.TTournamentKey)
                .Distinct()
                .ToHashSet();

            var allPaid = paidTournamentKeys.Count > 0 &&
                          activeTournamentKeys.All(k => paidTournamentKeys.Contains(k));

            return allPaid && !isSubscriptionActive;
        }

        /// <summary>
        /// Determines whether all active GroupToTournament entries for the given group are paid.
        /// Unlike AllActiveTournamentsPaid which checks at tournament level, this checks at
        /// (Tournament + GameType) level via TGroupToTournamentKey.
        /// </summary>
        /// <param name="group">The group entity for which the check is performed.</param>
        /// <returns>
        /// <c>true</c> if all active GroupToTournament entries are paid; otherwise, <c>false</c>.
        /// </returns>
        private bool AllActiveTournamentsPerGameTypePaid(TGroup group)
        {
            // 1. Get all GroupToTournament entries for this group
            var groupToTournaments = TGroupToTournament.SelectAllByForeignKeyTGroupKey(
                new TGroupPrimaryKey(group.Key));

            // 2. Filter to only those with ACTIVE tournaments (within entry date range)
            List<Guid> activeGroupToTournamentKeys = [];

            foreach (var gtt in groupToTournaments)
            {
                var tournament = TTournament.SelectOne(gtt.TTournamentKey);
                if (tournament != null &&
                    tournament.EntryStartDateTime <= DateTime.Now &&
                    tournament.EntryEndDateTime >= DateTime.Now)
                {
                    // Store the GTT Key (not tournament key!)
                    activeGroupToTournamentKeys.Add(gtt.Key!.Value);
                }
            }

            // 3. Get all PaymentRecords for this group where TGroupToTournamentKey is set
            var paidGroupToTournamentKeys = TPaymentRecord
                .SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(group.Key))
                .Where(pr => pr.TGroupToTournamentKey is not null &&
                             IsPaymentTypeOneTimeFee(pr.PaymentType))
                .Select(pr => pr.TGroupToTournamentKey!.Value)
                .Distinct()
                .ToList();

            // 4. Check if ALL active GTT keys are in the paid list
            // (Same pattern as AllActiveTournamentsPaid - if no paid records, return false)
            var allPaid = false;
            if (paidGroupToTournamentKeys is { Count: > 0 })
            {
                allPaid = activeGroupToTournamentKeys
                    .All(gttKey => paidGroupToTournamentKeys.Contains(gttKey));
            }

            var isSubscriptionActive = IsSubscriptionActiveOnGroup(group.Key);

            // 5. Return true only if all are paid AND group is NOT on subscription
            return allPaid && !isSubscriptionActive;
        }

        /// <summary>
        /// Determines if all active GTT entries are paid at the (Tournament+GameType) level, using pre-loaded data.
        /// </summary>
        private bool AllActiveTournamentsPerGameTypePaid(
            TGroupToTournaments groupGTTs,
            Dictionary<Guid?, TTournament> tournamentLookup,
            TPaymentRecords paymentRecords,
            bool isSubscriptionActive)
        {
            var activeGTTKeys = new List<Guid>();
            foreach (var gtt in groupGTTs)
            {
                if (tournamentLookup.TryGetValue(gtt.TTournamentKey, out var tournament))
                {
                    if (tournament.EntryStartDateTime <= DateTime.Now &&
                        tournament.EntryEndDateTime >= DateTime.Now)
                    {
                        activeGTTKeys.Add(gtt.Key!.Value);
                    }
                }
            }

            var paidGTTKeys = paymentRecords
                .Where(pr => pr.TGroupToTournamentKey is not null && IsPaymentTypeOneTimeFee(pr.PaymentType))
                .Select(pr => pr.TGroupToTournamentKey!.Value)
                .Distinct()
                .ToHashSet();

            var allPaid = paidGTTKeys.Count > 0 &&
                          activeGTTKeys.All(k => paidGTTKeys.Contains(k));

            return allPaid && !isSubscriptionActive;
        }

        /// <summary>
        /// Returns list of unpaid (active) GroupToTournament entries for the given group.
        /// Uses same logic as AllActiveTournamentsPerGameTypePaid but returns the unpaid list
        /// instead of just a boolean.
        /// </summary>
        /// <param name="groupKey">The group key (nullable for internal usage)</param>
        /// <returns>List of unpaid GTT data with TournamentKey, GameTypeKey, MaxEntriesPerPlayer, GTTKey</returns>
        public List<UnpaidGroupToTournamentDTO> FetchUnpaidListByGroupId(Guid? groupKey)
        {
            var group = TGroup.SelectOne(groupKey);
            if (group == null) return [];

            // 1. Get all GroupToTournament entries for this group
            var groupToTournaments = TGroupToTournament.SelectAllByForeignKeyTGroupKey(
                new TGroupPrimaryKey(group.Key));

            // 2. Get paid GTT keys (same logic as AllActiveTournamentsPerGameTypePaid)
            var paidGroupToTournamentKeys = TPaymentRecord
                .SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(group.Key))
                .Where(pr => pr.TGroupToTournamentKey is not null &&
                             IsPaymentTypeOneTimeFee(pr.PaymentType))
                .Select(pr => pr.TGroupToTournamentKey!.Value)
                .ToHashSet();

            // 3. Filter to active AND unpaid GTTs
            var unpaidList = new List<UnpaidGroupToTournamentDTO>();

            foreach (var gtt in groupToTournaments)
            {
                var tournament = TTournament.SelectOne(gtt.TTournamentKey);

                // Check if tournament is active (within entry date range)
                if (tournament != null &&
                    tournament.EntryStartDateTime <= DateTime.Now &&
                    tournament.EntryEndDateTime >= DateTime.Now)
                {
                    // Check if NOT paid
                    if (!paidGroupToTournamentKeys.Contains(gtt.Key!.Value))
                    {
                        unpaidList.Add(new UnpaidGroupToTournamentDTO
                        {
                            TournamentKey = gtt.TTournamentKey,
                            GameTypeKey = gtt.TGameTypeKey,
                            MaxEntriesPerPlayer = gtt.MaxEntriesPerPlayer,
                            ExistingGTTKey = gtt.Key.Value
                        });
                    }
                }
            }

            return unpaidList;
        }

        /// <summary>
        /// Returns list of unpaid (active) GroupToTournament entries for the given group.
        /// Async version that returns UnpaidGroupToTournamentDTO (optimized with 4 fields).
        /// </summary>
        /// <param name="groupId">The group key</param>
        /// <returns>List of UnpaidGroupToTournamentDTO for unpaid, active tournaments</returns>
        public async Task<List<UnpaidGroupToTournamentDTO>> FetchUnpaidListByGroupIdAsync(Guid? groupId)
        {
            var group = await TGroup.SelectOneAsync(new TGroupPrimaryKey(groupId));
            if (group == null) return [];

            // 1. Get all GroupToTournament entries for this group
            var groupToTournaments = await TGroupToTournament.SelectAllByForeignKeyTGroupKeyAsync(
                new TGroupPrimaryKey(group.Key));

            // 2. Get paid GTT keys (same logic as FetchUnpaidListByGroupId sync)
            var paidGroupToTournaments = await TPaymentRecord
                .SelectAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(group.Key));
            
            var paidGroupToTournamentKeys = paidGroupToTournaments
                .Where(pr => pr.TGroupToTournamentKey is not null &&
                             IsPaymentTypeOneTimeFee(pr.PaymentType))
                .Select(pr => pr.TGroupToTournamentKey!.Value)
                .ToHashSet();

            // 3. Filter to active AND unpaid GTTs
            var result = new List<UnpaidGroupToTournamentDTO>();

            foreach (var gtt in groupToTournaments)
            {
                var tournament = await TTournament.SelectOneAsync(gtt.TTournamentKey);

                // Check if tournament is active (within entry date range) AND not paid
                if (tournament != null &&
                    tournament.EntryStartDateTime <= DateTime.Now &&
                    tournament.EntryEndDateTime >= DateTime.Now &&
                    !paidGroupToTournamentKeys.Contains(gtt.Key!.Value))
                {
                    result.Add(new UnpaidGroupToTournamentDTO
                    {
                        TournamentKey = gtt.TTournamentKey,
                        GameTypeKey = gtt.TGameTypeKey,
                        MaxEntriesPerPlayer = gtt.MaxEntriesPerPlayer,
                        ExistingGTTKey = gtt.Key.Value
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="paymentTypeDb"></param>
        /// <returns></returns>
        private bool IsPaymentTypeOneTimeFee(string? paymentTypeDb)
        {
            return GetPaymentType(paymentTypeDb) == PaymentType.OneTimeFee;
        }

        /// <summary>
        /// Determines whether an active subscription exists for the specified group.
        /// </summary>
        /// <param name="groupId">The unique identifier of the group to check for an active subscription.</param>
        /// <returns>true if the group has an active subscription; otherwise, false.</returns>
        bool IsSubscriptionActiveOnGroup(Guid? groupId)
        {
            var returnValue = false;

            var allPaymentRecordsForGroup = TPaymentRecord.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(groupId));
            if (allPaymentRecordsForGroup != null)
            {
                returnValue = allPaymentRecordsForGroup.Any(paymentRecord =>
                    GetPaymentType(paymentRecord.PaymentType) == PaymentType.Subscription &&
                    paymentRecord.SubscriptionValidTo > DateTime.Now);
            }

            return returnValue;
        }

        /// <summary>
        /// Returns true only if group is in subscription mode AND subscription is not active.
        /// Free groups (SubscriptionTStripePlanKey == null) return false.
        /// </summary>
        /// <param name="subscriptionTStripePlanKey">The subscription plan key (null for free groups)</param>
        /// <param name="isSubscriptionActive">Whether the subscription is currently active</param>
        /// <returns>true if subscription is expired; false for free groups or active subscriptions</returns>
        private bool IsSubscriptionExpiredOnGroup(Guid? subscriptionTStripePlanKey, bool isSubscriptionActive)
        {
            if (subscriptionTStripePlanKey == null)
                return false;
            return !isSubscriptionActive;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="paymentTypeDb"></param>
        /// <returns></returns>
        private PaymentType GetPaymentType(string? paymentTypeDb)
        {
            return Enum.TryParse<PaymentType>(paymentTypeDb, out var paymentType) ? paymentType : PaymentType.Unknown;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public List<TournamentForGroupDTO> FetchTournamentsByGroupId(Guid groupId)
        {
            // Fetch all relevant data
            var groupToTournaments = TGroupToTournament.SelectAll();
            var tournaments = TTournament.SelectAll();
            var gameTypes = TGameType.SelectAll();
            var traditionalEntries = TTraditionalEntry.SelectAll();
            var fantasyEntries = TFantasyEntry.SelectAll();

            // Join data to retrieve tournaments for the specified group ID
            var result = from gtt in groupToTournaments
                join t in tournaments on gtt.TTournamentKey equals t.Key
                join gt in gameTypes on gtt.TGameTypeKey equals gt.Key
                where gtt.TGroupKey == groupId
                select new TournamentForGroupDTO
                {
                    Key = t.Key,
                    Name = t.Name,
                    MaxEntriesPerPlayer = (int)gtt.MaxEntriesPerPlayer,
                    GameType = gt.Name,
                    GameTypeKey = gt.Key ?? Guid.Empty,
                    GroupToTournamentKey = gtt.Key ?? Guid.Empty,
                    IsStarted = t.IsStarted,
                    IsFinished = t.IsFinished,
                    IsPublished = t.IsPublished,
                    TotalEntryCount =
                        // Count the number of entries in both TraditionalEntry and FantasyEntry
                        (traditionalEntries.Count(te => te.TGroupToTournamentKey == gtt.Key) +
                         fantasyEntries.Count(fe => fe.TGroupToTournamentKey == gtt.Key)),
                    // Count distinct CreatedBy users across both entries tables (Traditional + Fantasy)
                    DistinctUserCount =
                        // Combine the CreatedBy users from both tables, remove duplicates and count
                        traditionalEntries
                            .Where(te => te.TGroupToTournamentKey == gtt.Key)
                            .Select(te => te.CreatedBy)
                            .Concat(
                                fantasyEntries
                                    .Where(fe => fe.TGroupToTournamentKey == gtt.Key)
                                    .Select(fe => fe.CreatedBy)
                            )
                            .Distinct()
                            .Count()
                };

            var a = result;
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        public async Task<GroupDTO> InsertAsync(GroupDTO group)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbMessageBoard = new TMessageBoard()
                {
                    CreatedBy = group.CreatedBy,
                };
                await dbMessageBoard.InsertAsync(true);

                var dbGroup = new TGroup()
                {
                    Name = group.Name,
                    IsPublic = group.IsPublic,
                    ShortName = group.ShortName,
                    LeaderTIdentityUserId = group.LeaderTIdentityUserId, //EntityConstants.TIdentityUserId,
                    SubscrptionTStripePlanKey = group.SubscriptionTStripePlanKey,
                    TMessageBoardKey = dbMessageBoard.Key!.Value,
                    CreatedBy = group.CreatedBy,
                    IsOfficial = group.IsOfficial,
                    IsSystem = group.IsSystem
                };

                await dbGroup.InsertAsync(true);
                group.Key = dbGroup.Key;
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert Async failed for {GroupDTO} with: {ExceptionObject}", JsonConvert.SerializeObject(group), ex);
                throw;
            }

            return await Task.FromResult(group);
        }

        public async Task<Guid> InsertGroupToUserAsync(Guid groupId, Guid userId)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbGroupToUser = new TGroupToUser()
                {
                    TGroupKey = groupId,
                    TIdentityUserId = userId,
                    CreatedBy = Environment.UserName,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };


                await dbGroupToUser.InsertAsync(true);

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert Group To User Async failed for {GroupId} and {UserId} with: {ExceptionObject}", groupId, userId, ex);
                throw;
            }

            return await Task.FromResult(groupId);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        public async Task<GroupDTO> InsertPrivateGroupAsync(GroupDTO group)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbMessageBoard = new TMessageBoard()
                {
                    CreatedBy = group.CreatedBy
                };
                await dbMessageBoard.InsertAsync(true);

                var dbGroup = new TGroup()
                {
                    Name = group.Name,
                    IsPublic = group.IsPublic,
                    ShortName = group.ShortName,
                    LeaderTIdentityUserId = group.LeaderTIdentityUserId, //EntityConstants.TIdentityUserId,
                    SubscrptionTStripePlanKey = group.SubscriptionTStripePlanKey.Equals(Guid.Empty) ? null : group.SubscriptionTStripePlanKey,
                    TMessageBoardKey = dbMessageBoard.Key!.Value,
                    IsOfficial = group.IsOfficial,
                    IsSystem = group.IsSystem,
                    CreatedBy = group.CreatedBy
                };

                await dbGroup.InsertAsync(true);

                var dbGroupToUser = new TGroupToUser()
                {
                    TGroupKey = dbGroup.Key!.Value,
                    TIdentityUserId = group.LeaderTIdentityUserId,// EntityConstants.TIdentityUserId,
                    TStamp = DateTime.UtcNow,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = group.CreatedBy,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };

                await dbGroupToUser.InsertAsync(true);

                group.Key = dbGroup.Key;
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert Private Group Async failed for {GroupDTO} with: {ExceptionObject}", JsonConvert.SerializeObject(group), ex);
                throw;
            }

            return await Task.FromResult(group);
        }

        public async Task<GroupDTO> InsertPrivateGroupJoinToTournamentAsync(GroupDTO group)
        {
            TransactionHelper.BeginTransaction();
            _logger.LogInformation("groupToTournament: {GroupDTO}", JsonConvert.SerializeObject(group));

            try
            {
                var dbGroupMessageBoard = new TMessageBoard()
                {
                    CreatedBy = group.CreatedBy
                };
                await dbGroupMessageBoard.InsertAsync(true);

                var dbGroup = new TGroup()
                {
                    Name = group.Name,
                    IsPublic = group.IsPublic,
                    ShortName = group.ShortName,
                    LeaderTIdentityUserId = group.LeaderTIdentityUserId,
                    TMessageBoardKey = dbGroupMessageBoard.Key!.Value,
                    CreatedBy = group.CreatedBy,
                    IsOfficial = group.IsOfficial,
                    IsSystem = group.IsSystem
                };
                await dbGroup.InsertAsync(true);

                var dbGroupToTournamentMessageBoard = new TMessageBoard()
                {
                    CreatedBy = group.CreatedBy
                };
                await dbGroupToTournamentMessageBoard.InsertAsync(true);
                group.MessageBoardKey = dbGroupToTournamentMessageBoard.Key!.Value;

                var dbGroupToTournament = new TGroupToTournament()
                {
                    TGroupKey = dbGroup.Key!.Value,
                    TTournamentKey = group.TTournamentKey ?? Guid.Empty,
                    TGameTypeKey = group.TGameTypeKey ?? Guid.Empty,
                    TMessageBoard = dbGroupToTournamentMessageBoard.Key!.Value,
                    MaxEntriesPerPlayer = group.MaxEntriesPerPlayer,
                    IncludesPrizePool = false,
                    EntryPaymentMethod = string.Empty,
                    EntryPrice = 0,
                    TStamp = DateTime.UtcNow,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = group.CreatedBy,
                    LastUpdatedBy = null,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };
                await dbGroupToTournament.InsertAsync(true);

                // Store the GroupToTournament key for payment record tracking
                group.TGroupToTournamentKey = dbGroupToTournament.Key;

                // Insert new row into TGroupToUser table
                var dbGroupToUser = new TGroupToUser()
                {
                    TGroupKey = dbGroup.Key.Value,
                    TIdentityUserId = dbGroup.LeaderTIdentityUserId,
                    TStamp = DateTime.UtcNow,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = group.CreatedBy,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };
                await dbGroupToUser.InsertAsync(true);

                group.Key = dbGroup.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert Async failed for {GroupDTO} with: {ExceptionObject}", JsonConvert.SerializeObject(group), ex);
                throw;
            }

            return await Task.FromResult(group);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        public async Task<GroupDTO> UpdateAsync(GroupDTO group)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TGroup.ExistsAsync(new TGroupPrimaryKey(group.Key)))
                {
                    var dbGroup = await TGroup.SelectOneAsync(new TGroupPrimaryKey(group.Key));
                    if (dbGroup != null)
                    {
                        dbGroup.Name = group.Name;
                        dbGroup.IsPublic = group.IsPublic;
                        dbGroup.ShortName = group.ShortName;
                        dbGroup.LastUpdatedBy = group.LastUpdatedBy;
                        dbGroup.IsOfficial = group.IsOfficial;
                        dbGroup.IsSystem = group.IsSystem;
                        dbGroup.SubscrptionTStripePlanKey = group.SubscriptionTStripePlanKey;
                        //Group.GroupPricing = Group.GroupPricing;
                        await dbGroup.UpdateAsync();
                    }
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Update Group failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(group);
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
                if (await TGroup.ExistsAsync(new TGroupPrimaryKey(key)))
                {
                    await TGroupToUser.DeleteAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(key));
                    await TGroupToTournament.DeleteAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(key));
                    await TGroup.DeleteAsync(new TGroupPrimaryKey(key));
                }

                TransactionHelper.CommitTransaction();
                elementDeleted = true;
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete Group failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(elementDeleted);
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="groupListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(GroupListQueryPageObject groupListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(groupListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{groupListQueryPageObject.SortBy}]{GetSortDirection(groupListQueryPageObject.SortDirection)}";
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
                return TGroup.SelectAllCount();
            }
            else
            {
                return TGroup.SelectAllCountByPredict(predict);
            }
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
                return await TGroup.SelectAllCountAsync();
            }
            else
            {
                return await TGroup.SelectAllCountByPredictAsync(predict);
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
        private List<GroupDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TGroup.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return TGroup.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// Async create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private async Task<List<GroupDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TGroup.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await TGroup.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        private GroupDTO CreateDTO(TGroup element)
        {
            // Pre-load per-group data ONCE
            var groupKey = new TGroupPrimaryKey(element.Key);
            var groupGTTs = TGroupToTournament.SelectAllByForeignKeyTGroupKey(groupKey);
            var paymentRecords = TPaymentRecord.SelectAllByForeignKeyTGroupKey(groupKey);

            // Build tournament lookup for this group's GTTs (deduplicated)
            var tournamentLookup = new Dictionary<Guid?, TTournament>();
            foreach (var gtt in groupGTTs)
            {
                if (!tournamentLookup.ContainsKey(gtt.TTournamentKey))
                {
                    var t = TTournament.SelectOne(gtt.TTournamentKey);
                    if (t != null) tournamentLookup[gtt.TTournamentKey] = t;
                }
            }

            // Compute subscription status ONCE from pre-loaded payments
            var isSubscriptionActive = paymentRecords != null && paymentRecords.Any(pr =>
                GetPaymentType(pr.PaymentType) == PaymentType.Subscription &&
                pr.SubscriptionValidTo > DateTime.Now);

            var numberOfMembers = TGroupToUser.SelectAllCountByField(TGroupToUserFields.TGroupKey, element.Key!);

            var numberOfTournaments = groupGTTs.Count;

            // Compute active tournaments from pre-loaded data
            TTournaments activeTournamentsPerGroup = [];
            foreach (var gtt in groupGTTs)
            {
                if (tournamentLookup.TryGetValue(gtt.TTournamentKey, out var tournament))
                {
                    if ((tournament.EntryStartDateTime <= DateTime.Now &&
                         tournament.EntryEndDateTime >= DateTime.Now) || !tournament.IsFinished)
                    {
                        activeTournamentsPerGroup.Add(tournament);
                    }
                }
            }

            var tournamentName = string.Empty;
            var tournamentEntryPrice = 0m;

            if (activeTournamentsPerGroup.Count == 1)
            {
                tournamentName = activeTournamentsPerGroup.FirstOrDefault()?.Name;
            }

            return new GroupDTO
            {
                Key = element.Key,
                MessageBoardKey = element.TMessageBoardKey,
                Name = element.Name,
                IsPublic = element.IsPublic,
                ShortName = element.ShortName,
                IsOfficial = element.IsOfficial ?? false,
                IsSystem = element.IsSystem ?? false,
                LeaderTIdentityUserId = element.LeaderTIdentityUserId,
                SubscriptionTStripePlanKey = element.SubscrptionTStripePlanKey,
                DateCreated = element.DateCreated ?? DateTime.MinValue,
                IsSubscriptionActive = isSubscriptionActive,
                IsSubscriptionExpired = IsSubscriptionExpiredOnGroup(element.SubscrptionTStripePlanKey, isSubscriptionActive),
                NumberOfMembers = numberOfMembers,
                NumberOfTournaments = numberOfTournaments,
                TournamentName = tournamentName,
                TournamentEntryPrice = tournamentEntryPrice,
                AllActiveTournamentsPaid = AllActiveTournamentsPaid(groupGTTs, tournamentLookup, paymentRecords, isSubscriptionActive),
                AllActiveTournamentsPerGameTypePaid = AllActiveTournamentsPerGameTypePaid(groupGTTs, tournamentLookup, paymentRecords, isSubscriptionActive),
                NumberOfActiveTournaments = activeTournamentsPerGroup.Count
            };
        }

        // Helper method to map SortDirection enum to SQL direction string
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
        /// <param name="predict"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        private static string AppendCondition(string predict, string condition)
        {
            return string.IsNullOrEmpty(predict) ? $"({condition})" : $"{predict} AND ({condition})";
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(GroupListQueryPageObject groupListQueryPageObject)
        {
            var predict = "";

            if (groupListQueryPageObject.NameSearchTerm.IsNullOrEmpty() is false)
            {
                var dbWhere = $"({TGroupFields.Name} LIKE '%{groupListQueryPageObject.NameSearchTerm}%')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (groupListQueryPageObject.ShortNameSearchTerm.IsNullOrEmpty() is false)
            {
                var dbWhere = $"({TGroupFields.ShortName} LIKE '%{groupListQueryPageObject.ShortNameSearchTerm}%')";
                predict = AppendCondition(predict, dbWhere);
            }


            if (groupListQueryPageObject.ShortNameExactSearchTerm.IsNullOrEmpty() is false)
            {
                var dbWhere = $"({TGroupFields.ShortName} = '{groupListQueryPageObject.ShortNameExactSearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (groupListQueryPageObject.NameExactSearchTerm.IsNullOrEmpty() is false)
            {
                var dbWhere = $"({TGroupFields.Name} = '{groupListQueryPageObject.NameExactSearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (groupListQueryPageObject.IsPublicSearchTerm.IsNullOrEmpty() is false)
            {
                if (groupListQueryPageObject.IsPublicSearchTerm == "Public")
                {
                    var dbWhere = $"({TGroupFields.IsPublic} = 1)";
                    predict = AppendCondition(predict, dbWhere);
                }
                else if (groupListQueryPageObject.IsPublicSearchTerm == "Private")
                {
                    var dbWhere = $"({TGroupFields.IsPublic} = 0)";
                    predict = AppendCondition(predict, dbWhere);

                }
            }

            if (groupListQueryPageObject.IsOfficialSearchTerm.IsNullOrEmpty() is false)
            {
                if (groupListQueryPageObject.IsOfficialSearchTerm == GroupListQueryPageObject.OfficialFilter.Official)
                {
                    var dbWhere = $"({TGroupFields.IsOfficial} = 1)";
                    predict = AppendCondition(predict, dbWhere);
                }
                else if (groupListQueryPageObject.IsOfficialSearchTerm == GroupListQueryPageObject.OfficialFilter.NonOfficial)
                {
                    var dbWhere = $"({TGroupFields.IsOfficial} = 0)";
                    predict = AppendCondition(predict, dbWhere);
                }
            }

            if (groupListQueryPageObject.GroupIsSystemSearchTerm != null)
            {
                var dbWhere =
                    $"[{TGroupFields.IsSystem}] = '{groupListQueryPageObject.GroupIsSystemSearchTerm}'";
                predict = AppendCondition(predict, dbWhere);
            }

            if (groupListQueryPageObject.UserIdSearchTerm.HasValue)
            {
                var dbWhere = $"[{TGroupFields.Key}] IN (SELECT [{TGroupToUserFields.TGroupKey}] FROM {TGroupToUser.TableName} WHERE [{TGroupToUserFields.TIdentityUserId}] = '{groupListQueryPageObject.UserIdSearchTerm.Value}')";
                predict = AppendCondition(predict, dbWhere);
            }

            return predict;
        }
    }
}
