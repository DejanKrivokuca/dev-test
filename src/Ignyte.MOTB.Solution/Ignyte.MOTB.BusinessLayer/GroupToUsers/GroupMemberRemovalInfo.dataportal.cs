using Csla;
using Ignyte.MOTB.DataAccess.GroupToUsers;

namespace Ignyte.MOTB.BusinessLayer.GroupToUsers
{
    public partial class GroupMemberRemovalInfo
    {
        [Fetch]
        private async Task Fetch(Guid groupKey, Guid userId, [Inject] IGroupToUserDal dal)
        {
            var data = await dal.GetMemberRemovalInfoAsync(groupKey, userId);
            TraditionalEntryCount = data.TraditionalEntryCount;
            FantasyEntryCount = data.FantasyEntryCount;
            RandomPickEntryCount = data.RandomPickEntryCount;
            LeaderboardRecordCount = data.LeaderboardRecordCount;
            InviteCount = data.InviteCount;
        }
    }
}
