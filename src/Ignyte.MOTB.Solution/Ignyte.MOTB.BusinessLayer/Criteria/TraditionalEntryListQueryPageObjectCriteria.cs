using Csla;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class TraditionalEntryListQueryPageObjectCriteria : CriteriaBase<TraditionalEntryListQueryPageObjectCriteria>
{
    public TraditionalEntryListQueryPageObject? TraditionalEntryListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public TraditionalEntryListQueryPageObjectCriteria()
    { }

    public TraditionalEntryListQueryPageObjectCriteria(TraditionalEntryListQueryPageObject traditionalEntryListQueryPageObject)
    {
        TraditionalEntryListQueryPageObject = traditionalEntryListQueryPageObject ?? throw new ArgumentNullException(nameof(traditionalEntryListQueryPageObject)); ;
    }
}
