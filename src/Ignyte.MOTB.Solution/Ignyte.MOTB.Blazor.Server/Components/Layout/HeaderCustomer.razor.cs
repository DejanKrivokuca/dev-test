using Ignyte.MOTB.Blazor.Server.Components.Layout.Model;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace Ignyte.MOTB.Blazor.Server.Components.Layout
{
    public partial class HeaderCustomer
    {
        private AuthenticationState authState = null!;

        private bool _isEmailConfirmed = true;
        private string _restrictedCss => _isEmailConfirmed ? "" : "text-muted";
        private string _restrictedActiveClass => _isEmailConfirmed ? "menu-link active-header-link" : "menu-link";
        private const string ConfirmationPath = "/customer/emailconfirmationneeded";

        protected override async Task OnInitializedAsync()
        {
            authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();

            var emailConfirmedClaim = authState.User.FindFirst("EmailConfirmed");
            _isEmailConfirmed = emailConfirmedClaim == null || emailConfirmedClaim.Value == bool.TrueString;
        }

        private string RestrictedHref(string originalHref)
            => _isEmailConfirmed ? originalHref : ConfirmationPath;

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
