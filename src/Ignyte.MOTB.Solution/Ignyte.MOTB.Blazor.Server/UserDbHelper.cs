using Csla.Blazor;
using Ignyte.MOTB.DataAccess.Users;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.Blazor.Server
{
    public static class UserDbHelper
    {
        public static async Task<bool> DeleteUserAsync(UserManager<ApplicationUser> userManager, ViewModel<BusinessLayer.UserRoles.UserRole> userRoleViewModel, Guid userId)  
        {
            ApplicationUser? user = await userManager.FindByIdAsync(userId.ToString());

            if (user != null)
            {
                await userManager.DeleteAsync(user);
            }
            else
            {
                throw new Exception("User for delete not found");
            }

            userRoleViewModel.Model.Delete();

            return true;
        }
    }
}
