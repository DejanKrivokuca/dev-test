using Csla;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Users;

public partial class ReadOnlyUserInfo
{
    [FetchChild]
    private void Fetch(UserDTO user)
    {
        Id = user.Id;
        Username = user.Username;
        Email = user.Email;
        FirstName = user.FirstName;
        LastName = user.LastName;
    }
}