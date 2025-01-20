using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards
{
    [Serializable]
    public partial class ReadOnlyLeaderboardListTotalCount() : ReadOnlyBase<ReadOnlyLeaderboardListTotalCount>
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