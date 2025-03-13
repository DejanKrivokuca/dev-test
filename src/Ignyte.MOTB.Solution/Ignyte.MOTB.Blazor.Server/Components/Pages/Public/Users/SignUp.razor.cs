using Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users;
using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataLayer.Scripts;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class SignUp : UserCreatorComponentBase
    {
        private string _renderMode = "unknown";

        protected override async Task OnInitializedAsync()
        {
            this.IsPublicEnvironment = true;
            await base.OnInitializedAsync();
            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
            }

            return Task.CompletedTask;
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

