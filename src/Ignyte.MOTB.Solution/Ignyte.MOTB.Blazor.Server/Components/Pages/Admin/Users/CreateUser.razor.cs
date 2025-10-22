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


        private string _renderMode = "unknown";
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
        }
    }
}
