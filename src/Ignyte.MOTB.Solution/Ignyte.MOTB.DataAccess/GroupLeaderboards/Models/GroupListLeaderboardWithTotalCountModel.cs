using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupLeaderboards.Models;

public class GroupListLeaderboardWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<GroupLeaderboardDTO> GroupList { get; set; } = [];
}
