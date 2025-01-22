using Csla;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class GroupUserInviteListQueryPageObjectCriteria : CriteriaBase<GroupUserInviteListQueryPageObjectCriteria>
{
    public GroupUserInviteListQueryPageObject? GroupUserInviteListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public GroupUserInviteListQueryPageObjectCriteria()
    { }

    public GroupUserInviteListQueryPageObjectCriteria(GroupUserInviteListQueryPageObject groupUserInviteListQueryPageObject)
    {
        GroupUserInviteListQueryPageObject = groupUserInviteListQueryPageObject ?? throw new ArgumentNullException(nameof(groupUserInviteListQueryPageObject)); ;
    }
}
