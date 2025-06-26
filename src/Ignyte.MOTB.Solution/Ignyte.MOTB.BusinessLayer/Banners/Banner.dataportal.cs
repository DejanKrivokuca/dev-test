using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Banners;

namespace Ignyte.MOTB.BusinessLayer.Banners;

public partial class Banner
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
        // BusinessRules.AddRule(new InfoTextRule(TitleProperty, "Banner title (required)"));
        //BusinessRules.AddRule(new CheckCase(TitleProperty));
        //BusinessRules.AddRule(new NoZAllowed(TitleProperty));
        BusinessRules.AddRule(new LetterCountRule(TitleProperty, TitleLengthProperty));
    }

    [FetchChild]
    private void FetchChild
        (BannerDTO data)
    {
        Key = data.Key;
        Title = data.Title;
        Description = data.Description;
        ImageUrl = data.ImageUrl;
        ButtonText = data.ButtonText;
        ButtonUrl = data.ButtonUrl;
        IsActive = data.IsActive;
        ViewOrderIndex = data.ViewOrderIndex;
        LastUpdatedBy = data.LastUpdatedBy ?? string.Empty;
        CreatedBy = data.CreatedBy ?? string.Empty;
        CSSClass = data.CSSClass ?? string.Empty;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] IBannerDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] IBannerDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new BannerDTO()
            {
                Title = Title,
                Description = Description,
                ImageUrl = ImageUrl,
                ButtonText = ButtonText,
                ButtonUrl = ButtonUrl,
                IsActive = IsActive,
                ViewOrderIndex = ViewOrderIndex,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy,
                CSSClass = CSSClass
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] IBannerDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new BannerDTO()
            {
                Key = Key,
                Title = Title,
                Description = Description,
                ImageUrl = ImageUrl,
                ButtonText = ButtonText,
                ButtonUrl = ButtonUrl,
                IsActive = IsActive,
                ViewOrderIndex = ViewOrderIndex,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy,
                CSSClass = CSSClass
            };
            dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] IBannerDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] IBannerDal dal)
    {
        dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] IBannerDal dal)
    {
        using (BypassPropertyChecks)
        {
            if (Key is not null) await dal.DeleteAsync(Key.Value);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] IBannerDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new BannerDTO()
            {
                Key = Key,
                Title = Title,
                Description = Description,
                ImageUrl = ImageUrl,
                ButtonText = ButtonText,
                ButtonUrl = ButtonUrl,
                IsActive = IsActive,
                ViewOrderIndex = ViewOrderIndex,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy,
                CSSClass = CSSClass
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}
