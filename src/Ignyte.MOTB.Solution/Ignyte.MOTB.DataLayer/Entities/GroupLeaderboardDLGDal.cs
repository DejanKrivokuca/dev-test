using Ignyte.MOTB.DataAccess.GroupLeaderboards;
using Ignyte.MOTB.DataAccess.GroupLeaderboards.Models;
using Ignyte.MOTB.DataAccess.GroupLeaderboards.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GroupLeaderboardDLGDal : IGroupLeaderboardDal
    {
        private ILogger<GroupLeaderboardDLGDal> _logger;

        public GroupLeaderboardDLGDal(ILogger<GroupLeaderboardDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="GroupListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<GroupListLeaderboardWithTotalCountModel> FetchAsyncPaged(GroupListLeaderboardQueryPageObject groupListQueryPageObject)
        {
            if (groupListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupListQueryPageObject.Take <= 0) return new GroupListLeaderboardWithTotalCountModel();

                var predict = CreatePredict(groupListQueryPageObject);

                var dbGroupTotalCount =
                    await TGroup.SelectAllCountByPredictAsync(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = "";
                if (!string.IsNullOrEmpty(groupListQueryPageObject.SortBy))
                {
                    sortByWithDirection = $"[{groupListQueryPageObject.SortBy}]";
                    switch (groupListQueryPageObject.SortDirection)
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
                    (int)Math.Ceiling((double)dbGroupTotalCount / (int)groupListQueryPageObject.Take);

                var pageSize = groupListQueryPageObject.Take;
                var goToPage = (groupListQueryPageObject.Take + groupListQueryPageObject.Skip) /
                               groupListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGroupDTOList = (await TGroup.SelectByPredictPagedAsync(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => new GroupLeaderboardDTO()
                    {
                        Key = element.Key,
                        Name = element.Name,
                        IsPublic = element.IsPublic,
                        Players = 0,
                        AvgPoints = 0
                    }).ToList();

                GroupStatistics(dbGroupDTOList);

                return new GroupListLeaderboardWithTotalCountModel()
                { TotalCount = dbGroupTotalCount, GroupList = dbGroupDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(GroupListLeaderboardQueryPageObject groupListLeaderboardsQueryPageObject)
        {
            if (groupListLeaderboardsQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupListLeaderboardsQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(groupListLeaderboardsQueryPageObject);
                return await TGroup.SelectAllCountByPredictAsync(predict);

            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListLeaderboardsQueryPageObject.Take}, pageCountParameter: {groupListLeaderboardsQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="GroupListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public GroupListLeaderboardWithTotalCountModel FetchPaged(GroupListLeaderboardQueryPageObject groupListQueryPageObject)
        {
            if (groupListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupListQueryPageObject.Take <= 0) return new GroupListLeaderboardWithTotalCountModel();

                var predict = CreatePredict(groupListQueryPageObject);

                var dbGroupTotalCount =
                    TGroup.SelectAllCountByPredict(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = "";
                if (!string.IsNullOrEmpty(groupListQueryPageObject.SortBy))
                {
                    sortByWithDirection = $"[{groupListQueryPageObject.SortBy}]";
                    switch (groupListQueryPageObject.SortDirection)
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
                    (int)Math.Ceiling((double)dbGroupTotalCount / (int)groupListQueryPageObject.Take);

                var pageSize = groupListQueryPageObject.Take;
                var goToPage = (groupListQueryPageObject.Take + groupListQueryPageObject.Skip) /
                               groupListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbGroupDTOList = TGroup.SelectByPredictPaged(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => new GroupLeaderboardDTO()
                    {
                        Key = element.Key,
                        Name = element.Name,
                        IsPublic = element.IsPublic,
                        Players = 0,
                        AvgPoints = 0
                    }).ToList();

                GroupStatistics(dbGroupDTOList);

                return new GroupListLeaderboardWithTotalCountModel()
                { TotalCount = dbGroupTotalCount, GroupList = dbGroupDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(GroupListLeaderboardQueryPageObject groupListQueryPageObject)
        {
            if (groupListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (groupListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(groupListQueryPageObject);
                return TGroup.SelectAllCountByPredict(predict);

            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {groupListQueryPageObject.Take}, pageCountParameter: {groupListQueryPageObject.Skip}");
        }

        public string CreatePredict(GroupListLeaderboardQueryPageObject groupListQueryPageObject)
        {
            var predict = "";

            if (groupListQueryPageObject.IsPublicSearchTerm == "Public")
            {

                predict =
                    $"[Name] LIKE '%{groupListQueryPageObject.NameSearchTerm}%' AND [IsPublic] = 1";
            }
            else if (groupListQueryPageObject.IsPublicSearchTerm == "Private")
            {

                predict =
                    $"[Name] LIKE '%{groupListQueryPageObject.NameSearchTerm}%' AND [IsPublic] = 0";
            }
            else
            {
                predict =
                    $"[Name] LIKE '%{groupListQueryPageObject.NameSearchTerm}%'";
            }

            return predict;
        }

        private void GroupStatistics(List<GroupLeaderboardDTO> dbGroupDTOList)
        {
            foreach (var groupDTO in dbGroupDTOList)
            {
                var statistics = TGroup.GroupLeaderbordStatistic(groupDTO.Key ?? Guid.Empty);
                if (statistics != null)
                {
                    groupDTO.AvgPoints = statistics.AvgPoints;
                    groupDTO.Players = statistics.Players;
                }
            }
        }
    }
}
