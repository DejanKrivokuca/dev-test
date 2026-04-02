using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class Login : ComponentBase
    {
        [Inject]
        private SignupUrlService SignupUrlService { get; set; } = default!;

        [SupplyParameterFromForm]
        private LoginModel? loginModel { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "successSave")]
        public bool SuccessSave { get; set; } = false;

        /// <summary>
        /// Indicates if user was redirected from signup page because account already exists
        /// </summary>
        [Parameter]
        [SupplyParameterFromQuery(Name = "inviteRedirect")]
        public bool InviteRedirect { get; set; } = false;

        /// <summary>
        /// Email address from the invite link (shown in redirect message)
        /// </summary>
        [Parameter]
        [SupplyParameterFromQuery(Name = "inviteEmail")]
        public string? InviteEmail { get; set; }

        private string _signupUrl = "/signup";

        private string? returnUrl;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private bool isPasswordVisible = false;

        public StatusMessage.MessageObject MessageData { get; set; } = new StatusMessage.MessageObject();

        private async Task LoginUser()
        {
            MessageData.Message = "";
            MessageData.AlertType = StatusMessage.AlertType.Information;

            var startDate = DateTime.Now;
            var userValidation = await portal.ExecuteAsync(loginModel!.Identifier, loginModel!.Password);
            Logger.LogInformation("LOG05: Time to validate user: {TimeSpent}ms", (DateTime.Now - startDate).TotalMilliseconds);

            if (userValidation.IsValid)
            {
                // Create authenticated principal
                var identity = new ClaimsIdentity(IdentityConstants.ApplicationScheme);
                var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, loginModel.Identifier, ClaimValueTypes.String),
                        new Claim(ClaimTypes.Email, userValidation.Email, ClaimValueTypes.Email),
                        new Claim(ClaimTypes.GivenName, userValidation.FirstName, ClaimValueTypes.String),
                        new Claim(ClaimTypes.Surname, userValidation.LastName, ClaimValueTypes.String),
                        new Claim("ActiveRole", userValidation.ActiveRole, ClaimValueTypes.String),
                        new Claim(ClaimTypes.NameIdentifier, userValidation.Id.ToString(), ClaimValueTypes.String),
                        new Claim("EmailConfirmed", userValidation.EmailConfirmed.ToString(), ClaimValueTypes.Boolean),
                    };

                foreach (var item in userValidation.Roles)
                    claims.Add(new Claim(ClaimTypes.Role, item.Name, ClaimValueTypes.String));

                identity.AddClaims(claims);
                var principal = new ClaimsPrincipal(identity);

                var httpContext = httpContextAccessor.HttpContext;
                if (httpContext is not null)
                {
                    AuthenticationProperties authProperties = new AuthenticationProperties();
                    await httpContext.SignInAsync(
                        IdentityConstants.ApplicationScheme,
                        principal,
                        authProperties);

                    // If ReturnUrl exists, redirect to it
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        NavigateToSafe(returnUrl, forceLoad: true);
                    }
                    else
                    {
                        // Otherwise, redirect to the home page or another default page
                        if (NavigationManagerInstance.ToBaseRelativePath(NavigationManagerInstance.Uri).Equals("login"))
                        {
                            if (principal.IsInRole("Customer"))
                            {
                                NavigateToSafe("/customer/dashboard", forceLoad: true);
                            }
                            else if (principal.IsInRole("Administrator"))
                            {
                                NavigateToSafe("/administrator/dashboard", forceLoad: true);
                            }
                            else
                            {
                                NavigateToSafe("/login");
                            }
                        }
                        else
                        {
                            NavigateToSafe("/login");
                        }
                    }
                }
            }
            else if (userValidation.IsNotAllowed)
            {
                MessageData.Message = "Confirm email before login.";
                MessageData.AlertType = StatusMessage.AlertType.Information;
                NavigateToSafe("/customer/emailconfirmationneeded");
            }
            else if (userValidation.IsLockedOut)
            {
                MessageData.Message = Localizer["Auth_AccountLocked"];
                MessageData.AlertType = StatusMessage.AlertType.Warning;
            }
            else
            {
                MessageData.Message = "Login failed. Wrong username/e-mail or password.";
                MessageData.AlertType = StatusMessage.AlertType.Error;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override void OnInitialized()
        {
            loginModel ??= new LoginModel();
            try
            {
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                IsInteractive = localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive;

                // Parse ReturnUrl from query parameters if present (reject external URLs to prevent open redirect)
                var httpContext = httpContextAccessor.HttpContext;
                if (httpContext != null && httpContext.Request.Query.TryGetValue("ReturnUrl", out var returnUrlValues))
                {
                    var candidate = returnUrlValues.First();
                    if (!string.IsNullOrEmpty(candidate)
                        && candidate.StartsWith('/')
                        && !candidate.StartsWith("//", StringComparison.Ordinal)
                        && !candidate.Contains("://", StringComparison.Ordinal))
                    {
                        returnUrl = candidate;
                    }
                }

                _signupUrl = SignupUrlService.GetSignupUrl();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void TogglePasswordVisibility()
        {
            isPasswordVisible = !isPasswordVisible;
        }

        private void NavigateToSafe(string uri, bool forceLoad = false)
        {
            if (IsInteractive)
            {
                NavigationManagerInstance.NavigateTo(uri, forceLoad: forceLoad);
                return;
            }

            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return;
            }

            var absoluteUri = NavigationManagerInstance.ToAbsoluteUri(uri).ToString();
            httpContext.Response.Redirect(absoluteUri);
        }

        public class LoginModel
        {
            [Required(ErrorMessage = "Username or e-mail is required")]
            public string Identifier { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required.")]
            public string Password { get; set; } = string.Empty;

            public bool ForgotPassword { get; set; }
        }
    }
}
