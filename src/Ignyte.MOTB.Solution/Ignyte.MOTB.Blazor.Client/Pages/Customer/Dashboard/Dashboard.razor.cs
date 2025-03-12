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
        private AuthenticationState authState = null!;

        private string _renderMode = "unknown";
        private Guid currentUserId = Guid.Empty;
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
                NotificationReference?.ShowError($"{ex.Message}");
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
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();
            authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            currentUserId = await GetUserId();

            Logger.LogInformation("User {CurrentUserId} accessed dashboard.", currentUserId);
            await vm.RefreshAsync(() => groupListPortal.FetchAsync(currentUserId));

            if (successSave)
            {
                NotificationReference?.ShowSuccess("Successfully saved group");
            }
        }

        public static string GetOrdinal(int number)
        {
            if(number == 0)
            {
                return "N/A";
            }

            if (number % 100 >= 11 && number % 100 <= 13)
            {
                return $"{number}th";
            }
                

            return (number % 10) switch
            {
                
                1 => $"{number}st",
                2 => $"{number}nd",
                3 => $"{number}rd",
                _ => $"{number}th"
            };
        }

    }
}
