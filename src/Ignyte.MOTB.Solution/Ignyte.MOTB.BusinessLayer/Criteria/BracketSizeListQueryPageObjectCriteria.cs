using Csla;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.DataAccess.BracketSizes.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class BracketSizeListQueryPageObjectCriteria : CriteriaBase<BracketSizeListQueryPageObjectCriteria>
{
    public BracketSizeListQueryPageObject? BracketSizeListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public BracketSizeListQueryPageObjectCriteria()
    { }

    public BracketSizeListQueryPageObjectCriteria(BracketSizeListQueryPageObject bracketSizeListQueryPageObject)
    {
        BracketSizeListQueryPageObject = bracketSizeListQueryPageObject ?? throw new ArgumentNullException(nameof(bracketSizeListQueryPageObject)); ;
    }
}
