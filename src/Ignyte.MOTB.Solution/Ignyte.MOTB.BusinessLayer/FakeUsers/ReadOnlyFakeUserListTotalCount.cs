using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.FakeUsers
{
    [Serializable]
    public partial class ReadOnlyFakeUserListTotalCount() : ReadOnlyBase<ReadOnlyFakeUserListTotalCount>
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

