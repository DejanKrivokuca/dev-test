using Ignyte.MOTB.DataAccess.Users.Model;
using Ignyte.MOTB.DataAccess.Users.Query;

namespace Ignyte.MOTB.DataAccess.Users
{
    public interface IUserDal
    {
        Task<UserDTO> FetchAsync(string? username);
        Task<ApplicationUser?> FetchAsync(string? username, string? password);

        Task<UserDTO> FetchAsync(Guid? id);

        UserDTO Fetch(Guid? id);


        Task<List<UserDTO>> FetchListAsync();
        Task<List<UserDTO>> FetchListAsync(string? username);
        Task<List<UserDTO>> FetchListAsync(Guid? id);

        List<UserDTO> FetchList();
        List<UserDTO> FetchList(string? username);
        List<UserDTO> FetchList(Guid? id);
        
        Task<UserListWithTotalCountModel> FetchPagedAsync(UserListQueryPageObject userListQueryPageObject);
        UserListWithTotalCountModel FetchPaged(UserListQueryPageObject userListQueryPageObject);

        Task<int> FetchPagedTotalCountAsync(UserListQueryPageObject userListQueryPageObject);
        int FetchPagedTotalCount(UserListQueryPageObject userListQueryPageObject);

        Task<UserDTO> UpdateAsync(UserDTO user);

        List<UserDTO> FetchGroupMembers(Guid groupId);
    }
}
