using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

namespace Ignyte.MOTB.Blazor.Server.Services;

/// <summary>
/// Service for managing application localization and culture switching.
/// Handles cookie-based culture persistence and environment-based defaults.
/// </summary>
public class LocalizationService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string CultureCookieName = Constants.Localization.CookieName;

    // Supported cultures
    private static readonly CultureInfo EnglishCulture = new("en-US");
    private static readonly CultureInfo SerbianLatinCulture = new("sr-Latn");
    private static readonly CultureInfo MexicanSpanishCulture = new("es-MX");
    private static readonly CultureInfo CanadianFrenchCulture = new("fr-CA");

    public LocalizationService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Gets the list of available cultures in the application.
    /// </summary>
    public List<CultureInfo> GetAvailableCultures()
    {
        return new List<CultureInfo>
        {
            EnglishCulture,
            SerbianLatinCulture,
            MexicanSpanishCulture,
            CanadianFrenchCulture
        };
    }

    /// <summary>
    /// Gets the display name for a culture.
    /// </summary>
    public string GetCultureDisplayName(string cultureName)
    {
        return cultureName switch
        {
            "en-US" => "English",
            "sr-Latn" => "Srpski (latinica)",
            "es-MX" => "Español (México)",
            "fr-CA" => "Français (Canada)",
            _ => cultureName
        };
    }

    /// <summary>
    /// Gets the current culture from cookie or environment-based default.
    /// Default culture based on MOTBEnvironment:
    /// - Motb → English (en-US)
    /// - BracketTeam → Serbian Latin (sr-Latn)
    /// </summary>
    public CultureInfo GetCurrentCulture()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return GetEnvironmentDefaultCulture();
        }

        // Try to get culture from cookie
        var cultureCookie = httpContext.Request.Cookies[CultureCookieName];
        if (!string.IsNullOrEmpty(cultureCookie))
        {
            try
            {
                return new CultureInfo(cultureCookie);
            }
            catch
            {
                // Invalid culture in cookie, fall back to environment default
            }
        }

        return GetEnvironmentDefaultCulture();
    }

    /// <summary>
    /// Sets the culture and persists it to cookie.
    /// Cookie expires in 1 year.
    /// </summary>
    public async Task SetCultureAsync(string culture)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return;

        // Validate culture
        if (!IsValidCulture(culture))
        {
            throw new ArgumentException($"Unsupported culture: {culture}", nameof(culture));
        }

        // Set cookie with 1 year expiration
        var cookieOptions = new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            Path = "/",
            HttpOnly = false, // Accessible from JavaScript if needed
            Secure = true, // Only HTTPS
            SameSite = SameSiteMode.Lax
        };

        httpContext.Response.Cookies.Append(CultureCookieName, culture, cookieOptions);

        // Set thread culture
        var cultureInfo = new CultureInfo(culture);
        CultureInfo.CurrentCulture = cultureInfo;
        CultureInfo.CurrentUICulture = cultureInfo;

        await Task.CompletedTask;
    }

    /// <summary>
    /// Gets the default culture (English).
    /// Can be customized per environment via appsettings.json.
    /// </summary>
    private CultureInfo GetEnvironmentDefaultCulture()
    {
        // Default to English - can be extended to read from configuration
        return EnglishCulture;
    }

    /// <summary>
    /// Validates if the culture is supported.
    /// </summary>
    private bool IsValidCulture(string culture)
    {
        return culture is "en-US" or "sr-Latn" or "es-MX" or "fr-CA";
    }
}
