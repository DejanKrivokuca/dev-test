using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToUsers;

namespace Ignyte.MOTB.DataAccess.GroupToUsers
{
    public interface IGroupToUserDal
    {
        List<GroupToUserDTO> Fetch();
        Task<List<GroupToUserDTO>> FetchAsync(string nameFilter);
        Task<GroupToUserDTO> InsertAsync(GroupToUserDTO groupToUser);
        List<GroupToUserDTO> Fetch(string nameFilter);
        List<GroupToUserDTO> FetchByUserId(Guid userId);
        Task<GroupMemberRemovalInfoDTO> GetMemberRemovalInfoAsync(Guid groupKey, Guid userId);
        Task<bool> DeleteMemberFromGroupAsync(Guid groupKey, Guid userId);
    }
}
