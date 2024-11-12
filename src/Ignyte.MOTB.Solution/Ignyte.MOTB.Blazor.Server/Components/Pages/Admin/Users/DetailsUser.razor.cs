using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public partial class DetailsUser : ComponentBase
    {
        [Parameter]
        public string? username { get; set; }

        /*
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }
        */

        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            await vm.RefreshAsync(() => userPortal.FetchAsync(username));
        }
    }
}
