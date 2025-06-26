using Csla;
using Ignyte.MOTB.DataAccess.Banners.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class BannerListQueryPageObjectCriteria : CriteriaBase<BannerListQueryPageObjectCriteria>
{
    public BannerListQueryPageObject? BannerListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public BannerListQueryPageObjectCriteria()
    { }

    public BannerListQueryPageObjectCriteria(BannerListQueryPageObject bannerListQueryPageObject)
    {
        BannerListQueryPageObject = bannerListQueryPageObject ?? throw new ArgumentNullException(nameof(bannerListQueryPageObject)); ;
    }
}
