using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.LeaderboardRecordPerRounds
{
    [Serializable]
    public partial class ReadOnlyLeaderboardRecordPerRoundInfo : ReadOnlyBase<ReadOnlyLeaderboardRecordPerRoundInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TLeaderboardRecordKeyProperty = RegisterProperty<Guid>(c => c.TLeaderboardRecordKey);
        [Required]
        public Guid TLeaderboardRecordKey
        {
            get => GetProperty(TLeaderboardRecordKeyProperty);
            private set => LoadProperty(TLeaderboardRecordKeyProperty, value);
        }

        public static readonly PropertyInfo<int> RoundProperty = RegisterProperty<int>(c => c.Round);
        public int Round
        {
            get => GetProperty(RoundProperty);
            private set => LoadProperty(RoundProperty, value);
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
            private set => LoadProperty(PositionProperty, value);
        }

        public static readonly PropertyInfo<int> PossiblePointsProperty = RegisterProperty<int>(c => c.PossiblePoints);
        public int PossiblePoints
        {
            get => GetProperty(PossiblePointsProperty);
            private set => LoadProperty(PossiblePointsProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateLastUpdatedProperty = RegisterProperty<DateTime>(c => c.DateLastUpdated);
        [Required]
        public DateTime DateLastUpdated
        {
            get => GetProperty(DateLastUpdatedProperty);
            private set => LoadProperty(DateLastUpdatedProperty, value);
        }



    }
}

