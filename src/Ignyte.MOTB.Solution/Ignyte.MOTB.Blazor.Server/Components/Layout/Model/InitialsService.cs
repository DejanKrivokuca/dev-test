using Microsoft.AspNetCore.Components.Authorization;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace Ignyte.MOTB.Blazor.Server.Components.Layout.Model
{
    public class InitialsService
    {
        public static string GetInitials(AuthenticationState authState)
        {
            var firstName = GetClaim(authState, ClaimTypes.GivenName);
            var lastName = GetClaim(authState, ClaimTypes.Surname);
            var userName = GetClaim(authState, ClaimTypes.Name);
            var firstInitial = !string.IsNullOrEmpty(firstName) ? firstName[0].ToString().ToUpper() : "";
            var lastInitial = !string.IsNullOrEmpty(lastName) ? lastName[0].ToString().ToUpper() : "";

            if (string.IsNullOrEmpty(firstInitial) && string.IsNullOrEmpty(lastInitial) && !string.IsNullOrEmpty(userName))
            {
                firstInitial = userName[0].ToString().ToUpper();
            }

            return $"{firstInitial}{lastInitial}";
        }

        private static string GetClaim(AuthenticationState authState, string claimType)
        {
            return authState.User.FindFirst(claimType)?.Value ?? "N/A";
        }
    }
}
