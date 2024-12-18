using Csla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.Service
{
    internal class UserService
    {
        public static Guid CurrentUserId(ApplicationContext applicationContext)
        {
            Guid userId = Guid.Empty;
            Guid.TryParse(applicationContext.Principal.Claims?.FirstOrDefault(x => x.Type == "UserID")?.Value ?? string.Empty, out userId);
            return userId;
        }
    }
}
