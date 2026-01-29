using Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users;
using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataLayer.Scripts;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class SignUp : UserCreatorComponentBase
    {
        private string _renderMode = "unknown";
        private bool IsInteractive { get; set; }

        /// <summary>
        /// Email parameter from group invitation link
        /// </summary>
        [SupplyParameterFromQuery]
        public string? Email { get; set; }

        /// <summary>
        /// Group ID to join after email confirmation (from invitation link)
        /// </summary>
        [SupplyParameterFromQuery]
        public Guid? JoinGroupId { get; set; }
        
        protected override async Task OnInitializedAsync()
        {
            this.IsPublicEnvironment = true;
            await base.OnInitializedAsync();
            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            // Pre-fill email and username from invitation link
            if (!string.IsNullOrEmpty(Email) && userSignUpIdentityValidator?.Model != null)
            {
                userSignUpIdentityValidator.Model.Email = Email;
            }

            // Store JoinGroupId for use in registration flow
            if (JoinGroupId.HasValue)
            {
                PendingJoinGroupId = JoinGroupId;
            }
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

