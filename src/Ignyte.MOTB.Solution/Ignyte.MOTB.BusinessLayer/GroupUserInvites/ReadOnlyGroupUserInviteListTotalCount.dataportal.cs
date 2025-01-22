using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.GroupUserInvites;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Query;

namespace Ignyte.MOTB.BusinessLayer.GroupUserInvites;

public partial class ReadOnlyGroupUserInviteListTotalCount
{
    [Fetch]
    private void Fetch(GroupUserInviteListQueryPageObjectCriteria criteria, [Inject] IGroupUserInviteDal dal)
    {
        if (criteria.GroupUserInviteListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.GroupUserInviteListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IGroupUserInviteDal dal)
    {
        var myData = JsonSerializer.Deserialize<GroupUserInviteListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
