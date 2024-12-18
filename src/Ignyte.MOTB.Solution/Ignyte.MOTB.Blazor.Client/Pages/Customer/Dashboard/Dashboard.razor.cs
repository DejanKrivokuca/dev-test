using Ignyte.MOTB.BusinessLayer.Groups;
using Microsoft.AspNetCore.Components;
using System.Security.Claims;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Ignyte.MOTB.Blazor.Client.Services;
using Microsoft.Extensions.Logging;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Dashboard
{
    public partial class Dashboard : CustomComponentBase
    {
        public List<Group> listGroups = new List<Group>();
        public List<Group> listGroupsMemberCount = new List<Group>();
        public int publicGroupCount = 0;
        public int privateGroupCount = 0;
        private AuthenticationState authState = null!;

        private string _renderMode = "unknown";
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        private string GetClaim(string claimType)
        {
            var claimContent = "N/A";
            try
            {
                claimContent = authState.User.FindFirst(claimType)?.Value ?? "N/A";
            }
            catch (Exception ex)
            {
                _errorMessage = ex.Message;
            }

            return claimContent;
        }

        private IEnumerable<string> GetRoles()
        {
            var roles = Enumerable.Empty<string>();
            try
            {
                roles = authState.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
            }
            catch { }

            return roles;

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
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();
            authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            var currentUserId = await GetUserId();
            listGroups = (await groupListPortal.FetchAsync(currentUserId)).ToList();

            if (successSave)
            {
                NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully saved group"));
            }
        }
    }
}
