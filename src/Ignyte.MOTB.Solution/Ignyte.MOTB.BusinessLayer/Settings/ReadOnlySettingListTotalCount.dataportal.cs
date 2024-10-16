using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criterias;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.DataAccess.Settings.Query;

namespace Ignyte.MOTB.BusinessLayer.Settings;

public partial class ReadOnlySettingListTotalCount
{
    [Fetch]
    private void Fetch(SettingListQueryPageObjectCriteria criteria, [Inject] ISettingDal dal)
    {
        if (criteria.SettingListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.SettingListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] ISettingDal dal)
    {
        var myData = JsonSerializer.Deserialize<SettingListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}