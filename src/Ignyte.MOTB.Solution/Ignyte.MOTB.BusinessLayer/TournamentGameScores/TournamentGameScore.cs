using Csla;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.TournamentGameScores
{
    [Serializable]
    public partial class TournamentGameScore : BusinessBase<TournamentGameScore>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> Team1NameProperty = RegisterProperty<string>(c => c.Team1Name);

        [Required]
        public string Team1Name
        {
            get => GetProperty(Team1NameProperty);
            set => SetProperty(Team1NameProperty, value);
        }

        public static readonly PropertyInfo<string> Team2NameProperty = RegisterProperty<string>(c => c.Team2Name);

        [Required]
        public string Team2Name
        {
            get => GetProperty(Team2NameProperty);
            set => SetProperty(Team2NameProperty, value);
        }

        public static readonly PropertyInfo<int> Team1ScoreProperty = RegisterProperty<int>(c => c.Team1Score);
        public int Team1Score
        {
            get => GetProperty(Team1ScoreProperty);
            set => SetProperty(Team1ScoreProperty, value);
        }

        public static readonly PropertyInfo<int> Team2ScoreProperty = RegisterProperty<int>(c => c.Team2Score);
        public int Team2Score
        {
            get => GetProperty(Team2ScoreProperty);
            set => SetProperty(Team2ScoreProperty, value);
        }

        public static readonly PropertyInfo<Guid> TournamentKeyProperty = RegisterProperty<Guid>(c => c.TournamentKey);

        public Guid? TournamentKey
        {
            get => GetProperty(TournamentKeyProperty);
            set => SetProperty(TournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName);

        [Required]
        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            set => SetProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateLastUpdatedProperty = RegisterProperty<DateTime>(c => c.DateLastUpdated);

        [Required]
        public DateTime DateLastUpdated
        {
            get => GetProperty(DateLastUpdatedProperty);
            set => SetProperty(DateLastUpdatedProperty, value);
        }
    }
}
