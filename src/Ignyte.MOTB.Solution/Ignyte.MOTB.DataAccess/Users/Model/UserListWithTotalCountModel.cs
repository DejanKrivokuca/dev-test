using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Users.Model;

public class UserListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<UserDTO> UserList { get; set; } = [];

}
