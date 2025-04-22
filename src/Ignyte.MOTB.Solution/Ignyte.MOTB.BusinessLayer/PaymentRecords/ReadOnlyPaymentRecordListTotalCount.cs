using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.PaymentRecords
{
    [Serializable]
    public partial class ReadOnlyPaymentRecordListTotalCount() : ReadOnlyBase<ReadOnlyPaymentRecordListTotalCount>
    {

        public static readonly PropertyInfo<int> TotalCountProperty = RegisterProperty<int>(c => c.TotalCount);

        [DataMember]
        public int TotalCount
        {
            get => GetProperty(TotalCountProperty);
            private set => LoadProperty(TotalCountProperty, value);
        }
    }
}

