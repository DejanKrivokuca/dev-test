using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Ignyte.MOTB.Blazor.Server.Controllers;

/// <summary>
/// Controller for handling culture/language switching via cookie.
/// </summary>
[Route("[controller]/[action]")]
public class CultureController : Controller
{
    private const string CultureCookieName = Constants.Localization.CookieName;

    /// <summary>
    /// Sets the culture cookie and redirects to the return URL.
    /// </summary>
    /// <param name="culture">Culture code (e.g., "en-US", "sr-Latn")</param>
    /// <param name="redirectUri">URL to redirect to after setting culture</param>
    [HttpGet]
    public IActionResult Set(string culture, string redirectUri = "/")
    {
        if (string.IsNullOrEmpty(culture))
        {
            return BadRequest("Culture parameter is required");
        }

        // Validate culture
        if (!IsValidCulture(culture))
        {
            return BadRequest($"Unsupported culture: {culture}");
        }

        // Set culture cookie using ASP.NET Core's format
        // Format: c=CULTURE|uic=UI_CULTURE
        Response.Cookies.Append(
            CultureCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                Path = "/",
                HttpOnly = false, // Accessible from JavaScript if needed
                Secure = true, // HTTPS only
                SameSite = SameSiteMode.Lax
            }
        );

        // Redirect back to the original page
        return LocalRedirect(redirectUri);
    }

    /// <summary>
    /// Validates if the culture is supported.
    /// </summary>
    private bool IsValidCulture(string culture)
    {
        return culture is "en-US" or "sr-Latn" or "es-MX" or "fr-CA";
    }
}
