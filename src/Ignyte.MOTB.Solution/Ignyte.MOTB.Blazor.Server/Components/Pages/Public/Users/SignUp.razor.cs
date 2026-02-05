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

            // Check if user with this email already exists (from invite link)
            if (!string.IsNullOrEmpty(Email))
            {
                var userExists = await CheckUserExistsAsync(Email);
                if (userExists)
                {
                    // User already registered - redirect to login with return URL to join group
                    var returnUrl = JoinGroupId.HasValue
                        ? $"/customer/groups?joinGroupId={JoinGroupId.Value}"
                        : "/customer/dashboard";
                    var inviteRedirect = JoinGroupId.HasValue
                        ? $"&inviteRedirect=true&inviteEmail={Uri.EscapeDataString(Email)}"
                        : "";
                    var redirectUrl = $"/login?ReturnUrl={Uri.EscapeDataString(returnUrl)}{inviteRedirect}";

                    NavigateToSafe(redirectUrl);
                    return;
                }

                // Pre-fill email from invitation link
                if (userSignUpIdentityValidator?.Model != null)
                {
                    userSignUpIdentityValidator.Model.Email = Email;
                }
            }

            // Store JoinGroupId for use in registration flow
            if (JoinGroupId.HasValue)
            {
                PendingJoinGroupId = JoinGroupId;
            }
        }

        /// <summary>
        /// Check if a user with the given email already exists
        /// </summary>
        private async Task<bool> CheckUserExistsAsync(string email)
        {
            try
            {
                var user = await ApplicationUserManager.FindByEmailAsync(email);
                return user != null;
            }
            catch
            {
                // Fallback to showing signup form on error
                return false;
            }
        }

        Guid CustomerRoleId
        {
            get { return DatabaseUserRolesController.GetRoleByKey(RoleKeys.Customer).Id; }
        }

        /// <summary>
        /// Safe navigation that works during both SSR and interactive modes
        /// </summary>
        private void NavigateToSafe(string uri, bool forceLoad = false)
        {
            if (IsInteractive)
            {
                NavigationManagerInstance.NavigateTo(uri, forceLoad: forceLoad);
                return;
            }

            var httpContext = HttpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return;
            }

            var absoluteUri = NavigationManagerInstance.ToAbsoluteUri(uri).ToString();
            httpContext.Response.Redirect(absoluteUri);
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

