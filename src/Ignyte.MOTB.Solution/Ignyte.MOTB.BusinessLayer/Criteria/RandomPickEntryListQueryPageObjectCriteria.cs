using Csla;
using Ignyte.MOTB.DataAccess.RandomPickEntries.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class RandomPickEntryListQueryPageObjectCriteria : CriteriaBase<RandomPickEntryListQueryPageObjectCriteria>
{
    public RandomPickEntryListQueryPageObject? RandomPickEntryListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public RandomPickEntryListQueryPageObjectCriteria()
    { }

    public RandomPickEntryListQueryPageObjectCriteria(RandomPickEntryListQueryPageObject randomPickEntryListQueryPageObject)
    {
        RandomPickEntryListQueryPageObject = randomPickEntryListQueryPageObject ?? throw new ArgumentNullException(nameof(randomPickEntryListQueryPageObject)); ;
    }
}
