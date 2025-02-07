using Csla;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class FakeUserListQueryPageObjectCriteria : CriteriaBase<FakeUserListQueryPageObjectCriteria>
{
    public FakeUserListQueryPageObject? FakeUserListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public FakeUserListQueryPageObjectCriteria()
    { }

    public FakeUserListQueryPageObjectCriteria(FakeUserListQueryPageObject fakeUserListQueryPageObject)
    {
        FakeUserListQueryPageObject = fakeUserListQueryPageObject ?? throw new ArgumentNullException(nameof(fakeUserListQueryPageObject)); ;
    }
}
