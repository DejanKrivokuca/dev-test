using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Models;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataLayer.Other;

using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using Newtonsoft.Json;

using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataLayer.Extensions;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GroupToTournamentDLGDal : IGroupToTournamentDal
    {
        private ILogger<GroupToTournamentDLGDal> _logger;

        public GroupToTournamentDLGDal(ILogger<GroupToTournamentDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<GroupToTournamentDTO> Fetch()
        {
            // Fetch all required tables synchronously
            var dbGroupToTournaments = TGroupToTournament.SelectAll();
            var dbGroups = TGroup.SelectAll();
            var dbTournaments = TTournament.SelectAll();
            var dbGameTypes = TGameType.SelectAll();

            // Join GroupToTournament with Group, Tournament, and GameType tables
            var result = from gtt in dbGroupToTournaments
                         join g in dbGroups on gtt.TGroupKey equals g.Key
                         join t in dbTournaments on gtt.TTournamentKey equals t.Key
                         join gt in dbGameTypes on gtt.TGameTypeKey equals gt.Key
                         select new GroupToTournamentDTO()
                         {
                             Key = gtt.Key,
                             TGroupKey = gtt.TGroupKey,
                             TTournamentKey = gtt.TTournamentKey,
                             TGameTypeKey = gtt.TGameTypeKey,
                             TMessageBoard = gtt.TMessageBoard,
                             MaxEntriesPerPlayer = (int)gtt.MaxEntriesPerPlayer,
                             IncludesPrizePool = (bool)gtt.IncludesPrizePool,
                             EntryPaymentMethod = gtt.EntryPaymentMethod,
                             EntryPrice = gtt.EntryPrice,
                             TStamp = (DateTime)gtt.TStamp,
                             DateCreated = (DateTime)gtt.DateCreated,
                             CreatedBy = gtt.CreatedBy,
                             LastUpdatedBy = gtt.LastUpdatedBy,
                             Source = gtt.Source,
                             Name = g.Name,
                             TournamentName = t.Name,
                             TournamentDateTimeStart = t.DateTimeStart,
                             GameTypeName = gt.Name,
                             LeaderTIdentityUserId = g.LeaderTIdentityUserId,
                             IsPublic = g.IsPublic ?? false,
                             IsSystem = g.IsSystem ?? false,
                             IsTournamentStarted = t.IsStarted,
                             IsEntryInputActive = t.IsEntryCRUDAllowed,
                             EntryDateTimeStart = t.EntryStartDateTime ?? DateTime.MaxValue,
                             EntryDateTimeEnd = t.EntryEndDateTime ?? DateTime.MaxValue
                         };

            return result.ToList();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<GroupToTournamentDTO>> FetchAsync(string nameFilter)
        {
            // Fetch the groups that match the name filter
            var dbGroups = await TGroup.SelectByFieldAsync("Name", nameFilter);
            var groupKeys = dbGroups.Select(g => g.Key).ToList();

            // Fetch the GroupToTournament records based on the TGroupKey values
            var dbGroupToTournaments = await TGroupToTournament.SelectByFieldAsync("TGroupKey", groupKeys);

            // Fetch all tournaments and game types
            var dbTournaments = await TTournament.SelectAllAsync();
            var dbGameTypes = await TGameType.SelectAllAsync();

            // Join GroupToTournament records with groups, tournaments, and game types
            var result = from gtt in dbGroupToTournaments
                         join g in dbGroups on gtt.TGroupKey equals g.Key
                         join t in dbTournaments on gtt.TTournamentKey equals t.Key
                         join gt in dbGameTypes on gtt.TGameTypeKey equals gt.Key
                         select new GroupToTournamentDTO
                         {
                             Key = gtt.Key,
                             TGroupKey = gtt.TGroupKey,
                             TTournamentKey = gtt.TTournamentKey,
                             TGameTypeKey = gtt.TGameTypeKey,
                             TMessageBoard = gtt.TMessageBoard,
                             MaxEntriesPerPlayer = (int)gtt.MaxEntriesPerPlayer,
                             IncludesPrizePool = (bool)gtt.IncludesPrizePool,
                             EntryPaymentMethod = gtt.EntryPaymentMethod,
                             EntryPrice = gtt.EntryPrice,
                             TStamp = (DateTime)gtt.TStamp,
                             DateCreated = (DateTime)gtt.DateCreated,
                             CreatedBy = gtt.CreatedBy,
                             LastUpdatedBy = gtt.LastUpdatedBy,
                             Source = gtt.Source,
                             Name = g.Name,
                             TournamentName = t.Name,
                             TournamentDateTimeStart = t.DateTimeStart,
                             GameTypeName = gt.Name,
                             LeaderTIdentityUserId = g.LeaderTIdentityUserId,
                             IsPublic = g.IsPublic ?? false,
                             IsSystem = g.IsSystem ?? false,
                             IsTournamentStarted = t.IsStarted,
                             IsEntryInputActive = t.IsEntryCRUDAllowed,
                             EntryDateTimeStart = t.EntryStartDateTime ?? DateTime.MaxValue,
                             EntryDateTimeEnd = t.EntryEndDateTime ?? DateTime.MaxValue
                         };

            return result.ToList();
        }


        /// <summary>
        /// Async insert
        /// </summary>
        /// <param name="groupToTournament"></param>
        /// <returns></returns>
        public async Task<GroupToTournamentDTO> InsertAsync(GroupToTournamentDTO groupToTournament)
        {
            TransactionHelper.BeginTransaction();
            _logger.LogInformation("groupToTournament: {GroupToTournamentDTO}", JsonConvert.SerializeObject(groupToTournament));

            try
            {
                var dbGroupMessageBoard = new TMessageBoard()
                {
                    CreatedBy = groupToTournament.CreatedBy
                };
                await dbGroupMessageBoard.InsertAsync(true);

                var dbGroup = new TGroup()
                {
                    Name = groupToTournament.Name,
                    IsPublic = groupToTournament.IsPublic,
                    IsSystem = groupToTournament.IsSystem,
                    ShortName = groupToTournament.ShortName,
                    LeaderTIdentityUserId = groupToTournament.GroupLeaderId,
                    TMessageBoardKey = dbGroupMessageBoard.Key!.Value,
                    CreatedBy = groupToTournament.CreatedBy,
                    IsOfficial = groupToTournament.IsOfficial
                };
                await dbGroup.InsertAsync(true);

                var dbGroupToTournamentMessageBoard = new TMessageBoard()
                {
                    CreatedBy = groupToTournament.CreatedBy
                };
                await dbGroupToTournamentMessageBoard.InsertAsync(true);
                groupToTournament.TMessageBoard = dbGroupToTournamentMessageBoard.Key!.Value;

                var dbGroupToTournament = new TGroupToTournament()
                {
                    TGroupKey = dbGroup.Key!.Value,
                    TTournamentKey = groupToTournament.TTournamentKey,
                    TGameTypeKey = groupToTournament.TGameTypeKey,
                    TMessageBoard = dbGroupToTournamentMessageBoard.Key!.Value,
                    MaxEntriesPerPlayer = groupToTournament.MaxEntriesPerPlayer,
                    IncludesPrizePool = groupToTournament.IncludesPrizePool,
                    EntryPaymentMethod = groupToTournament.EntryPaymentMethod,
                    EntryPrice = groupToTournament.EntryPrice,
                    TStamp = DateTime.UtcNow,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = groupToTournament.CreatedBy,
                    LastUpdatedBy = null,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };
                await dbGroupToTournament.InsertAsync(true);

                // Insert new row into TGroupToUser table
                var dbGroupToUser = new TGroupToUser()
                {
                    TGroupKey = dbGroup.Key.Value,
                    TIdentityUserId = dbGroup.LeaderTIdentityUserId,
                    TStamp = DateTime.UtcNow,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = groupToTournament.CreatedBy,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };
                await dbGroupToUser.InsertAsync(true);

                groupToTournament.Key = dbGroupToTournament.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert Async failed for {GroupToTournamentDTO} with: {ExceptionObject}", JsonConvert.SerializeObject(groupToTournament), ex);
                throw;
            }

            return await Task.FromResult(groupToTournament);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupToTournament"></param>
        /// <returns></returns>
        public async Task<GroupToTournamentDTO> UpdateAsync(GroupToTournamentDTO groupToTournament)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TGroupToTournament.ExistsAsync(new TGroupToTournamentPrimaryKey(groupToTournament.Key)))
                {
                    var dbGroupToTournament = await TGroupToTournament.SelectOneAsync(new TGroupToTournamentPrimaryKey(groupToTournament.Key));
                    if (dbGroupToTournament != null)
                    {
                        dbGroupToTournament.MaxEntriesPerPlayer = groupToTournament.MaxEntriesPerPlayer;
                        dbGroupToTournament.IncludesPrizePool = groupToTournament.IncludesPrizePool;
                        dbGroupToTournament.EntryPaymentMethod = groupToTournament.EntryPaymentMethod;
                        dbGroupToTournament.EntryPrice = groupToTournament.EntryPrice;
                        dbGroupToTournament.LastUpdatedBy = groupToTournament.LastUpdatedBy;

                        await dbGroupToTournament.UpdateAsync();
                    }
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Update Group To Tournament failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(groupToTournament);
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
        /// Async insert
        /// </summary>
        /// <param name="groupToTournament"></param>
        /// <returns></returns>
        public async Task<GroupToTournamentDTO> InsertGroupToTournamentAsync(GroupToTournamentDTO groupToTournament)
        {
            // Check subscription expiration before allowing join
            if (IsGroupSubscriptionExpired(groupToTournament.TGroupKey))
            {
                throw new InvalidOperationException("Cannot join tournament: group subscription has expired.");
            }

            TransactionHelper.BeginTransaction();

            try
            {
                var dbMessageBoard = new TMessageBoard()
                {
                    CreatedBy = groupToTournament.CreatedBy
                };
                await dbMessageBoard.InsertAsync(true);
                groupToTournament.TMessageBoard = dbMessageBoard.Key!.Value;

                var dbGroupToTournament = new TGroupToTournament()
                {
                    TGroupKey = groupToTournament.TGroupKey,
                    TTournamentKey = groupToTournament.TTournamentKey,
                    TGameTypeKey = groupToTournament.TGameTypeKey,
                    TMessageBoard = dbMessageBoard.Key!.Value,
                    MaxEntriesPerPlayer = groupToTournament.MaxEntriesPerPlayer,
                    IncludesPrizePool = groupToTournament.IncludesPrizePool,
                    EntryPaymentMethod = groupToTournament.EntryPaymentMethod,
                    EntryPrice = groupToTournament.EntryPrice,
                    TStamp = DateTime.UtcNow,
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = groupToTournament.CreatedBy,
                    LastUpdatedBy = null,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };

                await dbGroupToTournament.InsertAsync(true);

                groupToTournament.Key = dbGroupToTournament.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert Async failed for {GroupToTournamentDTO} with: {ExceptionObject}", JsonConvert.SerializeObject(groupToTournament), ex);
                throw;
            }

            return await Task.FromResult(groupToTournament);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<GroupToTournamentDTO> Fetch(string nameFilter)
        {
            // Fetch groups based on name filter
            var dbGroups = TGroup.SelectByField("Name", nameFilter);
            var groupKeys = dbGroups.Select(g => g.Key).ToList();

            // Fetch GroupToTournament records based on TGroupKey
            var dbGroupToTournaments = TGroupToTournament.SelectByField("TGroupKey", groupKeys);

            // Fetch all tournaments and game types
            var dbTournaments = TTournament.SelectAll();
            var dbGameTypes = TGameType.SelectAll(); // Assuming this fetches all game types

            // Join GroupToTournament with Group, Tournament, and GameType tables
            var result = from gtt in dbGroupToTournaments
                         join g in dbGroups on gtt.TGroupKey equals g.Key
                         join t in dbTournaments on gtt.TTournamentKey equals t.Key
                         join gt in dbGameTypes on gtt.TGameTypeKey equals gt.Key
                         select new GroupToTournamentDTO
                         {
                             Key = gtt.Key,
                             TGroupKey = gtt.TGroupKey,
                             TTournamentKey = gtt.TTournamentKey,
                             TGameTypeKey = gtt.TGameTypeKey,
                             TMessageBoard = gtt.TMessageBoard,
                             MaxEntriesPerPlayer = (int)gtt.MaxEntriesPerPlayer,
                             IncludesPrizePool = (bool)gtt.IncludesPrizePool,
                             EntryPaymentMethod = gtt.EntryPaymentMethod,
                             EntryPrice = gtt.EntryPrice,
                             TStamp = (DateTime)gtt.TStamp,
                             DateCreated = (DateTime)gtt.DateCreated,
                             CreatedBy = gtt.CreatedBy,
                             LastUpdatedBy = gtt.LastUpdatedBy,
                             Source = gtt.Source,
                             Name = g.Name,
                             TournamentName = t.Name,
                             TournamentDateTimeStart = t.DateTimeStart,
                             GameTypeName = gt.Name,
                             LeaderTIdentityUserId = g.LeaderTIdentityUserId,
                             IsPublic = g.IsPublic ?? false,
                             IsSystem = g.IsSystem ?? false,
                             IsTournamentStarted = t.IsStarted,
                             IsEntryInputActive = t.IsEntryCRUDAllowed,
                             EntryDateTimeStart = t.EntryStartDateTime ?? DateTime.MaxValue,
                             EntryDateTimeEnd = t.EntryEndDateTime ?? DateTime.MaxValue
                         };

            return result.ToList();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="GroupToTournamentListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<GroupToTournamentListWithTotalCountModel> FetchPagedPublic(GroupToTournamentListQueryPageObject GroupToTournamentListQueryPageObject)
        {
            if (GroupToTournamentListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (GroupToTournamentListQueryPageObject.Take <= 0) return new GroupToTournamentListWithTotalCountModel();

                var predict = CreatePredict(GroupToTournamentListQueryPageObject);

                // Get total count of GroupToTournament records based on the prediction filter
                //var dbGroupToTournamentTotalCount =
                //    TGroupToTournament.SelectAllCountByPredict(predict);
                var dbGroupToTournamentTotalCount = 0;

                if (predict.IsNullOrEmpty())
                {
                    dbGroupToTournamentTotalCount = await TGroupToTournament.SelectAllCountAsync();
                }
                else
                {
                    dbGroupToTournamentTotalCount = await TGroupToTournament.SelectAllCountByPredictAsync(predict);
                }

                // Handle sorting logic
                var sortByWithDirection = "";
                if (!string.IsNullOrEmpty(GroupToTournamentListQueryPageObject.SortBy))
                {
                    sortByWithDirection = $"[{GroupToTournamentListQueryPageObject.SortBy}]";
                    switch (GroupToTournamentListQueryPageObject.SortDirection)
                    {
                        case SortDirection.Descending:
                            sortByWithDirection += " DESC";
                            break;
                        case SortDirection.Ascending:
                            sortByWithDirection += " ASC";
                            break;
                        case SortDirection.Auto:
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbGroupToTournamentTotalCount / (int)GroupToTournamentListQueryPageObject.Take);

                var pageSize = GroupToTournamentListQueryPageObject.Take;
                var goToPage = (GroupToTournamentListQueryPageObject.Take + GroupToTournamentListQueryPageObject.Skip) /
                               GroupToTournamentListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var allGroups = TGroup.SelectAll();

                var allTournaments = TTournament.SelectAll();

                var allGameTypes = TGameType.SelectAll();

                var dbGroupToTournamentList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);


                var fantasyEntries = TFantasyEntry.SelectAll();
                var traditionalEntries = TTraditionalEntry.SelectAll();

                var dbGroupToTournamentDTOList = dbGroupToTournamentList
                    .Join(allGroups,
                        groupToTournament => groupToTournament.TGroupKey,
                        group => group.Key,
                        (groupToTournament, group) => new { groupToTournament, group })
                    .Join(allTournaments,
                        temp => temp.groupToTournament.TTournamentKey,
                        tournament => tournament.Key,
                        (temp, tournament) => new { temp.groupToTournament, temp.group, tournament })
                    .Join(allGameTypes,
                        temp => temp.groupToTournament.TGameTypeKey,
                        gameType => gameType.Key,
                        (temp, gameType) => new { temp.groupToTournament, temp.group, temp.tournament, gameType })
                    .Select(temp => new
                    {
                        GroupToTournament = temp.groupToTournament,
                        Group = temp.group,
                        Tournament = temp.tournament,
                        GameTypeName = temp.gameType.Name,
                        LeaderTIdentityUserId = temp.group.LeaderTIdentityUserId,
                        IsPublic = temp.group.IsPublic,
                        IsSystem = temp.group.IsPublic,
                    })
                    .GroupBy(x => new { x.GroupToTournament.TGroupKey, x.GroupToTournament.TTournamentKey })
                    .Select(group =>
                    {
                        var combinedGameTypeNames = string.Join(", ", group.Select(g => g.GameTypeName).Distinct());

                        var uniqueCreatedBy = group
                            .SelectMany(g => fantasyEntries.Where(e => e.TGroupToTournamentKey == g.GroupToTournament.Key).Select(e => e.CreatedBy))
                            .Union(group.SelectMany(g => traditionalEntries.Where(e => e.TGroupToTournamentKey == g.GroupToTournament.Key).Select(e => e.CreatedBy)))
                            .Distinct()
                            .Count();

                        var officialTournamentPrizePool = TOfficialTournamentToGameType
                            .SelectOneByUQ_TOfficialTournamentToGameType_TTournamentKeyTGameTypeKey(
                                group.First().GroupToTournament.TGameTypeKey, group.Key.TTournamentKey);

                        return new GroupToTournamentDTO
                        {
                            Key = group.First().GroupToTournament.Key,
                            TGroupKey = group.Key.TGroupKey,
                            TTournamentKey = group.Key.TTournamentKey,
                            TGameTypeKey = group.First().GroupToTournament.TGameTypeKey,
                            TMessageBoard = group.First().GroupToTournament.TMessageBoard,
                            MaxEntriesPerPlayer = (int)group.First().GroupToTournament.MaxEntriesPerPlayer,
                            IncludesPrizePool = (bool)group.First().GroupToTournament.IncludesPrizePool,
                            EntryPaymentMethod = group.First().GroupToTournament.EntryPaymentMethod,
                            EntryPrice = group.First().GroupToTournament.EntryPrice,
                            TStamp = (DateTime)group.First().GroupToTournament.TStamp,
                            DateCreated = (DateTime)group.First().GroupToTournament.DateCreated,
                            CreatedBy = group.First().GroupToTournament.CreatedBy,
                            LastUpdatedBy = group.First().GroupToTournament.LastUpdatedBy,
                            Source = group.First().GroupToTournament.Source,
                            Name = group.First().Group.Name,
                            TournamentName = group.First().Tournament.Name,
                            TournamentDateTimeStart = group.First().Tournament.DateTimeStart,
                            GameTypeName = combinedGameTypeNames,
                            Players = uniqueCreatedBy,
                            LeaderTIdentityUserId = group.First().Group.LeaderTIdentityUserId,
                            IsPublic = group.First().Group.IsPublic ?? false,
                            IsSystem = group.First().Group.IsSystem ?? false,
                            IsTournamentStarted = group.First().Tournament.IsStarted,
                            IsEntryInputActive = group.First().Tournament.IsEntryCRUDAllowed,
                            EntryDateTimeStart = group.First().Tournament.EntryStartDateTime ?? DateTime.MaxValue,
                            EntryDateTimeEnd = group.First().Tournament.EntryEndDateTime ?? DateTime.MaxValue,
                            OfficialTournamentPrizePool = officialTournamentPrizePool?.Prizepool ?? 0.00m
                        };
                    })
                    .ToList();

                return new GroupToTournamentListWithTotalCountModel
                {
                    TotalCount = dbGroupToTournamentTotalCount,
                    GroupToTournamentList = dbGroupToTournamentDTOList
                };
            }

            _logger.LogError("Invalid pagination parameters.Take: {Take}, Skip: {Skip}", GroupToTournamentListQueryPageObject.Take, GroupToTournamentListQueryPageObject.Skip);

            throw new Exception($"Invalid pagination parameters. Take: {GroupToTournamentListQueryPageObject.Take}, Skip: {GroupToTournamentListQueryPageObject.Skip}");
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="GroupToTournamentListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<GroupToTournamentListWithTotalCountModel> FetchPaged(GroupToTournamentListQueryPageObject GroupToTournamentListQueryPageObject)
        {
            if (GroupToTournamentListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (GroupToTournamentListQueryPageObject.Take <= 0) return new GroupToTournamentListWithTotalCountModel();

                var predict = CreatePredict(GroupToTournamentListQueryPageObject);

                // Get total count of GroupToTournament records based on the prediction filter
                //var dbGroupToTournamentTotalCount =
                //    TGroupToTournament.SelectAllCountByPredict(predict);
                var dbGroupToTournamentTotalCount = 0;

                if (predict.IsNullOrEmpty())
                {
                    dbGroupToTournamentTotalCount = await TGroupToTournament.SelectAllCountAsync();
                }
                else
                {
                    dbGroupToTournamentTotalCount = await TGroupToTournament.SelectAllCountByPredictAsync(predict);
                }

                // Handle sorting logic
                var sortByWithDirection = "";
                if (!string.IsNullOrEmpty(GroupToTournamentListQueryPageObject.SortBy))
                {
                    sortByWithDirection = $"[{GroupToTournamentListQueryPageObject.SortBy}]";
                    switch (GroupToTournamentListQueryPageObject.SortDirection)
                    {
                        case SortDirection.Descending:
                            sortByWithDirection += " DESC";
                            break;
                        case SortDirection.Ascending:
                            sortByWithDirection += " ASC";
                            break;
                        case SortDirection.Auto:
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbGroupToTournamentTotalCount / (int)GroupToTournamentListQueryPageObject.Take);

                var pageSize = GroupToTournamentListQueryPageObject.Take;
                var goToPage = (GroupToTournamentListQueryPageObject.Take + GroupToTournamentListQueryPageObject.Skip) /
                               GroupToTournamentListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                // STEP 1 Get Group to Tournament page
                var dbGroupToTournamentList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                var dbGroupToTournamentDTOList = dbGroupToTournamentList.Select(gt =>
                    new GroupToTournamentDTO
                    {
                        Key = gt.Key,
                        TGroupKey = gt.TGroupKey,
                        TTournamentKey = gt.TTournamentKey,
                        TGameTypeKey = gt.TGameTypeKey,
                        TMessageBoard = gt.TMessageBoard,
                        MaxEntriesPerPlayer = gt.MaxEntriesPerPlayer ?? 0,
                        IncludesPrizePool = gt.IncludesPrizePool ?? false,
                        EntryPaymentMethod = gt.EntryPaymentMethod,
                        EntryPrice = gt.EntryPrice,
                        TStamp = gt.TStamp ?? DateTime.MinValue,
                        DateCreated = gt.DateCreated ?? DateTime.MinValue,
                        CreatedBy = gt.CreatedBy,
                        LastUpdatedBy = gt.LastUpdatedBy,
                        Source = gt.Source,
                        Name = string.Empty,
                        TournamentDateTimeStart = DateTime.Now,
                        GameTypeName = string.Empty,
                        Players = 0,
                        IsTournamentStarted = false,
                    }).ToList();



                // STEP 2 Fill group to tournament page with reference tables data
                // Group name
                var allGroupsFromPage = TGroup.SelectAll(queryBuilderFunc: builder =>
                {
                    ILogicalOperatorStage conditionStage;
                    if (dbGroupToTournamentDTOList.Count > 0)
                    {
                        conditionStage = builder.Where(TGroupFields.Key, Operator.Equal, dbGroupToTournamentDTOList[0].TGroupKey);
                        for (int i = 1; i < dbGroupToTournamentDTOList.Count; i++)
                        {
                            conditionStage = conditionStage.Or(TGroupFields.Key, Operator.Equal, dbGroupToTournamentDTOList[i].TGroupKey);
                        }
                    }
                    builder.OrderBy(TGroupFields.DateCreated, Direction.Asc);
                    return builder;
                });

                foreach (var item in dbGroupToTournamentDTOList)
                {
                    item.Name = allGroupsFromPage.FirstOrDefault(g => g.Key == item.TGroupKey).Name;
                }

                // Tournament name
                var allTournamentsFromPage = TTournament.SelectAll(queryBuilderFunc: builder =>
                {
                    ILogicalOperatorStage conditionStage;
                    if (dbGroupToTournamentDTOList.Count > 0)
                    {
                        conditionStage = builder.Where(TTournamentFields.Key, Operator.Equal, dbGroupToTournamentDTOList[0].TTournamentKey);
                        for (int i = 1; i < dbGroupToTournamentDTOList.Count; i++)
                        {
                            conditionStage = conditionStage.Or(TTournamentFields.Key, Operator.Equal, dbGroupToTournamentDTOList[i].TTournamentKey);
                        }
                    }
                    builder.OrderBy(TTournamentFields.DateCreated, Direction.Asc);
                    return builder;
                });
                foreach (var item in dbGroupToTournamentDTOList)
                {
                    var dbOfficialTournamentToGameTypes = TOfficialTournamentToGameType.SelectByField("TTournamentKey", item.TTournamentKey);

                    var officialTournamentPrizePool = TOfficialTournamentToGameType
                        .SelectOneByUQ_TOfficialTournamentToGameType_TTournamentKeyTGameTypeKey(
                            item.TGameTypeKey, item.TTournamentKey);

                    var tournament = allTournamentsFromPage.FirstOrDefault(t => t.Key == item.TTournamentKey);
                    item.TournamentName = tournament?.Name ?? string.Empty;
                    item.TournamentDateTimeStart = tournament?.DateTimeStart ?? DateTime.MaxValue;
                    item.IsTournamentStarted = tournament?.IsStarted ?? false;
                    item.IsEntryInputActive = tournament?.IsEntryCRUDAllowed ?? false;
                    item.EntryDateTimeStart = tournament?.EntryStartDateTime ?? DateTime.MaxValue;
                    item.EntryDateTimeEnd = tournament?.EntryEndDateTime ?? DateTime.MaxValue;
                    item.OfficialTournamentPrizePool = officialTournamentPrizePool?.Prizepool ?? 0.00m;
                }

                // Game type name
                var allGameTypes = TGameType.SelectAll();
                foreach (var item in dbGroupToTournamentDTOList)
                {
                    item.GameTypeName = allGameTypes.FirstOrDefault(gt => gt.Key == item.TGameTypeKey).Name;
                }

                // Playes count
                foreach (var item in dbGroupToTournamentDTOList)
                {
                    var entriesPredict = CreatePredictForEntries(item.Key ?? Guid.Empty);
                    item.Players = VEntry.SelectAllCountByPredict(entriesPredict);
                }

                return new GroupToTournamentListWithTotalCountModel
                {
                    TotalCount = dbGroupToTournamentTotalCount,
                    GroupToTournamentList = dbGroupToTournamentDTOList
                };
            }

            _logger.LogError("Invalid pagination parameters.Take: {Take}, Skip: {Skip}", GroupToTournamentListQueryPageObject.Take, GroupToTournamentListQueryPageObject.Skip);


            throw new Exception($"Invalid pagination parameters. Take: {GroupToTournamentListQueryPageObject.Take}, Skip: {GroupToTournamentListQueryPageObject.Skip}");
        }

        public string CreatePredictForEntries(Guid groupToTornamentKey)
        {
            var predict = $"[TGroupToTournamentKey] = '{groupToTornamentKey}'";

            return predict;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public GroupToTournamentDTO Fetch(Guid key)
        {
            // Fetch the GroupToTournament record by key
            var dbGroupToTournament = TGroupToTournament.SelectOne(new TGroupToTournamentPrimaryKey(key));
            if (dbGroupToTournament == null)
                throw new DataNotFoundException("Project not found.");

            // Fetch the related group from TGroup table based on TGroupKey
            var dbGroup = TGroup.SelectOne(new TGroupPrimaryKey(dbGroupToTournament.TGroupKey));
            if (dbGroup == null)
                throw new DataNotFoundException("Group not found.");

            // Fetch the related tournament from TTournament table based on TTournamentKey
            var dbTournament = TTournament.SelectOne(new TTournamentPrimaryKey(dbGroupToTournament.TTournamentKey));
            if (dbTournament == null)
                throw new DataNotFoundException("Tournament not found.");

            // Fetch the related game type from TGameType table based on TGameTypeKey
            var dbGameType = TGameType.SelectOne(new TGameTypePrimaryKey(dbGroupToTournament.TGameTypeKey));
            if (dbGameType == null)
                throw new DataNotFoundException("Game Type not found.");

            // Create the GroupToTournamentDTO with the fetched data
            var result = new GroupToTournamentDTO
            {
                Key = dbGroupToTournament.Key,
                TGroupKey = dbGroupToTournament.TGroupKey,
                TTournamentKey = dbGroupToTournament.TTournamentKey,
                TGameTypeKey = dbGroupToTournament.TGameTypeKey,
                TMessageBoard = dbGroupToTournament.TMessageBoard,
                MaxEntriesPerPlayer = (int)dbGroupToTournament.MaxEntriesPerPlayer,
                IncludesPrizePool = (bool)dbGroupToTournament.IncludesPrizePool,
                EntryPaymentMethod = dbGroupToTournament.EntryPaymentMethod,
                EntryPrice = dbGroupToTournament.EntryPrice,
                TStamp = (DateTime)dbGroupToTournament.TStamp,
                DateCreated = (DateTime)dbGroupToTournament.DateCreated,
                CreatedBy = dbGroupToTournament.CreatedBy,
                LastUpdatedBy = dbGroupToTournament.LastUpdatedBy,
                Source = dbGroupToTournament.Source,
                Name = dbGroup.Name,
                TournamentName = dbTournament.Name,
                TournamentDateTimeStart = dbTournament.DateTimeStart,
                GameTypeName = dbGameType.Name,
                LeaderTIdentityUserId = dbGroup.LeaderTIdentityUserId,
                IsPublic = dbGroup.IsPublic ?? false,
                IsSystem = dbGroup.IsSystem ?? false,
                IsTournamentStarted = dbTournament?.IsStarted ?? false,
                IsEntryInputActive = dbTournament?.IsEntryCRUDAllowed ?? false,
                EntryDateTimeStart = dbTournament.EntryStartDateTime ?? DateTime.MaxValue,
                EntryDateTimeEnd = dbTournament.EntryEndDateTime ?? DateTime.MaxValue
            };

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="GroupToTournamentListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchPagedTotalCountAsync(GroupToTournamentListQueryPageObject GroupToTournamentListQueryPageObject)
        {
            if (GroupToTournamentListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (GroupToTournamentListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(GroupToTournamentListQueryPageObject);
                return await TGroupToTournament.SelectAllCountByPredictAsync(predict);

            }

            _logger.LogError("pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {Take}, pageCountParameter: {Skip}", GroupToTournamentListQueryPageObject.Take, GroupToTournamentListQueryPageObject.Skip);


            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {GroupToTournamentListQueryPageObject.Take}, pageCountParameter: {GroupToTournamentListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="GroupToTournamentListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(GroupToTournamentListQueryPageObject GroupToTournamentListQueryPageObject)
        {
            if (GroupToTournamentListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (GroupToTournamentListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(GroupToTournamentListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            _logger.LogError("pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {Take}, pageCountParameter: {Skip}", GroupToTournamentListQueryPageObject.Take, GroupToTournamentListQueryPageObject.Skip);

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {GroupToTournamentListQueryPageObject.Take}, pageCountParameter: {GroupToTournamentListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        /// <param name="predict"></param>
        /// <param name="goToPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="sortByWithDirection"></param>
        /// <returns></returns>
        private static TGroupToTournaments CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TGroupToTournament.SelectAllPaged(goToPage, pageSize, sortByWithDirection);
            }
            else
            {
                return TGroupToTournament.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection);
            }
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
                return TGroupToTournament.SelectAllCount();
            }
            else
            {
                return TGroupToTournament.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public async Task<List<GroupToTournamentDTO?>> FetchByGroupId(Guid groupId)
        {

            var group = await TGroup.SelectOneAsync(new TGroupPrimaryKey(groupId));
            if (group == null)
            {
                _logger.LogError("Group with ID {GroupId} not found.", groupId);
                return [];
            }

            // Fetch all required tables synchronously
            var dbGroupToTournaments = await TGroupToTournament.SelectAllByForeignKeyTGroupKeyAsync(new TGroupPrimaryKey(groupId));

            var tournamentKeys = dbGroupToTournaments.Select(gtt => gtt.TTournamentKey).Distinct().ToList();
            var gameTypeKeys = dbGroupToTournaments.Select(gtt => gtt.TGameTypeKey).Distinct().ToList();

            var tournaments = new Dictionary<Guid, TTournament>();

            foreach (var tournamentKey in tournamentKeys)
            {
                tournaments[tournamentKey] = await TTournament.SelectOneAsync(new TTournamentPrimaryKey(tournamentKey));
            }

            var gameTypes = new Dictionary<Guid, TGameType>();
            foreach (var gameTypeKey in gameTypeKeys)
            {
                gameTypes[gameTypeKey] = await TGameType.SelectOneAsync(new TGameTypePrimaryKey(gameTypeKey));
            }

            return dbGroupToTournaments.Select(gtt =>
            {
                if (gtt == null) return null;
                if (tournaments.TryGetValue(gtt.TTournamentKey, out var tournament) is false) return null;
                if (gameTypes.TryGetValue(gtt.TGameTypeKey, out var gameType) is false) return null;

                return new GroupToTournamentDTO
                {
                    Key = gtt.Key,
                    TGroupKey = gtt.TGroupKey,
                    TTournamentKey = gtt.TTournamentKey,
                    TGameTypeKey = gtt.TGameTypeKey,
                    TMessageBoard = gtt.TMessageBoard,
                    MaxEntriesPerPlayer = (int)gtt.MaxEntriesPerPlayer!,
                    IncludesPrizePool = (bool)gtt.IncludesPrizePool!,
                    EntryPaymentMethod = gtt.EntryPaymentMethod ?? string.Empty,
                    EntryPrice = gtt.EntryPrice,
                    TStamp = (DateTime)gtt.TStamp!,
                    DateCreated = (DateTime)gtt.DateCreated!,
                    CreatedBy = gtt.CreatedBy,
                    LastUpdatedBy = gtt.LastUpdatedBy,
                    Source = gtt.Source ?? string.Empty,
                    Name = group.Name,
                    TournamentName = tournament?.Name ?? string.Empty,
                    TournamentDateTimeStart = tournament!.DateTimeStart,
                    GameTypeName = gameType?.Name ?? string.Empty,
                    LeaderTIdentityUserId = group.LeaderTIdentityUserId,
                    IsPublic = group.IsPublic ?? false,
                    IsSystem = group.IsSystem ?? false,
                    IsTournamentStarted = tournament?.IsStarted ?? false,
                    IsEntryInputActive = tournament?.IsEntryCRUDAllowed ?? false,
                    EntryDateTimeStart = tournament!.EntryStartDateTime ?? DateTime.MaxValue,
                    EntryDateTimeEnd = tournament!.EntryEndDateTime ?? DateTime.MaxValue
                };
            })
            .Where(dto => dto != null)
            .ToList();
        }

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
        /// <param name="queryPageObject"></param>
        /// <returns></returns>
        private string CreatePredict(GroupToTournamentListQueryPageObject queryPageObject)
        {
            var predict = string.Empty;

            if (!queryPageObject.GroupNameSearchTerm.IsNullOrEmpty())
            {
                var dbWhere =
                    $"[{TGroupToTournamentFields.TGroupKey}] IN (SELECT [{TGroupFields.Key}] FROM {TGroup.TableName} WHERE [{TGroupFields.Name}] LIKE '%'+ '{queryPageObject.GroupNameSearchTerm}' + '%')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (!queryPageObject.TournamentNameSearchTerm.IsNullOrEmpty())
            {
                var dbWhere =
                    $"[{TGroupToTournamentFields.TTournamentKey}] IN (SELECT [{TTournamentFields.Key}] FROM {TTournament.TableName} WHERE [{TTournamentFields.Name}] LIKE '%'+ '{queryPageObject.TournamentNameSearchTerm}' + '%')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.GameTypeKeySearchTerm != Guid.Empty)
            {
                var dbWhere = $"[{TGroupToTournamentFields.TGameTypeKey}] IN ('{queryPageObject.GameTypeKeySearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }


            if (queryPageObject.GroupIsOfficialSearchTerm != null)
            {
                var dbWhere =
                    $"[{TGroupToTournamentFields.TGroupKey}] IN (SELECT [{TGroupFields.Key}] FROM {TGroup.TableName} WHERE [{TGroupFields.IsOfficial}] = '{queryPageObject.GroupIsOfficialSearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.GroupIsSystemSearchTerm != null)
            {
                var dbWhere =
                    $"[{TGroupToTournamentFields.TGroupKey}] IN (SELECT [{TGroupFields.Key}] FROM {TGroup.TableName} WHERE [{TGroupFields.IsSystem}] = '{queryPageObject.GroupIsSystemSearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.TournamentKeySearchTerm != Guid.Empty)
            {
                var dbWhere =
                    $"[{TGroupToTournamentFields.TTournamentKey}] IN ('{queryPageObject.TournamentKeySearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.GroupKeySearchTerm != Guid.Empty)
            {
                var dbWhere = $"[{TGroupToTournamentFields.TGroupKey}] IN ('{queryPageObject.GroupKeySearchTerm}')";
                predict = AppendCondition(predict, dbWhere);
            }


            var isNotFinishedOperator = queryPageObject.TournamentIsNotFinishedSearchTerm.GetValueOrDefault() ? ">" : "<";
            if (queryPageObject.TournamentIsNotFinishedSearchTerm != null)
            {
                var dbWhere =
                    $"[{TGroupToTournamentFields.TTournamentKey}] IN (SELECT [{TTournamentFields.Key}] FROM {TTournament.TableName} " +
                    $"WHERE [{TTournamentFields.DateTimeEnd}] {isNotFinishedOperator} '{DateTime.Now.ToSqlString()}')";
                predict = AppendCondition(predict, dbWhere);
            }

            var isNotStartedOperator = queryPageObject.TournamentIsNotStartedSearchTerm.GetValueOrDefault() ? ">" : "<";
            if (queryPageObject.TournamentIsNotStartedSearchTerm != null)
            {
                var dbWhere =
                    $"[{TGroupToTournamentFields.TTournamentKey}] IN (SELECT [{TTournamentFields.Key}] FROM {TTournament.TableName} " +
                    $"WHERE [{TTournamentFields.DateTimeStart}] {isNotStartedOperator} '{DateTime.Now.ToSqlString()}')";
                predict = AppendCondition(predict, dbWhere);
            }

            //IsEntryInputActive = t.EntryStartDateTime <= DateTime.Now && t.EntryEndDateTime >= DateTime.Now

            // For active tournaments
            if (queryPageObject.EntryInputActiveSearchTerm != null && queryPageObject.EntryInputActiveSearchTerm.Value)
            {
                var dbWhere =
                    $"[{TGroupToTournamentFields.TTournamentKey}] IN (SELECT [{TTournamentFields.Key}] FROM {TTournament.TableName} " +
                    $"WHERE [{TTournamentFields.EntryStartDateTime}] <= '{DateTime.Now.ToSqlString()}' AND [{TTournamentFields.EntryEndDateTime}] >= '{DateTime.Now.ToSqlString()}')";
                predict = AppendCondition(predict, dbWhere);
            }

            // For inactive tournaments
            if (queryPageObject.EntryInputActiveSearchTerm != null && !queryPageObject.EntryInputActiveSearchTerm.Value)
            {
                var dbWhere =
                    $"[{TGroupToTournamentFields.TTournamentKey}] IN (SELECT [{TTournamentFields.Key}] FROM {TTournament.TableName} " +
                    $"WHERE [{TTournamentFields.EntryStartDateTime}] > '{DateTime.Now.ToSqlString()}' OR [{TTournamentFields.EntryEndDateTime}] < '{DateTime.Now.ToSqlString()}')";
                predict = AppendCondition(predict, dbWhere);
            }

            if (queryPageObject.TournamentIsPublishedSearchTerm != null)
            {
                var isPublishedValue = queryPageObject.TournamentIsPublishedSearchTerm.Value ? "1" : "0";
                var dbWhere =
                    $"[{TGroupToTournamentFields.TTournamentKey}] IN (SELECT [{TTournamentFields.Key}] FROM {TTournament.TableName} " +
                    $"WHERE [{TTournamentFields.IsPublished}] = {isPublishedValue})";
                predict = AppendCondition(predict, dbWhere);
            }

            return predict;
        }
    }
}
