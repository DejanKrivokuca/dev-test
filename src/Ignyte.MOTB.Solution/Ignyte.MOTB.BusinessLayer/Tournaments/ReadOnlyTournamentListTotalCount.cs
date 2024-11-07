using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    [Serializable]
    public partial class ReadOnlyTournamentListTotalCount : ReadOnlyBase<ReadOnlyTournamentListTotalCount>
    {

        public static readonly PropertyInfo<int> TotalCountProperty = RegisterProperty<int>(c => c.TotalCount);

        [DataMember]
        public int TotalCount
        {
            get => GetProperty(TotalCountProperty);
            private set => LoadProperty(TotalCountProperty, value);
        }
        // Example of an additional property
    }
}
