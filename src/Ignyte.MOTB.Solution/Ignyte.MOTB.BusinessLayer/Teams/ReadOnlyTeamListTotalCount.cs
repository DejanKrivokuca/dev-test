using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Teams
{
    [Serializable]
    public partial class ReadOnlyTeamListTotalCount() : ReadOnlyBase<ReadOnlyTeamListTotalCount>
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

