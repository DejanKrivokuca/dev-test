using Csla;
using Ignyte.MOTB.DataAccess.PaymentRecords;

namespace Ignyte.MOTB.BusinessLayer.PaymentRecords;

public partial class ReadOnlyPaymentRecordInfo
{
    [FetchChild]
    private void Fetch(PaymentRecordDTO data)
    {
        Key = data.Key;
        TIdentityUserId = data.TIdentityUserId;
        TGroupKey = data.TGroupKey;
        TTournamentKey = data.TTournamentKey;
        TStripePlanKey = data.TStripePlanKey;
        PaymentType = data.PaymentType;
        StripeId = data.StripeId;
        StripeStatus = data.StripeStatus;
        StripeAmount = data.StripeAmount;
        WasSuccess = data.WasSuccess;
        DateTimePurchased = data.DateTimePurchased;
        SubscriptionValidTo = data.SubscriptionValidTo;
        FullUserName = data.FullUserName;
        GroupName = data.GroupName;
        TournamentName = data.TournamentName;
    }
}
