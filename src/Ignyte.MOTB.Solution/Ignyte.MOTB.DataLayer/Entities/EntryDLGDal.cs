using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Entries;
using Ignyte.MOTB.DataAccess.Entries.Model;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataAccess.Tournaments.Query;

using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.IdentityModel.Tokens;

using System.Data.Common;
using System.Data.Odbc;
using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class EntryDLGDal : IEntryDal
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<EntryDTO>> FetchAsync()
        {
            var dbEntries = await VEntry.SelectAllAsync();
            var result = dbEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<EntryDTO> Fetch()
        {
            var dbEntries = VEntry.SelectAll();
            var result = dbEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<EntryDTO>> FetchAsync(string nameFilter)
        {
            var dbEntries = await VEntry.SelectByFieldAsync("Name", nameFilter);
            var result = dbEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<EntryDTO> Fetch(string nameFilter)
        {
            var dbEntries = VEntry.SelectByField("Name", nameFilter);
            var result = dbEntries.Select(r => CreateDTO(r));
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<EntryListWithTotalCountModel> FetchAsyncPaged(EntryListQueryPageObject entryListQueryPageObject)
        {
            if (entryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (entryListQueryPageObject.Take <= 0) return new EntryListWithTotalCountModel();

                var predict = CreatePredict(entryListQueryPageObject);

                var dbEntryTotalCount = await GetCountOverPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(entryListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbEntryTotalCount / (int)entryListQueryPageObject.Take);

                var pageSize = entryListQueryPageObject.Take;
                var goToPage = (entryListQueryPageObject.Take + entryListQueryPageObject.Skip) /
                               entryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbEntryDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new EntryListWithTotalCountModel()
                { TotalCount = dbEntryTotalCount, EntryList = dbEntryDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {entryListQueryPageObject.Take}, pageCountParameter: {entryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public EntryListWithTotalCountModel FetchPaged(EntryListQueryPageObject entryListQueryPageObject)
        {
            if (entryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (entryListQueryPageObject.Take <= 0) return new EntryListWithTotalCountModel();

                var predict = CreatePredict(entryListQueryPageObject);
                var dbEntryTotalCount = GetCountOverPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = GetSortByWithDirection(entryListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbEntryTotalCount / (int)entryListQueryPageObject.Take);

                var pageSize = entryListQueryPageObject.Take;
                var goToPage = (entryListQueryPageObject.Take + entryListQueryPageObject.Skip) /
                               entryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbEntryDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                foreach (var dbEntryDTO in dbEntryDTOList)
                {
                    switch (dbEntryDTO.Type)
                    {
                        case "Traditional":
                            var leaderboardForTraditionalEntry = TLeaderboardRecord.SelectAllByForeignKeyTTraditionalEntryKey(new TTraditionalEntryPrimaryKey(dbEntryDTO.Key)).FirstOrDefault();
                            if (leaderboardForTraditionalEntry != null)
                            {
                                dbEntryDTO.Points = leaderboardForTraditionalEntry.Points;
                                dbEntryDTO.PossiblePoints = leaderboardForTraditionalEntry.PossiblePoints ?? 0;
                                dbEntryDTO.Rank = leaderboardForTraditionalEntry.Position;
                            }
                            break;
                        case "Fantasy":
                            var leaderboardForFantasyEntry = TLeaderboardRecord.SelectAllByForeignKeyTFantasyEntryKey(new TFantasyEntryPrimaryKey(dbEntryDTO.Key)).FirstOrDefault();
                            if (leaderboardForFantasyEntry != null)
                            {
                                dbEntryDTO.Points = leaderboardForFantasyEntry.Points;
                                dbEntryDTO.PossiblePoints = leaderboardForFantasyEntry.PossiblePoints ?? 0;
                                dbEntryDTO.Rank = leaderboardForFantasyEntry.Position;
                            }
                            break;
                        case "RandomPick":
                            var leaderboardForRandomPickEntry = TLeaderboardRecord.SelectAllByForeignKeyTRandomPickEntryKey(new TRandomPickEntryPrimaryKey(dbEntryDTO.Key)).FirstOrDefault();
                            if (leaderboardForRandomPickEntry != null)
                            {
                                dbEntryDTO.Points = leaderboardForRandomPickEntry.Points;
                                dbEntryDTO.PossiblePoints = leaderboardForRandomPickEntry.PossiblePoints ?? 0;
                                dbEntryDTO.Rank = leaderboardForRandomPickEntry.Position;
                            }
                            break;
                        default:
                            break;
                    }
                }

                return new EntryListWithTotalCountModel()
                { TotalCount = dbEntryTotalCount, EntryList = dbEntryDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {entryListQueryPageObject.Take}, pageCountParameter: {entryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(EntryListQueryPageObject entryListQueryPageObject)
        {
            if (entryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (entryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(entryListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {entryListQueryPageObject.Take}, pageCountParameter: {entryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(EntryListQueryPageObject entryListQueryPageObject)
        {
            if (entryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (entryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(entryListQueryPageObject);
                return GetCountOverPredict(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {entryListQueryPageObject.Take}, pageCountParameter: {entryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<EntryDTO> FetchAsync(Guid key)
        {
            var dbEntry = await VEntry.SelectOneAsync(new VEntryPrimaryKey(key));
            if (dbEntry == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTO(dbEntry);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public EntryDTO Fetch(Guid key)
        {
            var dbEntry = VEntry.SelectOne(new VEntryPrimaryKey(key));
            if (dbEntry == null)
                throw new DataNotFoundException("Project");
            var result = CreateDTO(dbEntry);

            return result;
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        /// <param name="entryListQueryPageObject"></param>
        /// <returns></returns>
        private string GetSortByWithDirection(EntryListQueryPageObject entryListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(entryListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{entryListQueryPageObject.SortBy}]{GetSortDirection(entryListQueryPageObject.SortDirection)}";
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
                return await VEntry.SelectAllCountAsync();
            }
            else
            {
                return await VEntry.SelectAllCountByPredictAsync(predict);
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
                return VEntry.SelectAllCount();
            }
            else
            {
                return VEntry.SelectAllCountByPredict(predict);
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
        private async Task<List<EntryDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await VEntry.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return (await VEntry.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => CreateDTO(element))
                    .ToList();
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
        private List<EntryDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return VEntry.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
            else
            {
                return VEntry.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => CreateDTO(element))
                    .ToList();
            }
        }


        /// <summary>
        /// Returns true only if group is in subscription mode AND subscription is not active.
        /// Free groups (SubscriptionTStripePlanKey == null) return false.
        /// </summary>
        /// <param name="dbGroup"></param>
        /// <returns>true if subscription is expired; false for free groups or active subscriptions</returns>
        private bool IsReadOnly(TGroup? dbGroup)
        {
            var subscriptionActiveOnGroup = false;

            if (dbGroup == null) return true;
            if (dbGroup.SubscrptionTStripePlanKey == null) return false;

            var allPaymentRecordsForGroup = TPaymentRecord.SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(dbGroup.Key));

            if (allPaymentRecordsForGroup is { Count: > 0 })
            {
                subscriptionActiveOnGroup = allPaymentRecordsForGroup.Any(paymentRecord =>
                    GetPaymentType(paymentRecord.PaymentType) == PaymentType.Subscription &&
                    paymentRecord.SubscriptionValidTo > DateTime.Now);
            }

            return !subscriptionActiveOnGroup;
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
        /// Creates a EntryDTO from a VEntry entity.
        /// </summary>
        /// <param name="item">The VEntry entity.</param>
        /// <returns>A new EntryDTO instance.</returns>
        private EntryDTO CreateDTO(VEntry item)
        {
            var dbUser = TIdentityUser.SelectOne(new TIdentityUserPrimaryKey(item.TIdentityUserId));

            var tournamentName = string.Empty;
            var groupName = string.Empty;
            var groupMembersCount = 0;
            var teamName = string.Empty;
            var isCompleted = false;
            var isGroupPublic = false;
            var isEntryValidForEdit = true;
            var isSubscriptionExpired = false;

            if (item.TOfficialTournamentToGameTypeKey != null)
            {
                var dbTournamentToGameType =
                    TOfficialTournamentToGameType.SelectOne(
                        new TOfficialTournamentToGameTypePrimaryKey(item.TOfficialTournamentToGameTypeKey));
                if (dbTournamentToGameType != null)
                {
                    var dbTournament =
                        TTournament.SelectOne(new TTournamentPrimaryKey(dbTournamentToGameType.TTournamentKey));

                    if (dbTournament != null)
                    {
                        tournamentName = dbTournament.Name;
                        isEntryValidForEdit = dbTournament.IsEntryCRUDAllowed;
                    }
                }
            }

            if (item.TGroupToTournamentKey != null)
            {
                var dbGroupToTournament =
                    TGroupToTournament.SelectOne(new TGroupToTournamentPrimaryKey(item.TGroupToTournamentKey));
                if (dbGroupToTournament != null)
                {
                    var dbGroup = TGroup.SelectOne(new TGroupPrimaryKey(dbGroupToTournament.TGroupKey));
                    if (dbGroup != null)
                    {
                        isSubscriptionExpired = IsReadOnly(dbGroup);
                        isGroupPublic = dbGroup.IsPublic ?? false;
                        groupName = dbGroup.Name;

                        groupMembersCount = TGroupToUser
                            .SelectAllByForeignKeyTGroupKey(new TGroupPrimaryKey(dbGroup.Key)).Count;
                    }
                }
            }

            if (item.TTeamKey != null)
            {
                var dbTeam = TTeam.SelectOne(new TTeamPrimaryKey(item.TTeamKey));

                if (dbTeam != null)
                {
                    teamName = dbTeam.Name;
                }
            }

            switch (item.Type)
            {
                case EntityConstants.Entry.Type.Fantasy:
                {
                    if (item.TOfficialTournamentToGameTypeKey != null)
                    {
                        var draftedTeamKeysCount = TFantasyDraftedTeam
                            .SelectAllCountByForeignKeyTFantasyEntryKey(new TFantasyEntryPrimaryKey(item.Key));

                        isCompleted = draftedTeamKeysCount >= 1;
                    }

                    break;
                }
                case EntityConstants.Entry.Type.Traditional:
                    {
                    if (item.TBracketKey != null)
                    {
                        var dbBracket = TBracket.SelectOne(new TBracketPrimaryKey(item.TBracketKey));

                        if (dbBracket != null)
                        {
                            isCompleted = dbBracket.IsCompleted;
                        }
                    }

                    break;
                }
                case EntityConstants.Entry.Type.RandomPick:
                {
                    // RandomPickEntry is complete when a team is selected
                    isCompleted = item.TTeamKey != null;
                    break;
                }
            }

            var dbPackedWinners = string.Empty;
            switch (item.Type)
            {
                case EntityConstants.Entry.Type.Fantasy:
                {
                    var dbTeams = TFantasyEntry.SelectDraftedTeamsForEntry(item.Key);
                    dbPackedWinners = string.Join("|", dbTeams.Select(t => t.TeamName.Trim()));
                    break;
                }
                case EntityConstants.Entry.Type.Traditional:
                {
                    var dbTeams = TTraditionalEntry.SelectFinalPickForEntry(item.Key);
                    dbPackedWinners = string.Join("|", dbTeams.Select(t => t.TeamName.Trim()));
                    break;
                }
                case EntityConstants.Entry.Type.RandomPick:
                {
                    var dbTeams = TRandomPickEntry.SelectPickedTeamForEntry(item.Key);
                    dbPackedWinners = string.Join("|", dbTeams.Select(t => t.TeamName.Trim()));
                    break;
                }
            }

            return new EntryDTO
            {
                Key = item.Key,
                Name = item.Name,
                Type = item.Type.Replace("Entry", ""),
                TIdentityUserId = item.TIdentityUserId,
                Username = dbUser?.Username ?? string.Empty,
                TBracketKey = item.TBracketKey,
                TOfficialTournamentToGameTypeKey = item.TOfficialTournamentToGameTypeKey,
                TournamentName = tournamentName,
                TGroupToTournamentKey = item.TGroupToTournamentKey,
                GroupName = groupName,
                GroupMembersCount = groupMembersCount,
                IsGroupPublic = isGroupPublic,
                TTeamKey = item.TTeamKey,
                TeamName = teamName,
                DateTimeEntered = item.DateTimeEntered,
                DateTimeUpdated = item.DateTimeUpdated,
                Rank = 0,
                Points = 0,
                PossiblePoints = 0,
                IsCompleted = isCompleted,
                IsEntryValidForEdit = isEntryValidForEdit && !isSubscriptionExpired,
                PackedWinnerList = dbPackedWinners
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
        /// <param name="entryListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(EntryListQueryPageObject entryListQueryPageObject)
        {
            var predict = string.Empty;

            if (!entryListQueryPageObject.TournamentNameSearchTerm.IsNullOrEmpty())
            {
                var dbTournamentsWhere = $"{VEntryFields.TOfficialTournamentToGameTypeKey} IN (select ot.[Key] from TOfficialTournamentToGameType ot where ot.TTournamentKey in (select t.[Key] from TTournament t where t.[Name] LIKE '%{entryListQueryPageObject.TournamentNameSearchTerm}%'))";
                predict = AppendCondition(predict, dbTournamentsWhere);
            }

            if (!entryListQueryPageObject.GroupNameSearchTerm.IsNullOrEmpty())
            {
                var dbGroupsWhere = $"{VEntryFields.TGroupToTournamentKey} IN (select gtt.[Key] from TGroupToTournament gtt where gtt.TGroupKey in (select g.[Key] from TGroup g where g.[Name] LIKE '%{entryListQueryPageObject.GroupNameSearchTerm}%' ))";
                predict = AppendCondition(predict, dbGroupsWhere);
            }

            if (entryListQueryPageObject.GroupKeySearchTerm != Guid.Empty)
            {
                var dbGroupsWhere = $"{VEntryFields.TGroupToTournamentKey} IN (select gtt.[Key] from TGroupToTournament gtt where gtt.TGroupKey in ('{entryListQueryPageObject.GroupKeySearchTerm}'))";
                predict = AppendCondition(predict, dbGroupsWhere);
            }

            if (entryListQueryPageObject.TGroupToTournamentKeySearchTerm != Guid.Empty)
            {
                var dbIdentityUserId = $"{VEntryFields.TGroupToTournamentKey} IN ('{entryListQueryPageObject.TGroupToTournamentKeySearchTerm}')";
                predict = AppendCondition(predict, dbIdentityUserId);
            }

            if (!entryListQueryPageObject.UsernameSearchTerm.IsNullOrEmpty())
            {
                var dbUsersWhere = $"{VEntryFields.TIdentityUserId} IN ( SELECT [{TIdentityUserFields.Id}] FROM {TIdentityUser.TableName} WHERE [{TIdentityUserFields.Username}] LIKE '%{entryListQueryPageObject.UsernameSearchTerm}%')";
                predict = AppendCondition(predict, dbUsersWhere);
            }

            if (entryListQueryPageObject.UserIdSearchTerm != Guid.Empty)
            {
                var dbIdentityUserId = $"{VEntryFields.TIdentityUserId} IN ('{entryListQueryPageObject.UserIdSearchTerm}')";
                predict = AppendCondition(predict, dbIdentityUserId);
            }

            if (entryListQueryPageObject is { FromDateTimeEnteredSearchTerm: not null, ToDateTimeEnteredSearchTerm: not null })
            {
                if (entryListQueryPageObject.ToDateTimeEnteredSearchTerm > entryListQueryPageObject.FromDateTimeEnteredSearchTerm)
                {
                    var dbDateTimeEntered =
                        $"{VEntryFields.DateTimeEntered} BETWEEN '{entryListQueryPageObject.FromDateTimeEnteredSearchTerm.Value.ToString("O")}' AND '{entryListQueryPageObject.ToDateTimeEnteredSearchTerm.Value.ToString("O")}'";
                    predict = AppendCondition(predict, dbDateTimeEntered);
                }
            }

            if (entryListQueryPageObject is { FromDateTimeUpdatedSearchTerm: not null, ToDateTimeUpdatedSearchTerm: not null })
            {
                if (entryListQueryPageObject.ToDateTimeUpdatedSearchTerm > entryListQueryPageObject.FromDateTimeUpdatedSearchTerm)
                {
                    var dbDateTimeUpdated =
                        $"{VEntryFields.DateTimeUpdated} BETWEEN '{entryListQueryPageObject.FromDateTimeUpdatedSearchTerm.Value.ToString("O")}' AND '{entryListQueryPageObject.ToDateTimeUpdatedSearchTerm.Value.ToString("O")}'";
                    predict = AppendCondition(predict, dbDateTimeUpdated);
                }
            }

            if (!entryListQueryPageObject.NameSearchTerm.IsNullOrEmpty())
            {
                var dbName = $"({VEntryFields.Name} LIKE '%{entryListQueryPageObject.NameSearchTerm}%' OR [Name] IS NULL)";
                predict = AppendCondition(predict, dbName);
            }

            if (!entryListQueryPageObject.TypeSearchTerm.IsNullOrEmpty())
            {
                var dbType = $"{VEntryFields.Type} LIKE '%{entryListQueryPageObject.TypeSearchTerm}%'";
                predict = AppendCondition(predict, dbType);
            }

            if (!entryListQueryPageObject.NameOrUsernameSearchTerm.IsNullOrEmpty() && entryListQueryPageObject.UseNameOrUsernameSearchTerm)
            {
                var dbNameOrUsername = $"(({VEntryFields.Name} LIKE '%{entryListQueryPageObject.NameOrUsernameSearchTerm}%' OR [Name] IS NULL) OR ({VEntryFields.TIdentityUserId} IN ( select [Id] from TIdentityUser where [Username] LIKE '%{entryListQueryPageObject.NameOrUsernameSearchTerm}%')))";
                predict = AppendCondition(predict, dbNameOrUsername);
            }

            if (!entryListQueryPageObject.NameOrTournamentNameSearchTerm.IsNullOrEmpty() && entryListQueryPageObject.UseNameOrTournamentNameSearchTerm)
            {
                var dbNameOrTournamentName = $"(({VEntryFields.Name} LIKE '%{entryListQueryPageObject.NameOrTournamentNameSearchTerm}%' OR {VEntryFields.Name} IS NULL) OR ({VEntryFields.TOfficialTournamentToGameTypeKey} IN (select ot.[Key] from TOfficialTournamentToGameType ot where ot.TTournamentKey in (select t.[Key] from TTournament t where t.[Name] LIKE '%{entryListQueryPageObject.NameOrTournamentNameSearchTerm}%'))))";
                predict = AppendCondition(predict, dbNameOrTournamentName);
            }

            if (entryListQueryPageObject.ShowOnlyCurrentEntrySearchTerm)
            {
                var dbNameOrTournamentName = $"{VEntryFields.TGroupToTournamentKey}  IN (SELECT GTT.[Key] FROM {TGroupToTournament.TableName} GTT LEFT JOIN {TTournament.TableName} TT ON TT.[Key] = GTT.TTournamentKey WHERE TT.DateTimeEnd IS NULL OR TT.DateTimeEnd  > GETDATE())";
                predict = AppendCondition(predict, dbNameOrTournamentName);
            }


            if (entryListQueryPageObject.IsPublicSearchTerm.IsNullOrEmpty() is false)
            {
                switch (entryListQueryPageObject.IsPublicSearchTerm)
                {
                    case "Public":
                    {
                        var dbWhere = $"{VEntryFields.TGroupToTournamentKey} IN (SELECT gtt.[Key] FROM {TGroupToTournament.TableName} gtt WHERE gtt.TGroupKey in (select g.[Key] from {TGroup.TableName} g where g.[IsPublic] = 1 ))";
                        predict = AppendCondition(predict, dbWhere);
                        break;
                    }
                    case "Private":
                    {
                        var dbWhere = $"{VEntryFields.TGroupToTournamentKey} IN (SELECT gtt.[Key] FROM {TGroupToTournament.TableName} gtt WHERE gtt.TGroupKey in (select g.[Key] from {TGroup.TableName} g where g.[IsPublic] = 0 ))";
                        predict = AppendCondition(predict, dbWhere);
                        break;
                    }
                }
            }

            return predict;
        }
    }
}

