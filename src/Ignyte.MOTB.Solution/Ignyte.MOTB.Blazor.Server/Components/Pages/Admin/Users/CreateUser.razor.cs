using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataLayer.Scripts;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public partial class CreateUser : UserCreatorComponentBase
    {
        RoleKeys roleKey { get; set; }

        Guid CustomerRoleId
        {
            get { return DatabaseUserRolesController.GetRoleByKey(roleKey).Id; }
        }
    }
}
