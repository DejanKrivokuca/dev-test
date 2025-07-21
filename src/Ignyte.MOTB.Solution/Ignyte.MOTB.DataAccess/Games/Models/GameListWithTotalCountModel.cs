using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Games.Model;

public class GameListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<GameDTO> GameList { get; set; } = [];


}

