using Csla;
using System.Runtime.Serialization;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboards
{
    [Serializable]
    public partial class ReadOnlyGroupListLeaderboardTotalCount() : ReadOnlyBase<ReadOnlyGroupListLeaderboardTotalCount>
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
