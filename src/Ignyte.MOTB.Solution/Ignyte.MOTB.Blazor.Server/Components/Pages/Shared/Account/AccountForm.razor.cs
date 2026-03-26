using System.Security.Claims;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.RazorComponents;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Shared.Account
{
    public partial class AccountForm : ComponentBase
    {
        [Parameter]
        public string CancelUrl { get; set; } = "/";

        [Inject]
        private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;

        private Guid _currentUserGuid;
        private string _originalUsername = string.Empty;
        private string? _currentPassword;
        private bool _showCurrentPassword;
        private bool _showNewPassword;
        private bool _showConfirmPassword;
        private ConfirmationModal _usernameChangeModal = default!;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);

                vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
                passwordVm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                    var userIdClaim = authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    if (Guid.TryParse(userIdClaim, out var userId))
                    {
                        _currentUserGuid = userId;
                        await vm.RefreshAsync(() => userPortal.FetchAsync(_currentUserGuid));
                        _originalUsername = vm.Model?.Username ?? string.Empty;

                        await passwordVm.RefreshAsync(() => passwordDataPortal.CreateAsync());
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Account page initialization failed.");
                TNS.ShowError(ex.Message);
            }
        }

        private async Task SaveAsync()
        {
            try
            {
                var usernameChanged = !string.Equals(_originalUsername, vm.Model.Username, StringComparison.Ordinal);

                if (usernameChanged)
                {
                    _usernameChangeModal.OpenModal();
                    return;
                }

                await PerformSaveAsync(usernameChanged: false);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Account save failed.");
                TNS.ShowError(ex.Message);
                StateHasChanged();
            }
        }

        private async Task ConfirmUsernameChangeSaveAsync()
        {
            try
            {
                await PerformSaveAsync(usernameChanged: true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Account save failed.");
                TNS.ShowError(ex.Message);
                StateHasChanged();
            }
        }

        private async Task PerformSaveAsync(bool usernameChanged)
        {
            vm.Model.LastUpdatedBy = _currentUserGuid.ToString();

            if (usernameChanged)
            {
                var user = await UserManager.FindByIdAsync(_currentUserGuid.ToString());
                if (user != null)
                {
                    user.Username = vm.Model.Username;
                    var identityResult = await UserManager.UpdateAsync(user);
                    if (!identityResult.Succeeded)
                    {
                        var errors = string.Join(", ", identityResult.Errors.Select(e => e.Description));
                        TNS.ShowError(errors);
                        return;
                    }
                }
            }

            await vm.SaveAsync();

            if (vm.Exception == null)
            {
                if (usernameChanged)
                {
                    NavigationManagerInstance.NavigateTo("/logout", forceLoad: true);
                    return;
                }

                _originalUsername = vm.Model.Username;
                TNS.ShowSuccess(Localizer["Success_UserSaved"]);
            }
            else
            {
                Logger.LogError("Account save failed: {ExceptionObject}", vm.ViewModelErrorText);
                TNS.ShowError(vm.ViewModelErrorText);
            }
        }

        private async Task SavePasswordAsync()
        {
            try
            {
                var user = await UserManager.FindByIdAsync(_currentUserGuid.ToString());

                if (user != null && !string.IsNullOrEmpty(_currentPassword))
                {
                    var result = await UserManager.ChangePasswordAsync(user, _currentPassword, passwordVm.Model.Password);
                    if (result.Succeeded)
                    {
                        TNS.ShowSuccess(Localizer["Auth_PasswordChangedSuccessfully"]);
                        _currentPassword = null;
                        await passwordVm.RefreshAsync(() => passwordDataPortal.CreateAsync());
                    }
                    else
                    {
                        TNS.ShowError(result.Errors.First().Description);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Password change failed.");
                TNS.ShowError(ex.Message);
                StateHasChanged();
            }
        }

        private void CancelAsync()
        {
            NavigationManagerInstance.NavigateTo(CancelUrl);
        }
    }
}
