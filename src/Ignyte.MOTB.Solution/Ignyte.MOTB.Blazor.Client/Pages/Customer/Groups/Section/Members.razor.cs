using Ignyte.MOTB.Blazor.Client.Entities;
using Ignyte.MOTB.BusinessLayer.Users;
using Microsoft.AspNetCore.Components;
using System.Security.Claims;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Ignyte.MOTB.Blazor.Client.Services;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class Members : ComponentBase
    {
        public List<User> listUsersByGroupId = new List<User>();
        private AuthenticationState authState = null!;

        private string _renderMode = "unknown";
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        [Parameter]
        public Guid? GroupKey { get; set; }

        private IEnumerable<string> GetRoles()
        {
            return authState.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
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

            listUsersByGroupId = (await userListPortal.FetchAsync(GroupKey)).ToList();

        }
    }
}
