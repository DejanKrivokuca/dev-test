using Ignyte.MOTB.DataAccess.Groups.Models;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.Tournaments;

namespace Ignyte.MOTB.DataAccess.Groups
{
    public interface IGroupDal
    {
        Task<List<GroupDTO>> FetchAsync();
        List<GroupDTO> Fetch();

        Task<List<GroupDTO>> FetchAsync(string nameFilter);
        List<GroupDTO> Fetch(string nameFilter);

        List<GroupDTO> FetchByUserId(Guid userIdFilter);
        List<TournamentForGroupDTO> FetchTournamentsByGroupId(Guid groupId);

        Task<GroupListWithTotalCountModel> FetchPagedAsync(GroupListQueryPageObject GroupListQueryPageObject);
        GroupListWithTotalCountModel FetchPaged(GroupListQueryPageObject GroupListQueryPageObject);

        Task<GroupDTO> FetchAsync(Guid key);
        GroupDTO Fetch(Guid key);

        Task<GroupDTO> InsertAsync(GroupDTO Group);
        Task<Guid> InsertGroupToUserAsync(Guid groupId, Guid userId);
        Task<GroupDTO> InsertPrivateGroupAsync(GroupDTO Group);
        Task<GroupDTO> UpdateAsync(GroupDTO Group);
        Task<bool> DeleteAsync(Guid key);

        Task<int> FetchPagedTotalCountAsync(GroupListQueryPageObject groupListQueryPageObject);
        int FetchPagedTotalCount(GroupListQueryPageObject groupListQueryPageObject);
    }
}
