using Ignyte.MOTB.Blazor.Server.Components.Layout.Model;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace Ignyte.MOTB.Blazor.Server.Components.Layout
{
    public partial class HeaderAdmin : CustomComponentBase
    {
        private AuthenticationState authState = null!;

        protected override async Task OnInitializedAsync()
        {
            authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        }

        private string GetClaim(string claimType)
        {
            return authState.User.FindFirst(claimType)?.Value ?? "N/A";
        }

        private IEnumerable<string> GetRoles()
        {
            return authState.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
        }

        private string GetInitials()
        {
            return InitialsService.GetInitials(authState);
        }
    }
}
