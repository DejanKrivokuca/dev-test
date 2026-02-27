using Csla;
using Ignyte.MOTB.DataAccess.Conferences.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class ConferenceListQueryPageObjectCriteria : CriteriaBase<ConferenceListQueryPageObjectCriteria>
{
    public ConferenceListQueryPageObject? ConferenceListQueryPageObject { get; private set; }

    public ConferenceListQueryPageObjectCriteria()
    { }

    public ConferenceListQueryPageObjectCriteria(ConferenceListQueryPageObject conferenceListQueryPageObject)
    {
        ConferenceListQueryPageObject = conferenceListQueryPageObject ?? throw new ArgumentNullException(nameof(conferenceListQueryPageObject));
    }
}
