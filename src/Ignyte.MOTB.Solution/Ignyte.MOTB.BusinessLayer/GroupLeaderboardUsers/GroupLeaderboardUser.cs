using Csla;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboardUsers
{
    [Serializable]
    public partial class GroupLeaderboardUser : BusinessBase<GroupLeaderboardUser>
    {
        public static readonly PropertyInfo<Guid> TIdentityUserIdProperty = RegisterProperty<Guid>(c => c.TIdentityUserId);

        public Guid TIdentityUserId
        {
            get => GetProperty(TIdentityUserIdProperty);
            set => SetProperty(TIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<string> UsernameProperty = RegisterProperty<string>(c => c.Username);

        [Required]
        public string Username
        {
            get => GetProperty(UsernameProperty);
            set => SetProperty(UsernameProperty, value);
        }

        public static readonly PropertyInfo<int> TotalPointsProperty = RegisterProperty<int>(c => c.TotalPoints);
        public int TotalPoints
        {
            get => GetProperty(TotalPointsProperty);
            set => SetProperty(TotalPointsProperty, value);
        }

        public static readonly PropertyInfo<Guid> GroupKeyProperty = RegisterProperty<Guid>(c => c.GroupKey);

        public Guid? GroupKey
        {
            get => GetProperty(GroupKeyProperty);
            set => SetProperty(GroupKeyProperty, value);
        }
    }
}
