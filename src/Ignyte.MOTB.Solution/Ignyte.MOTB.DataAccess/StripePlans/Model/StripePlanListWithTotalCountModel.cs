using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.StripePlans.Model;

public class StripePlanListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<StripePlanDTO> StripePlanList { get; set; } = [];


}

