using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class Login : ComponentBase
    {
        private string? returnUrl;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private bool isPasswordVisible = false;

        [SupplyParameterFromForm]

        private LoginModel loginModel { get; set; } = new();        
        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public string? success{ get; set; }

        public StatusMessage.MessageObject MessageData { get; set; } = new StatusMessage.MessageObject();

        private async Task LoginUser()
        {
            MessageData.Message = "";
            MessageData.AlertType = StatusMessage.AlertType.Information;

            var userValidation = await portal.ExecuteAsync(loginModel.Username, loginModel.Password);
            if (userValidation.IsValid)
            {
                // Create authenticated principal
                var identity = new ClaimsIdentity("custom");
                var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, loginModel.Username, ClaimValueTypes.String),
                        new Claim(ClaimTypes.Email, userValidation.Email, ClaimValueTypes.Email),
                        new Claim(ClaimTypes.GivenName, userValidation.FirstName, ClaimValueTypes.String),
                        new Claim(ClaimTypes.Surname, userValidation.LastName, ClaimValueTypes.String),
                        new Claim("ActiveRole", userValidation.ActiveRole, ClaimValueTypes.String),
                        new Claim(ClaimTypes.NameIdentifier, userValidation.Id.ToString(), ClaimValueTypes.String),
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
                        NavigationManagerInstance.NavigateTo(returnUrl, forceLoad: true);
                    }
                    else
                    {
                        // Otherwise, redirect to the home page or another default page
                        if (NavigationManagerInstance.ToBaseRelativePath(NavigationManagerInstance.Uri).Equals("login")) {
                            if (principal.IsInRole("Customer"))
                            {
                                NavigationManagerInstance.NavigateTo("/customer/dashboard");
                            }
                            else if (principal.IsInRole("Administrator"))
                            {
                                NavigationManagerInstance.NavigateTo("/administrator/dashboard");
                            }
                            else
                            {
                                NavigationManagerInstance.NavigateTo("/login");
                            }
                        }
                        else
                        {
                            NavigationManagerInstance.NavigateTo("/login");
                        }
                    }
                }
            }
            else if (userValidation.IsNotAllowed)
            {
                MessageData.Message = "Confirm email before login.";
                MessageData.AlertType = StatusMessage.AlertType.Information;
                NavigationManagerInstance.NavigateTo("/emailconfirmationneeded");

            }
            else
            {
                MessageData.Message = "Invalid credentials";
                MessageData.AlertType = StatusMessage.AlertType.Error;
                NotificationReference?.Show(NotificationService.GetNotificationModel(NotificationService.NotificationType.Error,MessageData.Message));
            }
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
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    if (localRenderMode is RenderModes.ServerInteractive)
                    {
                        StateHasChanged();
                    }
                }
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (success == "true")
            {
                MessageData.Message = "User created";
                MessageData.AlertType = StatusMessage.AlertType.Success;
                NotificationReference?.Show(
                    NotificationService.GetNotificationModel(NotificationService.NotificationType.Success, "user"));
            }

            var uri = NavigationManagerInstance.ToAbsoluteUri(NavigationManagerInstance.Uri);
            if (QueryHelpers.ParseQuery(uri.Query).TryGetValue("ReturnUrl", out var returnUrlValues))
            {
                returnUrl = returnUrlValues.First();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void TogglePasswordVisibility()
        {
            isPasswordVisible = !isPasswordVisible;
        }

        public class LoginModel
        {
            [Required(ErrorMessage = "Username is required")]
            public string Username { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required.")]
            public string Password { get; set; } = string.Empty;

            public bool ForgotPassword { get; set; }
        }
    }
}
