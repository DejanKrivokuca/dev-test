using Csla;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboards
{
    [Serializable]
    public partial class GroupLeaderboard : BusinessBase<GroupLeaderboard>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<int> NameLengthProperty = RegisterProperty<int>(nameof(NameLength));
        public int NameLength
        {
            get => GetProperty(NameLengthProperty);
            set => SetProperty(NameLengthProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPublicProperty = RegisterProperty<bool>(c => c.IsPublic);

        public bool? IsPublic
        {
            get => GetProperty(IsPublicProperty);
            set => SetProperty(IsPublicProperty, value);
        }

        public static readonly PropertyInfo<int> PlayersProperty = RegisterProperty<int>(c => c.Players);

        public int Players
        {
            get => GetProperty(PlayersProperty);
            set => SetProperty(PlayersProperty, value);
        }

        public static readonly PropertyInfo<decimal> AvgPointsProperty = RegisterProperty<decimal>(c => c.AvgPoints);

        public decimal AvgPoints
        {
            get => GetProperty(AvgPointsProperty);
            set => SetProperty(AvgPointsProperty, value);
        }
    }
}
