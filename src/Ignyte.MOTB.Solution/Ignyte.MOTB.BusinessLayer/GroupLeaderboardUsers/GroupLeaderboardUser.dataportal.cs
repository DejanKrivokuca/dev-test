using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.GroupLeaderboardUsers;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboardUsers
{
    public partial class GroupLeaderboardUser
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
        }

        [FetchChild]
        private void Fetch(GroupLeaderboardUserDTO data)
        {
            TIdentityUserId = data.TIdentityUserId;
            Username = data.Username;
            TotalPoints = data.TotalPoints;
            GroupKey = data.GroupKey;
        }

    }
}
