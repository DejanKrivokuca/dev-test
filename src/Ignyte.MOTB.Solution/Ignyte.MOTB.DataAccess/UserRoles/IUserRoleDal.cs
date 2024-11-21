namespace Ignyte.MOTB.DataAccess.UserRoles
{
    public interface IUserRoleDal
    {
        Task<UserRoleDTO> InsertAsync(UserRoleDTO userRoleDTO);

        Task<UserRoleDTO> FetchAsync(Guid userId);

        Task<UserRoleDTO> UpdateAsync(UserRoleDTO userRoleDTO);

        Task<bool> DeleteAsyncByUserId(Guid userId);
    }
}
