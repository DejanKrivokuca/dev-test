using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class EditUserSecure : ComponentBase
    {
        [Parameter]
        public string? username { get; set; }

        string? currentPassword;
        string? passwordChangeStatus;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task DeleteUserAsync()
        {
            ApplicationUser? user = await UserManager.FindByIdAsync(vm.Model.Id.ToString()!);

            if (user != null)
            {
                await UserManager.DeleteAsync(user);
                NavigationManagerInstance.NavigateTo("/");
            }
            else
            {
                throw new Exception("User for delete not found");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task SaveAsync()
        {
            ApplicationUser? user = await UserManager.FindByIdAsync(vm.Model.Id.ToString()!);

            if (user != null)
            {
                user.Username = identityValidator.Model.Username;
                user.Email = identityValidator.Model.Email;
                user.PhoneNumber = identityValidator.Model.PhoneNumber;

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
            ApplicationUser? user = await UserManager.FindByIdAsync(vm.Model.Id.ToString()!);

            if (user != null && currentPassword != null)
            {
                var asd = await UserManager.CheckPasswordAsync(user, currentPassword);

                var result = await UserManager.ChangePasswordAsync(user, currentPassword, passwordValidator.Model.Password);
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

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            identityValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            passwordValidator.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await vm.RefreshAsync(() => dataPortal.FetchAsync(username));
            await identityValidator.RefreshAsync(() => identity_dataPortal.CreateAsync());
            await passwordValidator.RefreshAsync(() => password_dataPortal.CreateAsync());

            identityValidator.Model.Username = vm.Model.Username;
            identityValidator.Model.Email = vm.Model.Email;
            identityValidator.Model.PhoneNumber = vm.Model.PhoneNumber;
        }
    }
}
