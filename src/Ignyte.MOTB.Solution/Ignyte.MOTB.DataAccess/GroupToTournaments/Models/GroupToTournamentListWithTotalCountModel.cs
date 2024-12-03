using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments.Models;

public class GroupToTournamentListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<GroupToTournamentDTO> GroupToTournamentList { get; set; } = [];
}
