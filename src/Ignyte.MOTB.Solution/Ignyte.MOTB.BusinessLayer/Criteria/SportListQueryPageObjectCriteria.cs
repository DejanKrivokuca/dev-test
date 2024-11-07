using Csla;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.DataAccess.Sports.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class SportListQueryPageObjectCriteria : CriteriaBase<SportListQueryPageObjectCriteria>
{
    public SportListQueryPageObject? SportListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public SportListQueryPageObjectCriteria()
    { }

    public SportListQueryPageObjectCriteria(SportListQueryPageObject sportListQueryPageObject)
    {
        SportListQueryPageObject = sportListQueryPageObject ?? throw new ArgumentNullException(nameof(sportListQueryPageObject)); ;
    }
}
