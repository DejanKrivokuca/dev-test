using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds
{
    public class LeaderboardRecordPerRoundDTO: BaseDTO
    {
        public Guid Key { get; set; }
        public Guid? LeaderboardKey { get; set; }
        public int Round { get; set; }
        public int Points { get; set; }
        public int Position { get; set; }
        public int PossiblePoints { get; set; }
    }
}