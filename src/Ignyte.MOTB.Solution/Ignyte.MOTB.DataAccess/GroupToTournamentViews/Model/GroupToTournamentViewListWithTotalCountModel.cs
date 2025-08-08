using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupToTournamentViews.Model;

public class GroupToTournamentViewListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<GroupToTournamentViewDTO> GroupToTournamentViewList { get; set; } = [];


}

