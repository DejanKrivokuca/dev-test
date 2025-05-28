using Csla;
using System.Security.Claims;

namespace Ignyte.MOTB.BusinessLayer.Service
{
    internal class UserService
    {
        public static Guid CurrentUserId(ApplicationContext applicationContext)
        {
            Guid userId = Guid.Empty;
            Guid.TryParse(applicationContext.Principal.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value ?? string.Empty, out userId);
            return userId;
        }

        public static string CurrentUserName(ApplicationContext applicationContext)
        {
            var userName = applicationContext.Principal.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value ?? string.Empty;
            return userName;
        }

        public static string CurrentUserRole(ApplicationContext applicationContext)
        {
            var userRole = applicationContext.Principal.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value ?? string.Empty;
            return userRole;
        }
    }
}
