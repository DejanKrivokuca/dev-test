using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Model;

public class LeaderboardRecordPerRoundListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<LeaderboardRecordPerRoundDTO> LeaderboardRecordPerRoundList { get; set; } = [];
}