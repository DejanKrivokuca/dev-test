using Csla;
using Ignyte.MOTB.BusinessLayer.PaymentRecords;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.PaymentRecords;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    [Serializable]
    public class PaymentRecordListForGroup() : BusinessListBase<PaymentRecordList, PaymentRecord>
    {
        [Fetch]
        private async Task FetchPaymentRecordByGroupId(Guid groupId, 
            [Inject] IPaymentRecordDal dal, 
            [Inject] IChildDataPortal<PaymentRecord> portal)
        {
            using (LoadListMode)
            {
                var list = await dal.FetchByGroupId(groupId);
                foreach (var item in list)
                {
                    if (item != null)
                    {
                        Add(portal.FetchChild(item));
                    }
                }
            }
        }
    }
}
