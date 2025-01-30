using Ignyte.MOTB.DataAccess.GroupLeaderboardUsers;
using Ignyte.MOTB.DataAccess.Groups;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GroupLeaderboardUserDLGDal : IGroupLeaderboardUserDal
    {
        private ILogger<GroupLeaderboardUserDLGDal> _logger;

        public GroupLeaderboardUserDLGDal(ILogger<GroupLeaderboardUserDLGDal> logger)
        {
            _logger = logger;
        }

        public List<GroupLeaderboardUserDTO> FetchTopTenUsers(Guid groupId)
        {
            var result = TGroup.GroupLeaderbordUserStatistic(groupId);

            return result;
        }
    }
}
