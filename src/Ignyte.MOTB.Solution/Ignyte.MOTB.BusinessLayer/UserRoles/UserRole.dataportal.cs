using Csla;
using Ignyte.MOTB.DataAccess.UserRoles;

namespace Ignyte.MOTB.BusinessLayer.UserRoles
{
    public partial class UserRole
    {
        [Insert]
        async Task InsertAsync([Inject] IUserRoleDal dal)
        {
            using (BypassPropertyChecks)
            {
                UserRoleDTO userRole = new UserRoleDTO()
                {
                    RoleId = this.RoleId,
                    UserId = this.UserId,
                    RoleName = this.RoleName
                };

                await dal.InsertAsync(userRole);
            }
        }

        [Fetch]
        async Task FetchAsync(Guid userId, [Inject] IUserRoleDal dal)
        {
            UserRoleDTO db_userRole = await dal.FetchAsync(userId);

            using (BypassPropertyChecks)
            {
                RoleId = db_userRole.RoleId ?? Guid.Empty;
                UserId = db_userRole.UserId ?? Guid.Empty;
                RoleName = db_userRole.RoleName;
            }
            BusinessRules.CheckRules();
        }

        [Update]
        async Task UpdateAsync([Inject] IUserRoleDal dal)
        {
            UserRoleDTO userRoleDTO = new UserRoleDTO()
            {
                RoleId = this.RoleId,
                UserId = this.UserId,
                RoleName = this.RoleName
            };

            await dal.UpdateAsync(userRoleDTO);
        }

        [Delete]
        async Task DeleteAsync([Inject] IUserRoleDal dal)
        {
            await dal.DeleteAsyncByUserId(UserId);
        }
    }
}
