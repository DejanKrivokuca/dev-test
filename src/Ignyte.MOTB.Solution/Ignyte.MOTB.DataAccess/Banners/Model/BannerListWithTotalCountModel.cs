using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Banners.Model;

public class BannerListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<BannerDTO> BannerList { get; set; } = [];


}

