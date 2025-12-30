using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.PaymentRecords;

namespace Ignyte.MOTB.BusinessLayer.PaymentRecords;

public partial class PaymentRecord
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
    }

    [FetchChild]
    private void FetchChild
        (PaymentRecordDTO data)
    {
        Key = data.Key;
        TIdentityUserId = data.TIdentityUserId;
        TGroupKey = data.TGroupKey;
        TTournamentKey = data.TTournamentKey;
        TGroupToTournamentKey = data.TGroupToTournamentKey; // NEW
        GTT_TTournamentKey = data.GTT_TTournamentKey; // NEW
        GTT_TGameTypeKey = data.GTT_TGameTypeKey; // NEW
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

    [Fetch]
    private void Fetch(Guid key, [Inject] IPaymentRecordDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] IPaymentRecordDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new PaymentRecordDTO()
            {
                TIdentityUserId = TIdentityUserId,
                TGroupKey = TGroupKey,
                TTournamentKey = TTournamentKey,
                TGroupToTournamentKey = TGroupToTournamentKey,
                TStripePlanKey = TStripePlanKey,
                PaymentType = PaymentType,
                StripeId = StripeId,
                StripeStatus = StripeStatus,
                StripeAmount = StripeAmount,
                WasSuccess = WasSuccess,
                DateTimePurchased = DateTimePurchased,
                SubscriptionValidTo = SubscriptionValidTo,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] IPaymentRecordDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new PaymentRecordDTO()
            {
                Key = Key!.Value,
                TIdentityUserId = TIdentityUserId,
                TGroupKey = TGroupKey,
                TTournamentKey = TTournamentKey,
                TGroupToTournamentKey = TGroupToTournamentKey,
                TStripePlanKey = TStripePlanKey,
                PaymentType = PaymentType,
                StripeId = StripeId,
                StripeStatus = StripeStatus,
                StripeAmount = StripeAmount,
                WasSuccess = WasSuccess,
                DateTimePurchased = DateTimePurchased,
                SubscriptionValidTo = SubscriptionValidTo,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] IPaymentRecordDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] IPaymentRecordDal dal)
    {
        dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] IPaymentRecordDal dal)
    {
        using (BypassPropertyChecks)
        {
            if (Key is not null) await dal.DeleteAsync(Key.Value);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] IPaymentRecordDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new PaymentRecordDTO()
            {
                Key = Key!.Value,
                TIdentityUserId = TIdentityUserId,
                TGroupKey = TGroupKey,
                TTournamentKey = TTournamentKey,
                TGroupToTournamentKey = TGroupToTournamentKey,
                TStripePlanKey = TStripePlanKey,
                PaymentType = PaymentType,
                StripeId = StripeId,
                StripeStatus = StripeStatus,
                StripeAmount = StripeAmount,
                WasSuccess = WasSuccess,
                DateTimePurchased = DateTimePurchased,
                SubscriptionValidTo = SubscriptionValidTo,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}
