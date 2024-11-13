using Csla;
using Ignyte.MOTB.DataAccess.Countries.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class CountryListQueryPageObjectCriteria : CriteriaBase<CountryListQueryPageObjectCriteria>
{
    public CountryListQueryPageObject? CountryListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public CountryListQueryPageObjectCriteria()
    { }

    public CountryListQueryPageObjectCriteria(CountryListQueryPageObject countryListQueryPageObject)
    {
        CountryListQueryPageObject = countryListQueryPageObject ?? throw new ArgumentNullException(nameof(countryListQueryPageObject)); ;
    }
}