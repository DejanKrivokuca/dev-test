using Csla;
using Ignyte.MOTB.DataAccess.Banners;

namespace Ignyte.MOTB.BusinessLayer.Banners;

public partial class ReadOnlyBannerInfo
{
    [FetchChild]
    private void Fetch(BannerDTO data)
    {
        Key = data.Key;
        Title = data.Title;
        Description = data.Description;
        IsActive = data.IsActive;
        ImageUrl = data.ImageUrl;
        ButtonText = data.ButtonText;
        ButtonUrl = data.ButtonUrl;
        ViewOrderIndex = data.ViewOrderIndex;
        CSSClass = data.CSSClass;
    }
}
