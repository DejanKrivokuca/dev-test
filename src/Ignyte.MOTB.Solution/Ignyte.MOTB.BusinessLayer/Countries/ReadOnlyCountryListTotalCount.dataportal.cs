using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Countries;
using Ignyte.MOTB.DataAccess.Countries.Query;

namespace Ignyte.MOTB.BusinessLayer.Countries;

public partial class ReadOnlyCountryListTotalCount
{
    [Fetch]
    private void Fetch(CountryListQueryPageObjectCriteria criteria, [Inject] ICountryDal dal)
    {
        if (criteria.CountryListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.CountryListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] ICountryDal dal)
    {
        var myData = JsonSerializer.Deserialize<CountryListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}