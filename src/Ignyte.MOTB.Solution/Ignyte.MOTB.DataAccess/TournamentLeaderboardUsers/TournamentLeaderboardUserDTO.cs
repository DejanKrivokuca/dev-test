using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.TournamentLeaderboardUsers
{
    public class TournamentLeaderboardUserDTO : BaseDTO
    {
        public Guid TIdentityUserId { get; set; }
        public string Username { get; set; } = "";
        public int TotalPoints { get; set; } = 0;
        public Guid TournamentKey { get; set; }
    }
}
