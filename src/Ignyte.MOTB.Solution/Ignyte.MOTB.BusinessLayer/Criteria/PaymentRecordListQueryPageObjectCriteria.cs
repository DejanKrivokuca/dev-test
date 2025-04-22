using Csla;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class PaymentRecordListQueryPageObjectCriteria : CriteriaBase<PaymentRecordListQueryPageObjectCriteria>
{
    public PaymentRecordListQueryPageObject? PaymentRecordListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public PaymentRecordListQueryPageObjectCriteria()
    { }

    public PaymentRecordListQueryPageObjectCriteria(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject)
    {
        PaymentRecordListQueryPageObject = paymentRecordListQueryPageObject ?? throw new ArgumentNullException(nameof(paymentRecordListQueryPageObject)); ;
    }
}
