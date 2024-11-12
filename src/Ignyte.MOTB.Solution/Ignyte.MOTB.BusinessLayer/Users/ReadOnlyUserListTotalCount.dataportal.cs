using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criterias;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Query;

namespace Ignyte.MOTB.BusinessLayer.Users;

public partial class ReadOnlyUserListTotalCount
{
    [Fetch]
    private void Fetch(UserListQueryPageObjectCriteria criteria, [Inject] IUserDal dal)
    {
        if (criteria.UserListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.UserListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IUserDal dal)
    {
        var myData = JsonSerializer.Deserialize<UserListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}