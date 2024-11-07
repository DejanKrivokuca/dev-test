using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.TournamentToTeams.Model;

public class TournamentToTeamListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<TournamentToTeamDTO> TournamentToTeamList { get; set; } = [];
}

