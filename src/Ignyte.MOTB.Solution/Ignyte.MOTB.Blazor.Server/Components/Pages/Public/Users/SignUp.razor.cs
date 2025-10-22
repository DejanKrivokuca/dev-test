using Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users;
using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataLayer.Scripts;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class SignUp : UserCreatorComponentBase
    {
        private string _renderMode = "unknown";
        private bool IsInteractive { get; set; }
        
        protected override async Task OnInitializedAsync()
        {
            this.IsPublicEnvironment = true;
            await base.OnInitializedAsync();
            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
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

