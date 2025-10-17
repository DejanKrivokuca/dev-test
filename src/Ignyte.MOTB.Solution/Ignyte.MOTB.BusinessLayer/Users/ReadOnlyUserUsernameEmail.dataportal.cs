using Csla;

namespace Ignyte.MOTB.BusinessLayer.Users;

public partial class ReadOnlyUserUsernameEmail
{
    [FetchChild]
    private void Fetch((string Username, string Email) data)
    {
        Username = data.Username;
        Email = data.Email;
    }
}
