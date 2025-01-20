using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Leaderboards.Model;

public class LeaderboardListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<LeaderboardDTO> LeaderboardList { get; set; } = [];
}