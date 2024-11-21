using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataLayer;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class UserRoleDLGDal : IUserRoleDal
    {
        public async Task<UserRoleDTO> InsertAsync(UserRoleDTO userRoleDTO)
        {
            if (userRoleDTO.UserId != Guid.Empty && userRoleDTO.RoleId != Guid.Empty)
            {
                TIdentityUserRole tIdentityUserRole = new TIdentityUserRole()
                {
                    RoleId = userRoleDTO.RoleId ?? Guid.Empty,
                    UserId = userRoleDTO.UserId ?? Guid.Empty,
                };

                await tIdentityUserRole.InsertAsync();

                return await Task.FromResult(userRoleDTO);
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        public async Task<UserRoleDTO> FetchAsync(Guid userId)
        {
            TIdentityUserRoles db_IdentityUserRoles = await TIdentityUserRole.SelectByFieldAsync("UserId", userId);

            if (db_IdentityUserRoles.Count == 1)
            {
                TIdentityRole db_IdentityRole = await TIdentityRole.SelectOneAsync(new TIdentityRolePrimaryKey(db_IdentityUserRoles[0].RoleId));

                UserRoleDTO userRole = new UserRoleDTO()
                {
                    RoleId = db_IdentityRole.Id,
                    UserId = userId,
                    RoleName = db_IdentityRole.Name
                };

                return userRole;
            }
            else if (db_IdentityUserRoles.Count == 0)
            {
                throw new DataNotFoundException($"Role not found for user with index {userId}");
            }
            else
            {
                throw new Exception($"Multiple roles found in database for user {userId}");
            }
        }

        public async Task<UserRoleDTO> UpdateAsync(UserRoleDTO userRoleDTO)
        {
            TIdentityUserRoles db_IdentityUserRoles = await TIdentityUserRole.SelectByFieldAsync("UserId", userRoleDTO.UserId);

            if (db_IdentityUserRoles.Count == 1)
            {
                TIdentityUserRole db_IdentityUserRole = db_IdentityUserRoles[0];

                if (db_IdentityUserRole != null)
                {
                    db_IdentityUserRole.UserId = (Guid)userRoleDTO.UserId!;
                    db_IdentityUserRole.RoleId = (Guid)userRoleDTO.RoleId!;

                    await db_IdentityUserRole.UpdateAsync();
                }
                
                return await Task.FromResult(userRoleDTO);
            }
            else if (db_IdentityUserRoles.Count == 0)
            {
                throw new DataNotFoundException($"Role not found for user with index {userRoleDTO.UserId}");
            }
            else
            {
                throw new Exception($"Multiple roles found in database for user {userRoleDTO.UserId}");
            }
        }

        public async Task<bool> DeleteAsyncByUserId(Guid userId)
        {
            TIdentityUserRoles db_IdentityUserRoles = TIdentityUserRole.SelectByField("UserId", userId);

            if (db_IdentityUserRoles.Count == 1)
            {
                await db_IdentityUserRoles[0].DeleteAsync();

                return await Task.FromResult(true);
            }
            else if (db_IdentityUserRoles.Count == 0)
            {
                throw new DataNotFoundException($"Role not found for user with index {userId}");
            }
            else
            {
                throw new Exception($"Multiple roles found in database for user {userId}");
            }
        }
    }
}
