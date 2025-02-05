using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public abstract class CustomComponentBase : ComponentBase
    {
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected async Task<string> GetUserName()
        {
            var user = (await AuthenticationStateTask!).User;
            return user.Identity?.Name ?? string.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected async Task<Guid> GetUserId()
        {
            var user = (await AuthenticationStateTask!).User;
            var userid = Guid.Empty;
            Guid.TryParse(user.FindFirst(u => u.Type.Contains(ClaimTypes.NameIdentifier))?.Value, out userid);
            return userid;
        }
    }
}
