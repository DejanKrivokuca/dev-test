using Csla;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Commands
{
    /// <summary>
    /// Command to unlock a locked-out user by clearing LockoutEnd and resetting AccessFailedCount
    /// </summary>
    [Serializable]
    public class UnlockUser : CommandBase<UnlockUser>
    {
        public static readonly PropertyInfo<Guid> UserIdProperty = RegisterProperty<Guid>(nameof(UserId));
        public Guid UserId
        {
            get => ReadProperty(UserIdProperty);
            private set => LoadProperty(UserIdProperty, value);
        }

        public static readonly PropertyInfo<bool> SuccessProperty = RegisterProperty<bool>(nameof(Success));
        public bool Success
        {
            get => ReadProperty(SuccessProperty);
            private set => LoadProperty(SuccessProperty, value);
        }

        [Execute]
        private async Task Execute(Guid userId, [Inject] IUserDal userDal)
        {
            UserId = userId;
            Success = await userDal.UnlockUserAsync(UserId);
        }
    }
}
