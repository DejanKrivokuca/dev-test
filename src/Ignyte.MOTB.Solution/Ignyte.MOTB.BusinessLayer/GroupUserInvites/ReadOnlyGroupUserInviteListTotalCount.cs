using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.GroupUserInvites
{
    [Serializable]
    public partial class ReadOnlyGroupUserInviteListTotalCount() : ReadOnlyBase<ReadOnlyGroupUserInviteListTotalCount>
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

