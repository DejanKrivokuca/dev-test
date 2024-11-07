using System.Diagnostics;
using System.Runtime.Serialization;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    [Serializable]
    public partial class TournamentListTotalCount : ReadOnlyBase<TournamentListTotalCount>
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
