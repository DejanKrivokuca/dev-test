using Csla;
using Ignyte.MOTB.DataAccess.FantasyEntries.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class FantasyEntryListQueryPageObjectCriteria : CriteriaBase<FantasyEntryListQueryPageObjectCriteria>
{
    public FantasyEntryListQueryPageObject? FantasyEntryListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public FantasyEntryListQueryPageObjectCriteria()
    { }

    public FantasyEntryListQueryPageObjectCriteria(FantasyEntryListQueryPageObject fantasyEntryListQueryPageObject)
    {
        FantasyEntryListQueryPageObject = fantasyEntryListQueryPageObject ?? throw new ArgumentNullException(nameof(fantasyEntryListQueryPageObject)); ;
    }
}
