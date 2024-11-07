using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.BracketSizes.Model;

public class BracketSizeListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<BracketSizeDTO> BracketSizeList { get; set; } = [];
}

