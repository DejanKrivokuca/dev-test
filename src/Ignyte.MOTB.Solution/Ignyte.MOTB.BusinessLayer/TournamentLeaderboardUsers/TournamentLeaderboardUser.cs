using Csla;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.TournamentLeaderboardUsers
{
    [Serializable]
    public partial class TournamentLeaderboardUser : BusinessBase<TournamentLeaderboardUser>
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

        public static readonly PropertyInfo<Guid> TournamentKeyProperty = RegisterProperty<Guid>(c => c.TournamentKey);

        public Guid? TournamentKey
        {
            get => GetProperty(TournamentKeyProperty);
            set => SetProperty(TournamentKeyProperty, value);
        }
    }
}
