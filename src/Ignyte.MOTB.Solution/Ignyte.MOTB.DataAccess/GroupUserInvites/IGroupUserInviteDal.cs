using Ignyte.MOTB.DataAccess.GroupUserInvites.Model;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Query;

namespace Ignyte.MOTB.DataAccess.GroupUserInvites
{
    public interface IGroupUserInviteDal
    {
        Task<List<GroupUserInviteDTO>> FetchAsync();
        List<GroupUserInviteDTO> Fetch();

        Task<List<GroupUserInviteDTO>> FetchAsync(string nameFilter);
        List<GroupUserInviteDTO> Fetch(string nameFilter);

        Task<GroupUserInviteListWithTotalCountModel> FetchPagedAsync(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject);
        GroupUserInviteListWithTotalCountModel FetchPaged(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject);

        Task<int> FetchPagedTotalCountAsync(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject);
        int FetchPagedTotalCount(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject);

        Task<GroupUserInviteDTO> FetchAsync(Guid key);
        GroupUserInviteDTO Fetch(Guid key);

        Task<GroupUserInviteDTO> InsertAsync(GroupUserInviteDTO groupUserInvite);
        Task<GroupUserInviteDTO> UpdateAsync(GroupUserInviteDTO groupUserInvite);
        Task<bool> DeleteAsync(Guid key);
    }
}

