using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards
{
    [Serializable]
    public partial class LeaderboardTournamentYear : BusinessBase<LeaderboardTournamentYear>
    {
        public static readonly PropertyInfo<int> TournamentYearProperty = RegisterProperty<int>(c => c.TournamentYear);

        public int TournamentYear
        {
            get => GetProperty(TournamentYearProperty);
            set => SetProperty(TournamentYearProperty, value);
        }
    }
}
