using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.StripePlans;

namespace Ignyte.MOTB.BusinessLayer.StripePlans;

public partial class StripePlan
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
    }

    [FetchChild]
    private void FetchChild
        (StripePlanDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        Description = data.Description;
        StripeKey = data.StripeKey;
        IsSubscription = data.IsSubscription;
        IsSinglePayment = data.IsSinglePayment;
        IsActive = data.IsActive;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] IStripePlanDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] IStripePlanDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new StripePlanDTO()
            {
                Name = Name,
                Description = Description,
                StripeKey = StripeKey,
                IsSubscription = IsSubscription,
                IsSinglePayment = IsSinglePayment,
                IsActive = IsActive,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] IStripePlanDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new StripePlanDTO()
            {
                Key = Key,
                Name = Name,
                Description = Description,
                StripeKey = StripeKey,
                IsSubscription = IsSubscription,
                IsSinglePayment = IsSinglePayment,
                IsActive = IsActive,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] IStripePlanDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] IStripePlanDal dal)
    {
        dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] IStripePlanDal dal)
    {
        using (BypassPropertyChecks)
        {
            await dal.DeleteAsync(Key);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] IStripePlanDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new StripePlanDTO()
            {
                Key = Key,
                Name = Name,
                Description = Description,
                StripeKey = StripeKey,
                IsSubscription = IsSubscription,
                IsSinglePayment = IsSinglePayment,
                IsActive = IsActive,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}
