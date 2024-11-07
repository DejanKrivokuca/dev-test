using System.Runtime.Serialization;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.TournamentToTeams
{
    [Serializable]
    public partial class ReadOnlyTournamentToTeamListTotalCount() : ReadOnlyBase<ReadOnlyTournamentToTeamListTotalCount>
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

