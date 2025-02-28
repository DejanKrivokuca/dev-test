using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.FakeUsers;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;

namespace Ignyte.MOTB.BusinessLayer.FakeUsers;

public partial class ReadOnlyFakeUserListTotalCount
{
    [Fetch]
    private void Fetch(FakeUserListQueryPageObjectCriteria criteria, [Inject] IFakeUserDal dal)
    {
        if (criteria.FakeUserListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.FakeUserListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IFakeUserDal dal)
    {
        var myData = JsonSerializer.Deserialize<FakeUserListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
