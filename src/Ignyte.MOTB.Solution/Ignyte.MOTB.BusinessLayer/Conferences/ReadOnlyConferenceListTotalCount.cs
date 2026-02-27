using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Conferences
{
    [Serializable]
    public partial class ReadOnlyConferenceListTotalCount() : ReadOnlyBase<ReadOnlyConferenceListTotalCount>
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
