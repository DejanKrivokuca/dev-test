using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users;
using Ignyte.MOTB.Blazor.Server.EmailTemplates;
using Ignyte.MOTB.BusinessLayer.UserRoles;
using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataLayer.Scripts;
using Microsoft.AspNetCore.Identity;
using Telerik.Blazor;
using Telerik.Blazor.Components;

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

