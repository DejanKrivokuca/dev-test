using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupLeaderboardUsers
{
    public class GroupLeaderboardUserDTO : BaseDTO
    {
        public Guid TIdentityUserId { get; set; }
        public string Username { get; set; } = "";
        public int TotalPoints { get; set; } = 0;
        public Guid GroupKey { get; set; }
    }
}
