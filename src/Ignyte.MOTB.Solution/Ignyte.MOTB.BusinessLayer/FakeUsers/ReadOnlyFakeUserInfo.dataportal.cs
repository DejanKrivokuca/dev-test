using Csla;
using Ignyte.MOTB.DataAccess.FakeUsers;

namespace Ignyte.MOTB.BusinessLayer.FakeUsers;

public partial class ReadOnlyFakeUserInfo
{
    [FetchChild]
    private void Fetch(FakeUserDTO data)
    {
        Key = data.Key;
        FirstName = data.FirstName;
        LastName = data.LastName;
        Username = data.Username;
        Email = data.Email;
        StreetAddress1 = data.StreetAddress1;
        StreetAddress2 = data.StreetAddress2;
        City = data.City;
        ZipPostalCode = data.ZipPostalCode;
    }
}
