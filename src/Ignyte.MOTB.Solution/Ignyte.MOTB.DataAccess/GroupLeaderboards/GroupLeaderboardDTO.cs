using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupLeaderboards
{
    public class GroupLeaderboardDTO : BaseDTO
    {
        public Guid? Key { get; set; }
        public string Name { get; set; } = "";
        public bool? IsPublic { get; set; }
        public int Players { get; set; } = 0;
        public decimal AvgPoints { get; set; } = 0;
        public bool IsOfficial { get; set; } = false;
    }
}
