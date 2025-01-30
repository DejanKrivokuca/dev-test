using Ignyte.MOTB.DataAccess.GroupLeaderboards.Models;
using Ignyte.MOTB.DataAccess.GroupLeaderboards.Query;

namespace Ignyte.MOTB.DataAccess.GroupLeaderboardUsers
{
    public interface IGroupLeaderboardUserDal
    {
        List<GroupLeaderboardUserDTO> FetchTopTenUsers(Guid groupId);
    }
}
