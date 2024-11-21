using Csla;

namespace Ignyte.MOTB.BusinessLayer.UserRoles
{
    [Serializable]
    public partial  class UserRole : BusinessBase<UserRole>
    {
        public static readonly PropertyInfo<Guid> RoleIdProperty = RegisterProperty<Guid>(c => c.RoleId);
        public Guid RoleId
        {
            get => GetProperty(RoleIdProperty);
            set => SetProperty(RoleIdProperty, value);
        }

        public static readonly PropertyInfo<Guid> UserIdProperty = RegisterProperty<Guid>(c => c.UserId);
        public Guid UserId
        {
            get => GetProperty(UserIdProperty);
            set => SetProperty(UserIdProperty, value);
        }

        public static readonly PropertyInfo<string> RoleNameProperty = RegisterProperty<string>(c => c.RoleName, friendlyName: "Role name");
        public string RoleName
        {
            get => GetProperty(RoleNameProperty);
            set => SetProperty(RoleNameProperty, value);
        }

        [RunLocal]
        [Create]
        internal void Create()
        {
            base.Child_Create();
        }
    }
}
