using Csla;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Commands
{
    /// <summary>
    /// Command to delete a single user by ID
    /// </summary>
    [Serializable]
    public class DeleteSingleUser : CommandBase<DeleteSingleUser>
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

            // Perform deep deletion with all related data
            // deleteOwnedGroups: true will delete groups owned by this user
            Success = await userDal.DeleteAsync(UserId, deleteOwnedGroups: true);
        }
    }
}
