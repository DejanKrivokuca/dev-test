using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards
{
    [Serializable]
    public partial class Leaderboard : BusinessBase<Leaderboard>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> EntryNameProperty = RegisterProperty<string>(c => c.EntryName, friendlyName:"Entry name");

        [Required]
        public string EntryName
        {
            get => GetProperty(EntryNameProperty);
            set => SetProperty(EntryNameProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName, friendlyName:"Tournament name");

        [Required]
        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            set => SetProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<Guid> TournamentKeyProperty = RegisterProperty<Guid>(c => c.TournamentKey);

        public Guid? TournamentKey
        {
            get => GetProperty(TournamentKeyProperty);
            set => SetProperty(TournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<string> YearProperty = RegisterProperty<string>(c => c.Year);
        public string Year
        {
            get => GetProperty(YearProperty);
            set => SetProperty(YearProperty, value);
        }

        public static readonly PropertyInfo<string> UsernameProperty = RegisterProperty<string>(c => c.Username);
        public string Username
        {
            get => GetProperty(UsernameProperty);
            set => SetProperty(UsernameProperty, value);
        }

        public static readonly PropertyInfo<int> PointsProperty = RegisterProperty<int>(c => c.Points);
        public int Points
        {
            get => GetProperty(PointsProperty);
            set => SetProperty(PointsProperty, value);
        }

        public static readonly PropertyInfo<int> PositionProperty = RegisterProperty<int>(c => c.Position);
        public int Position
        {
            get => GetProperty(PositionProperty);
            set => SetProperty(PositionProperty, value);
        }

        public static readonly PropertyInfo<int> PossiblePointsProperty = RegisterProperty<int>(c => c.PossiblePoints, friendlyName:"Possible points");
        public int PossiblePoints
        {
            get => GetProperty(PossiblePointsProperty);
            set => SetProperty(PossiblePointsProperty, value);
        }

        public static readonly PropertyInfo<string> GameTypeProperty = RegisterProperty<string>(c => c.GameType, friendlyName:"Game type");

        [Required]
        public string GameType
        {
            get => GetProperty(GameTypeProperty);
            set => SetProperty(GameTypeProperty, value);
        }

        public static readonly PropertyInfo<string> SportProperty = RegisterProperty<string>(c => c.Sport);

        [Required]
        public string Sport
        {
            get => GetProperty(SportProperty);
            set => SetProperty(SportProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TraditionalEntryKeyProperty = RegisterProperty<Guid?>(c => c.TraditionalEntryKey);
        public Guid? TraditionalEntryKey
        {
            get => GetProperty(TraditionalEntryKeyProperty);
            set => SetProperty(TraditionalEntryKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> FantasyEntryKeyProperty = RegisterProperty<Guid?>(c => c.FantasyEntryKey);
        public Guid? FantasyEntryKey
        {
            get => GetProperty(FantasyEntryKeyProperty);
            set => SetProperty(FantasyEntryKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> RandomPickEntryKeyProperty = RegisterProperty<Guid?>(c => c.RandomPickEntryKey);
        public Guid? RandomPickEntryKey
        {
            get => GetProperty(RandomPickEntryKeyProperty);
            set => SetProperty(RandomPickEntryKeyProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> EntryEndDateTimeProperty = RegisterProperty<DateTime?>(c => c.EntryEndDateTime);
        public DateTime? EntryEndDateTime
        {
            get => GetProperty(EntryEndDateTimeProperty);
            set => SetProperty(EntryEndDateTimeProperty, value);
        }

        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}
