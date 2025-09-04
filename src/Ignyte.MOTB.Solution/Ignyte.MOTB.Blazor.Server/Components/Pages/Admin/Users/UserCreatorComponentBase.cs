using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.BusinessLayer.UserRoles;
using Ignyte.MOTB.BusinessLayer.Users;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.SharedServices;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Telerik.Blazor.Components;
using static Ignyte.MOTB.DataAccess.SharedConstants.EntityConstants;


namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public abstract class UserCreatorComponentBase : CustomComponentBase
    {
        #region Injection

        [Inject]
        protected Csla.Blazor.State.StateManager StateManager { get; set; } = default!;

        [Inject]
        protected UserManager<ApplicationUser> ApplicationUserManager { get; set; } = default!;

        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<UserSignUpIdentityValidator> userSignUpIdentityValidator { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<UserSignUpIdentityValidator> userSignUpIdentityValidatorDataPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<UserCreateIdentityValidator> userCreateIdentityValidator { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<UserCreateIdentityValidator> userCreateIdentityValidatorDataPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<UserPasswordValidator> userPasswordValidator { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<UserPasswordValidator> userPasswordValidatorDataPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<UserRole> identityUserRole { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<UserRole> identityUserRoleDataPortal { get; set; } = default!;

        [Inject]
        protected Csla.Blazor.ViewModel<User> userVm { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<User> userDataPortal { get; set; } = default!;

        [Inject]
        protected IEmailSender EmailSender { get; set; } = default!;

        [Inject] private ILogger<UserCreatorComponentBase>? Logger { get; set; }

        [Inject] private TelerikNotificationService? TNS { get; set; }

        #endregion

        [CascadingParameter]
        protected bool IsPublicEnvironment { get; set; } = false;


        protected override async Task OnInitializedAsync()
        {
            await StateManager.InitializeAsync();

            userCreateIdentityValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            userSignUpIdentityValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            userPasswordValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await userCreateIdentityValidator.RefreshAsync(() => userCreateIdentityValidatorDataPortal.CreateAsync());
            await userSignUpIdentityValidator.RefreshAsync(() => userSignUpIdentityValidatorDataPortal.CreateAsync());
            await userPasswordValidator.RefreshAsync(() => userPasswordValidatorDataPortal.CreateAsync());
            await identityUserRole.RefreshAsync(() => identityUserRoleDataPortal.CreateAsync());
        }

        private async Task CreateUserWithEmailConfirmation(ApplicationUser user, string password, Guid userRoleId, Func<ApplicationUser, string> getRedirectUrl)
        {
            try
            {
                // User creation
                IdentityResult userResult = await ApplicationUserManager.CreateAsync(user, password);

                if (userResult.Succeeded)
                {
                    // Role creation
                    identityUserRole.Model.RoleId = userRoleId;

                    if (user.Id != null)
                    {
                        identityUserRole.Model.UserId = user.Id.Value;
                    }
                    else
                    {
                        throw new NullReferenceException("User ID is null after creation.");
                    }

                    await identityUserRole.SaveAsync();

                    // Generate email confirmation token
                    var code = await ApplicationUserManager.GenerateEmailConfirmationTokenAsync(user);
                    var callbackUrl = $"{NavigationManager.BaseUri}confirmemail?userId={user.Id}&code={Uri.EscapeDataString(code)}";

                    // Send email
                    await EmailSender.SendEmailWithTemplateAsync(user.Email,
                        "MOTB - Please confirm your email", new EmailData
                        {
                            ReturnURL = callbackUrl,
                            IconURL = $"{NavigationManager.BaseUri}assets/{EnvironmentPath}images/logo.png",
                        });

                    TNS?.ShowInfo($"Email sent to {user.Email}", NotificationTarget.Server);
                    Logger?.LogInformation($"Email sent to {user.Email}");

                    // Navigate to the specified URL
                    NavigationManager.NavigateTo(getRedirectUrl(user));
                }
                else
                {
                    foreach (var error in userResult.Errors)
                    {
                        Logger?.LogError(error.Description);
                        TNS?.ShowError(error.Description, NotificationTarget.Server);
                    }
                }
            }
            catch (Exception ex)
            {
                TNS?.ShowError($"Email not sent to user {ex.Message}", NotificationTarget.Server);
                Logger?.LogError(ex.Message, "Email not sent to user");
                throw;
            }
        }

        protected async Task CreateNewUserAsync(Guid userRoleId)
        {
            ApplicationUser user = new ApplicationUser
            {
                Username = userCreateIdentityValidator.Model.Username,
                Email = userCreateIdentityValidator.Model.Email,
                PhoneNumber = userCreateIdentityValidator.Model.PhoneNumber,
                FirstName = userCreateIdentityValidator.Model.FirstName,
                LastName = userCreateIdentityValidator.Model.LastName,
                StreetAddress1 = userCreateIdentityValidator.Model.StreetAddress1,
                StreetAddress2 = userCreateIdentityValidator.Model.StreetAddress2,
                City = userCreateIdentityValidator.Model.City,
                ZipPostalCode = userCreateIdentityValidator.Model.ZipPostalCode,
                TermsAccepted = true,
                CreatedBy = await GetCurrentUser()
            };

            var navigationUrl = NavigationManager
                .GetUriWithQueryParameters($"/administrator/users",
                    new Dictionary<string, object?>
                    {
                        ["successCreate"] = true
                    });

            await CreateUserWithEmailConfirmation(user, userPasswordValidator.Model.Password, userRoleId, _ => navigationUrl);
        }

        private async Task<string> GetCurrentUser()
        {
            var result = string.Empty;
            if (!IsPublicEnvironment)
            {
                result = await GetUserName();
            }
            else
            {
                result = SuperAdminUser.Username;
            }
            return result;
        }

        protected async Task SignUpNewUserAsync(Guid userRoleId)
        {
            ApplicationUser user = new ApplicationUser
            {
                Username = userSignUpIdentityValidator.Model.Username,
                Email = userSignUpIdentityValidator.Model.Email,
                PhoneNumber = userSignUpIdentityValidator.Model.PhoneNumber,
                TermsAccepted = userSignUpIdentityValidator.Model.TermsAccepted,
                CreatedBy = await GetCurrentUser()
            };

            await CreateUserWithEmailConfirmation(user, userPasswordValidator.Model.Password, userRoleId, createdUser => $"/edituserpublic/{createdUser.Id}");
        }
    }
}
