using Ignyte.MOTB.BusinessLayer.UserRoles;
using Ignyte.MOTB.BusinessLayer.Users;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public abstract class UserCreatorComponentBase : ComponentBase
    {
        #region Injection

        [Inject]
        protected Csla.Blazor.State.StateManager StateManager { get; set; } = default!;

        [Inject]
        protected UserManager<ApplicationUser> ApplicationUserManager { get; set; } = default!;

        /*
        [Inject]
        protected RoleManager<Ignyte.Testplanr.Blazor.ApplicationRole> ApplicationUserManager { get; set; } = default!;
        */

        [Inject]
        protected NavigationManager NavigationManager { get; set; } = default!;


        [Inject]
        protected Csla.Blazor.ViewModel<UserIdentityValidator> userIdentityValidator { get; set; } = default!;

        [Inject]
        protected Csla.IDataPortal<UserIdentityValidator> userIdentityValidatorDataPortal { get; set; } = default!;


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

        #endregion

        protected override async Task OnInitializedAsync()
        {
            await StateManager.InitializeAsync();

            userIdentityValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            userPasswordValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            //userVm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
           
            //await userVm.RefreshAsync(() => userDataPortal.FetchAsync(Key));
            await userIdentityValidator.RefreshAsync(() => userIdentityValidatorDataPortal.CreateAsync());
            await userPasswordValidator.RefreshAsync(() => userPasswordValidatorDataPortal.CreateAsync());
            await identityUserRole.RefreshAsync(() => identityUserRoleDataPortal.CreateAsync());
        }

        protected async Task CreteNewUserAsync(Guid userRoleId)
        {
            ApplicationUser user = new ApplicationUser
            {
                Username = userIdentityValidator.Model.Username,
                Email = userIdentityValidator.Model.Email,
                PhoneNumber = userIdentityValidator.Model.PhoneNumber,
                FirstName = userIdentityValidator.Model.FirstName,
                LastName = userIdentityValidator.Model.LastName,
                StreetAddress1 = userIdentityValidator.Model.StreetAddress1,
                StreetAddress2 = userIdentityValidator.Model.StreetAddress2,
                City = userIdentityValidator.Model.City,
                ZipPostalCode = userIdentityValidator.Model.ZipPostalCode,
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
                }
            }
        }
    }
}
