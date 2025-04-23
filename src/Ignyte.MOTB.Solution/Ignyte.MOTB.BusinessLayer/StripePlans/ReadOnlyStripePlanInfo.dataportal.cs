using Csla;
using Ignyte.MOTB.DataAccess.StripePlans;

namespace Ignyte.MOTB.BusinessLayer.StripePlans;

public partial class ReadOnlyStripePlanInfo
{
    [FetchChild]
    private void Fetch(StripePlanDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        Description = data.Description;
        StripeKey = data.StripeKey;
        IsSubscription = data.IsSubscription;
        IsSinglePayment = data.IsSinglePayment;
        IsActive = data.IsActive;
    }
}
