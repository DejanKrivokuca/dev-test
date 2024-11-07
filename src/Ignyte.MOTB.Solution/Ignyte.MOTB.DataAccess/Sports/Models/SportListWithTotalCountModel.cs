using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Sports.Model;

public class SportListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<SportDTO> SportList { get; set; } = [];
}

