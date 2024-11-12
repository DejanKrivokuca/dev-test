using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    [Serializable]
    public partial class ReadOnlyUserListTotalCount() : ReadOnlyBase<ReadOnlyUserListTotalCount>
    {

        public static readonly PropertyInfo<int> TotalCountProperty = RegisterProperty<int>(c => c.TotalCount, friendlyName: "Total count");

        [DataMember]
        public int TotalCount
        {
            get => GetProperty(TotalCountProperty);
            private set => LoadProperty(TotalCountProperty, value);
        }
    }
}
