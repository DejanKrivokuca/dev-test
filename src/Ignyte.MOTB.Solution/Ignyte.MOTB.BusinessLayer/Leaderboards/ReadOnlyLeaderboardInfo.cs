using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards
{
    [Serializable]
    public partial class ReadOnlyLeaderboardInfo : ReadOnlyBase<ReadOnlyLeaderboardInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> EntryNameProperty = RegisterProperty<string>(c => c.EntryName, friendlyName:"Entry name");

        [Required]
        public string EntryName
        {
            get => GetProperty(EntryNameProperty);
            private set => LoadProperty(EntryNameProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName, friendlyName:"Tournament name");

        [Required]
        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            private set => LoadProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<string> YearProperty = RegisterProperty<string>(c => c.Year);
        public string Year
        {
            get => GetProperty(YearProperty);
            private set => LoadProperty(YearProperty, value);
        }

        public static readonly PropertyInfo<string> UsernameProperty = RegisterProperty<string>(c => c.Username);
        public string Username
        {
            get => GetProperty(UsernameProperty);
            private set => LoadProperty(UsernameProperty, value);
        }

        public static readonly PropertyInfo<int> PointsProperty = RegisterProperty<int>(c => c.Points);
        public int Points
        {
            get => GetProperty(PointsProperty);
            private set => LoadProperty(PointsProperty, value);
        }

        public static readonly PropertyInfo<int> PositionProperty = RegisterProperty<int>(c => c.Position);
        public int Position
        {
            get => GetProperty(PositionProperty);
            private set => LoadProperty(PointsProperty, value);
        }

        public static readonly PropertyInfo<int> PossiblePointsProperty = RegisterProperty<int>(c => c.PossiblePoints, friendlyName:"Possible points");
        public int PossiblePoints
        {
            get => GetProperty(PossiblePointsProperty);
            private set => LoadProperty(PossiblePointsProperty, value);
        }

        public static readonly PropertyInfo<string> GameTypeProperty = RegisterProperty<string>(c => c.GameType, friendlyName:"Game type");

        [Required]
        public string GameType
        {
            get => GetProperty(GameTypeProperty);
            private set => LoadProperty(GameTypeProperty, value);
        }

        public static readonly PropertyInfo<string> SportProperty = RegisterProperty<string>(c => c.Sport);

        [Required]
        public string Sport
        {
            get => GetProperty(SportProperty);
            private set => LoadProperty(SportProperty, value);
        }
    }
}
