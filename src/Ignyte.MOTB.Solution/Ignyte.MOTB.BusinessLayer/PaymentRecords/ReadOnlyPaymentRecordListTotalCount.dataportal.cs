using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;

namespace Ignyte.MOTB.BusinessLayer.PaymentRecords;

public partial class ReadOnlyPaymentRecordListTotalCount
{
    [Fetch]
    private void Fetch(PaymentRecordListQueryPageObjectCriteria criteria, [Inject] IPaymentRecordDal dal)
    {
        if (criteria.PaymentRecordListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.PaymentRecordListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IPaymentRecordDal dal)
    {
        var myData = JsonSerializer.Deserialize<PaymentRecordListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
