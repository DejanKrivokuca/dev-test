using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataLayer.Scripts;
using Ignyte.MOTB.DataAccess.Users;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class EditUserSecure : ComponentBase
    {
        [Parameter]
        public string? username { get; set; }

        string? currentPassword;
        string? passwordChangeStatus;

        RoleKeys roleKey { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task DeleteUserAsync()
        {
            await UserDbHelper.DeleteUserAsync(UserManager, identityUserRole, (Guid)userVm.Model.Id!);

            NavigationManagerInstance.NavigateTo("/");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task SaveAsync()
        {
            ApplicationUser? user = await UserManager.FindByIdAsync(userVm.Model.Id.ToString()!);

            if (user != null)
            {
                user.Username = identityCreateVm.Model.Username;
                user.Email = identityCreateVm.Model.Email;
                user.PhoneNumber = identityCreateVm.Model.PhoneNumber;

                await UserManager.UpdateAsync(user);
                NavigationManagerInstance.NavigateTo($"edituser/{user.Username}");
            }
            else
            {
                throw new Exception("User for update not found");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task SavePasswordAsync()
        {
            ApplicationUser? user = await UserManager.FindByIdAsync(userVm.Model.Id.ToString()!);

            if (user != null && currentPassword != null)
            {
                var asd = await UserManager.CheckPasswordAsync(user, currentPassword);

                var result = await UserManager.ChangePasswordAsync(user, currentPassword, passwordVm.Model.Password);
                if (result.Succeeded)
                {
                    passwordChangeStatus = "Password changed successfully";
                }
                else
                {
                    passwordChangeStatus = result.Errors.First().Description;
                }
            }
            else
            {
                throw new Exception("User for update not found");
            }
        }

        private async Task SaveRoleAsync()
        {
            identityUserRole.Model.RoleId = DatabaseUserRolesController.GetRoleByKey(roleKey).Id;
            await identityUserRole.SaveAsync();

            await identityUserRole.RefreshAsync(() => identityUserRole_DataPortal.FetchAsync((Guid)userVm.Model.Id!));
            StateHasChanged();
        }

        void OnRoleSelected()
        {
            //isRoleSelected = true;
            StateHasChanged();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            userVm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            identityCreateVm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            passwordVm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            identityUserRole.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await userVm.RefreshAsync(() => userDataPortal.FetchAsync(username));
            await identityCreateVm.RefreshAsync(() => identityCreateDataPortal.CreateAsync());
            await passwordVm.RefreshAsync(() => passwordDataPortal.CreateAsync());
            
            if (userVm.Model != null)
            {
                await identityUserRole.RefreshAsync(() => identityUserRole_DataPortal.FetchAsync((Guid)userVm.Model.Id!));

                identityCreateVm.Model.Username = userVm.Model.Username;
                identityCreateVm.Model.Email = userVm.Model.Email;
                identityCreateVm.Model.PhoneNumber = userVm.Model.PhoneNumber;
            }
        }
    }
}
