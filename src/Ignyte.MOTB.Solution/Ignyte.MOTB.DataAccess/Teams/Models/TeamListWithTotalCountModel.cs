using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Teams.Models;

public class TeamListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<TeamDTO> TeamList { get; set; } = [];


}

