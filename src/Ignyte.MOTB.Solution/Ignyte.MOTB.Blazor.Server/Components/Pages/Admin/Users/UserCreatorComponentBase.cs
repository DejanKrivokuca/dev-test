using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.Blazor.Server.Resources;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToUsers;
using Ignyte.MOTB.BusinessLayer.UserRoles;
using Ignyte.MOTB.BusinessLayer.Users;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.SharedServices;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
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

        [Inject]
        private Csla.IDataPortal<GroupToUser> GroupToUserDataPortal { get; set; } = default!;

        [Inject]
        private Csla.IDataPortal<Group> GroupDataPortal { get; set; } = default!;

        [Inject]
        protected IStringLocalizer<SharedResources> Localizer { get; set; } = default!;

        [Inject]
        private IDataProtectionProvider DataProtectionProvider { get; set; } = default!;

        #endregion

        [CascadingParameter]
        protected bool IsPublicEnvironment { get; set; } = false;

        /// <summary>
        /// Group ID to join immediately after registration (from group invitation flow)
        /// </summary>
        protected Guid? PendingJoinGroupId { get; set; }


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

        private async Task CreateUserWithEmailConfirmation(ApplicationUser user, string password, Guid userRoleId, Func<ApplicationUser, string> getRedirectUrl, bool forceLoad = false)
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

                    // Add user to group immediately if they were invited
                    if (PendingJoinGroupId.HasValue)
                    {
                        await JoinGroupAsync(user.Id.Value, PendingJoinGroupId.Value, user.Username ?? "System");
                    }

                    // Generate email confirmation token
                    var code = await ApplicationUserManager.GenerateEmailConfirmationTokenAsync(user);
                    
                    // Build callback URL - include joinGroupId if from invitation
                    var callbackUrl = PendingJoinGroupId.HasValue
                        ? $"{NavigationManager.BaseUri}confirmemail?userId={user.Id}&code={Uri.EscapeDataString(code)}&joinGroupId={PendingJoinGroupId.Value}"
                        : $"{NavigationManager.BaseUri}confirmemail?userId={user.Id}&code={Uri.EscapeDataString(code)}";

                    // Send email - use different template for invited users
                    if (PendingJoinGroupId.HasValue)
                    {
                        // Get group name for the email
                        string groupName = "the group";
                        try
                        {
                            var group = await GroupDataPortal.FetchAsync(PendingJoinGroupId.Value);
                            groupName = group.Name ?? "the group";
                        }
                        catch (Exception ex)
                        {
                            Logger?.LogWarning(ex, "Could not fetch group name for group {GroupId}", PendingJoinGroupId.Value);
                        }

                        await EmailSender.SendAccountAndGroupJoinEmailAsync(user.Email,
                            Localizer["Email_Subject_WelcomeGroupJoined"], new EmailData
                            {
                                ReturnURL = callbackUrl,
                                IconURL = $"{NavigationManager.BaseUri}assets/{EnvironmentPath}images/logo.png",
                                GroupName = groupName,
                            });
                    }
                    else
                    {
                        await EmailSender.SendEmailWithTemplateAsync(user.Email,
                            Localizer["Email_Subject_ConfirmEmail"], new EmailData
                            {
                                ReturnURL = callbackUrl,
                                IconURL = $"{NavigationManager.BaseUri}assets/{EnvironmentPath}images/logo.png",
                            });
                    }

                    TNS?.ShowInfo(string.Format(Localizer["Notification_EmailSent"], user.Email), NotificationTarget.Server);
                    Logger?.LogInformation($"Email sent to {user.Email}");

                    // Navigate to the specified URL
                    NavigationManager.NavigateTo(getRedirectUrl(user), forceLoad: forceLoad);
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
                TNS?.ShowError(string.Format(Localizer["Error_EmailNotSent"], ex.Message), NotificationTarget.Server);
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
                CreatedBy = (await GetCurrentUser()).ToString()
            };

            var navigationUrl = NavigationManager
                .GetUriWithQueryParameters($"/administrator/users",
                    new Dictionary<string, object?>
                    {
                        ["successCreate"] = true
                    });

            await CreateUserWithEmailConfirmation(user, userPasswordValidator.Model.Password, userRoleId, _ => navigationUrl);
        }

        /// <summary>
        /// Adds the user to the specified group (from invitation flow)
        /// </summary>
        private async Task JoinGroupAsync(Guid userId, Guid groupId, string createdBy)
        {
            try
            {
                var groupToUser = await GroupToUserDataPortal.CreateAsync();
                groupToUser.TGroupKey = groupId;
                groupToUser.TIdentityUserId = userId;
                groupToUser.CreatedBy = createdBy;
                
                groupToUser = await groupToUser.SaveAsync();
                
                Logger?.LogInformation("User {UserId} successfully joined group {GroupId} after registration", userId, groupId);
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the registration
                Logger?.LogError(ex, "Failed to add user {UserId} to group {GroupId} after registration", userId, groupId);
            }
        }

        private async Task<Guid> GetCurrentUser()
        {
            var result = Guid.Empty;
            if (!IsPublicEnvironment)
            {
                result = await GetUserId();
            }
            else
            {
                result = SuperAdminUser.Id;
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
                CreatedBy = (await GetCurrentUser()).ToString()
            };

            await CreateUserWithEmailConfirmation(user, userPasswordValidator.Model.Password, userRoleId, createdUser =>
            {
                // Generate a time-limited encrypted auto-login token containing the userId
                var protector = DataProtectionProvider
                    .CreateProtector("AutoSignIn")
                    .ToTimeLimitedDataProtector();
                var token = protector.Protect(createdUser.Id!.Value.ToString(), TimeSpan.FromSeconds(120));
                return $"/auto-signin?token={Uri.EscapeDataString(token)}";
            }, forceLoad: true);
        }
    }
}
