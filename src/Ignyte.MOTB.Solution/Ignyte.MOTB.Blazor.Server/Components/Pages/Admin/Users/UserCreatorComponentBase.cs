using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.UserRoles;
using Ignyte.MOTB.BusinessLayer.Users;
using Ignyte.MOTB.DataAccess.Users;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public abstract class UserCreatorComponentBase : ComponentBase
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
        public TelerikNotification? NotificationReference { get; set; }

        #endregion

        protected override async Task OnInitializedAsync()
        {
            await StateManager.InitializeAsync();

            userCreateIdentityValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            userSignUpIdentityValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            userPasswordValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            //userVm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
           
            //await userVm.RefreshAsync(() => userDataPortal.FetchAsync(Key));
            await userCreateIdentityValidator.RefreshAsync(() => userCreateIdentityValidatorDataPortal.CreateAsync());
            await userSignUpIdentityValidator.RefreshAsync(() => userSignUpIdentityValidatorDataPortal.CreateAsync());
            await userPasswordValidator.RefreshAsync(() => userPasswordValidatorDataPortal.CreateAsync());
            await identityUserRole.RefreshAsync(() => identityUserRoleDataPortal.CreateAsync());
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
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };

            // User creation
            IdentityResult userResult = await ApplicationUserManager.CreateAsync(user, userPasswordValidator.Model.Password);

            if (userResult.Succeeded)
            {
                // Role creation
                identityUserRole.Model.RoleId = userRoleId;

                if (user.Id != null)
                {
                    identityUserRole.Model.UserId = user.Id ?? Guid.Empty;
                }
                else
                {
                    throw new NullReferenceException();
                }
                
                await identityUserRole.SaveAsync();

                NavigationManager.NavigateTo($"/administrator/users");
            }
            else
            {
                foreach (var error in userResult.Errors)
                {
                    Console.WriteLine(error.Description);
                    NotificationReference?.Show(NotificationService.GetNotificationModel(NotificationService.NotificationType.Error,error.Description));
                }
            }
        }

        protected async Task SignUpNewUserAsync(Guid userRoleId)
        {
            ApplicationUser user = new ApplicationUser
            {
                Username = userSignUpIdentityValidator.Model.Username,
                Email = userSignUpIdentityValidator.Model.Email,
                PhoneNumber = userSignUpIdentityValidator.Model.PhoneNumber,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };

            // User creation
            IdentityResult userResult = await ApplicationUserManager.CreateAsync(user, userPasswordValidator.Model.Password);

            if (userResult.Succeeded)
            {
                // Role creation
                identityUserRole.Model.RoleId = userRoleId;

                if (user.Id != null)
                {
                    identityUserRole.Model.UserId = user.Id ?? Guid.Empty;
                }
                else
                {
                    throw new NullReferenceException();
                }
                
                await identityUserRole.SaveAsync();

                NavigationManager.NavigateTo($"/edituserpublic/{user.Id}");
            }
            else
            {
                foreach (var error in userResult.Errors)
                {
                    Console.WriteLine(error.Description);
                    NotificationReference?.Show(NotificationService.GetNotificationModel(NotificationService.NotificationType.Error,error.Description));
                }
            }
        }
    }
}
