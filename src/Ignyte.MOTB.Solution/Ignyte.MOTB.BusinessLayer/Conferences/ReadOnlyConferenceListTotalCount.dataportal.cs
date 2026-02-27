using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Conferences;
using Ignyte.MOTB.DataAccess.Conferences.Query;

namespace Ignyte.MOTB.BusinessLayer.Conferences;

public partial class ReadOnlyConferenceListTotalCount
{
    [Fetch]
    private void Fetch(ConferenceListQueryPageObjectCriteria criteria, [Inject] IConferenceDal dal)
    {
        if (criteria.ConferenceListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.ConferenceListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IConferenceDal dal)
    {
        var myData = JsonSerializer.Deserialize<ConferenceListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
