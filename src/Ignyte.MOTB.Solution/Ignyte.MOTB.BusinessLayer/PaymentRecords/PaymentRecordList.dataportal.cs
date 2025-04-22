using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;

namespace Ignyte.MOTB.BusinessLayer.PaymentRecords
{
    [Serializable]
    public class PaymentRecordList() : BusinessListBase<PaymentRecordList, PaymentRecord>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IPaymentRecordDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IPaymentRecordDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<PaymentRecord>();
                List<PaymentRecordDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(PaymentRecordListQueryPageObjectCriteria criteria, [Inject] IPaymentRecordDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<PaymentRecord>();
                if (criteria.PaymentRecordListQueryPageObject == null) return;
                var paymentRecordListWithTotalCountModel = dal.FetchPaged(criteria.PaymentRecordListQueryPageObject);

                foreach (var item in paymentRecordListWithTotalCountModel.PaymentRecordList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IPaymentRecordDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<PaymentRecord>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<PaymentRecordListQueryPageObject>(jsonData);
                if (myData == null) return;
                var paymentRecordListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in paymentRecordListWithTotalCountModel.PaymentRecordList)
                    Add(portal.FetchChild(item));
            }
        }

        [Update]
        private void Update()
        {
            using (LoadListMode)
            {
                Child_Update();
            }
        }
    }
}

