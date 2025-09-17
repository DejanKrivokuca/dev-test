using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Ignyte.MOTB.Blazor.Server.Controllers
{
    [Route("[controller]")]
    public class LogoutController : Controller
    {
        private readonly ILogger<LogoutController> _logger;

        public LogoutController(ILogger<LogoutController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                if (User.Identity is not null && User.Identity.IsAuthenticated)
                {
                    await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);

                    // Explicit cookie delete
                    Response.Cookies.Delete(".AspNetCore.Identity.Application", new CookieOptions { Path = "/" });
                    Response.Cookies.Delete(".AspNetCore.Identity.External", new CookieOptions { Path = "/" });
                    Response.Cookies.Delete(".AspNetCore.Identity.TwoFactor", new CookieOptions { Path = "/" });

                    _logger.LogInformation("User successfully signed out");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during sign out process");
            }

            // Home page redirection
            return Redirect("/");
        }

        [HttpPost]
        public async Task<IActionResult> Post()
        {
            return await Index();
        }
    }
}