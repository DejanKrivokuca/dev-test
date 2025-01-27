using Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users;
using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataLayer.Scripts;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class SignUp : UserCreatorComponentBase
    {
        protected override Task OnInitializedAsync()
        {
            this.IsPublicEnvironment = true;
            return base.OnInitializedAsync();
        }

        Guid CustomerRoleId
        {
            get { return DatabaseUserRolesController.GetRoleByKey(RoleKeys.Customer).Id; }
        }

        /// <summary>
        /// 
        /// </summary>
        void GoToLogin()
        {
            NavigationManagerInstance.NavigateTo($"/login");
        }
    }
}

