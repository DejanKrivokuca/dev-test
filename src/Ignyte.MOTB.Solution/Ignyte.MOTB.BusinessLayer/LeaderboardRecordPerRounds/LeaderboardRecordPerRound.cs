using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.LeaderboardRecordPerRounds
{
    [Serializable]
    public partial class LeaderboardRecordPerRound : BusinessBase<LeaderboardRecordPerRound>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> LeaderboardKeyProperty = RegisterProperty<Guid>(c => c.LeaderboardKey);

        public Guid? LeaderboardKey
        {
            get => GetProperty(LeaderboardKeyProperty);
            set => SetProperty(LeaderboardKeyProperty, value);
        }

        public static readonly PropertyInfo<int> RoundProperty = RegisterProperty<int>(c => c.Round);
        public int Round
        {
            get => GetProperty(RoundProperty);
            set => SetProperty(RoundProperty, value);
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

        public static readonly PropertyInfo<int> PossiblePointsProperty = RegisterProperty<int>(c => c.PossiblePoints, friendlyName: "Possible points");
        public int PossiblePoints
        {
            get => GetProperty(PossiblePointsProperty);
            set => SetProperty(PossiblePointsProperty, value);
        }

        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}
