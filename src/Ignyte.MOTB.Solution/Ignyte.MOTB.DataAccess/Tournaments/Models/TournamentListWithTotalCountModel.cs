using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Tournaments.Models;

public class TournamentListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<TournamentDTO> TournamentList { get; set; } = [];
}
