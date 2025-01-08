using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.TraditionalEntries
{
    [Serializable]
    public partial class ReadOnlyTraditionalEntryListTotalCount() : ReadOnlyBase<ReadOnlyTraditionalEntryListTotalCount>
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

