using Csla;
using Ignyte.MOTB.DataAccess.Entries.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class EntryListQueryPageObjectCriteria : CriteriaBase<EntryListQueryPageObjectCriteria>
{
    public EntryListQueryPageObject? EntryListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public EntryListQueryPageObjectCriteria()
    { }

    public EntryListQueryPageObjectCriteria(EntryListQueryPageObject entryListQueryPageObject)
    {
        EntryListQueryPageObject = entryListQueryPageObject ?? throw new ArgumentNullException(nameof(entryListQueryPageObject)); ;
    }
}
