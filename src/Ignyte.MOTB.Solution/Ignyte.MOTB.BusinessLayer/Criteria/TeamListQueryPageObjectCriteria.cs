using Csla;
using Ignyte.MOTB.DataAccess.Teams.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class TeamListQueryPageObjectCriteria : CriteriaBase<TeamListQueryPageObjectCriteria>
{
    public TeamListQueryPageObject? TeamListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public TeamListQueryPageObjectCriteria()
    { }

    public TeamListQueryPageObjectCriteria(TeamListQueryPageObject teamListQueryPageObject)
    {
        TeamListQueryPageObject = teamListQueryPageObject ?? throw new ArgumentNullException(nameof(teamListQueryPageObject));;
    }
}
