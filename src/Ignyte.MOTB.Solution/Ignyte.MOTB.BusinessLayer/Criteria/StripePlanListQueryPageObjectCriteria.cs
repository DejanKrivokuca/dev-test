using Csla;
using Ignyte.MOTB.DataAccess.StripePlans.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class StripePlanListQueryPageObjectCriteria : CriteriaBase<StripePlanListQueryPageObjectCriteria>
{
    public StripePlanListQueryPageObject? StripePlanListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public StripePlanListQueryPageObjectCriteria()
    { }

    public StripePlanListQueryPageObjectCriteria(StripePlanListQueryPageObject stripePlanListQueryPageObject)
    {
        StripePlanListQueryPageObject = stripePlanListQueryPageObject ?? throw new ArgumentNullException(nameof(stripePlanListQueryPageObject)); ;
    }
}
