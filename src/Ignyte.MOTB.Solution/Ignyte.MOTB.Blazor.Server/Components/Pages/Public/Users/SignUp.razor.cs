using Ignyte.MOTB.Blazor.Client.RenderModeElements;
using Ignyte.MOTB.RazorComponents.Services;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users
{
    public partial class SignUp : ComponentBase
    {
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private List<string> _errors = new List<string>();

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

            identityVm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            passwordVm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            await identityVm.RefreshAsync(() => identityDataPortal.CreateAsync());
            await passwordVm.RefreshAsync(() => passwordDataPortal.CreateAsync());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        async Task SignUpUser()
        {
            var user = new ApplicationUser
            { 
                Username = identityVm.Model.Username,
                Email = identityVm.Model.Email,
                PhoneNumber = identityVm.Model.PhoneNumber
            };
            var result = await UserManager.CreateAsync(user, passwordVm.Model.Password);

            if (result.Succeeded)
            {
                NavigationManagerInstance.NavigateTo($"/edituser/{user.Id}");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine(error.Description);
                    _errors.Add(error.Description);
                    ToastService.ShowToast(error.Description, ToastType.Error, "Error in SignUp");
                }
            }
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
