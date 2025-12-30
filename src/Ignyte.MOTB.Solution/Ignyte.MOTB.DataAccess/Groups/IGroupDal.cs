using Ignyte.MOTB.DataAccess.Groups.Models;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.Tournaments;

namespace Ignyte.MOTB.DataAccess.Groups
{
    public interface IGroupDal
    {
        Task<List<GroupDTO>> FetchAsync();
        List<GroupDTO> Fetch();

        List<GroupDTO> FetchByName(string nameFilter);
        Task<List<GroupDTO>> FetchByNameAsync(string nameFilter);

        List<GroupDTO> FetchByShortName(string shortNameFilter);
        Task<List<GroupDTO>> FetchByShortNameAsync(string shortNameFilter);

        GroupDTO Fetch(Guid key);
        Task<GroupDTO> FetchAsync(Guid key);
        GroupListWithTotalCountModel FetchPaged(GroupListQueryPageObject groupListQueryPageObject);
        Task<GroupListWithTotalCountModel> FetchPagedAsync(GroupListQueryPageObject groupListQueryPageObject);
        List<GroupDTO> FetchByUserId(Guid userIdFilter);
        List<TournamentForGroupDTO> FetchTournamentsByGroupId(Guid groupId);

        List<UnpaidGroupToTournamentDTO> FetchUnpaidListByGroupId(Guid? groupId);
        Task<List<UnpaidGroupToTournamentDTO>> FetchUnpaidListByGroupIdAsync(Guid? groupId);

        Task<GroupDTO> InsertAsync(GroupDTO Group);
        Task<Guid> InsertGroupToUserAsync(Guid groupId, Guid userId);
        Task<GroupDTO> InsertPrivateGroupAsync(GroupDTO group);
        Task<GroupDTO> InsertPrivateGroupJoinToTournamentAsync(GroupDTO group);
        Task<GroupDTO> UpdateAsync(GroupDTO group);
        Task<bool> DeleteAsync(Guid key);

        int FetchPagedTotalCount(GroupListQueryPageObject groupListQueryPageObject);
        Task<int> FetchPagedTotalCountAsync(GroupListQueryPageObject groupListQueryPageObject);
    }
}
