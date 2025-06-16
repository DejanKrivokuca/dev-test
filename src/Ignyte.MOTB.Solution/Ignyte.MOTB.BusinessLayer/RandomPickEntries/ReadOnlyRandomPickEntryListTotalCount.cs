using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.RandomPickEntries
{
    [Serializable]
    public partial class ReadOnlyRandomPickEntryListTotalCount() : ReadOnlyBase<ReadOnlyRandomPickEntryListTotalCount>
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

