using Csla;
using Ignyte.MOTB.DataAccess.Brackets.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class BracketListQueryPageObjectCriteria : CriteriaBase<BracketListQueryPageObjectCriteria>
{
    public BracketListQueryPageObject? BracketListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public BracketListQueryPageObjectCriteria()
    { }

    public BracketListQueryPageObjectCriteria(BracketListQueryPageObject bracketListQueryPageObject)
    {
        BracketListQueryPageObject = bracketListQueryPageObject ?? throw new ArgumentNullException(nameof(bracketListQueryPageObject)); ;
    }
}
