using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Brackets.Models;

public class BracketListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<BracketDTO> BracketList { get; set; } = [];
}

