using System.Net;
using System.Text.RegularExpressions;

namespace Ignyte.MOTB.LoadTests.Helpers;

public static partial class AuthHelper
{
    /// <summary>
    /// Performs login and returns an HttpClient with the auth cookie set.
    /// Handles anti-forgery token extraction from the login page.
    /// </summary>
    public static async Task<HttpClient> LoginAsync(string baseUrl, string identifier, string password)
    {
        var cookieContainer = new CookieContainer();
        var handler = new HttpClientHandler
        {
            CookieContainer = cookieContainer,
            AllowAutoRedirect = false, // We handle redirects manually to capture cookies
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true // Dev cert
        };

        var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };

        // Step 1: GET /login to extract anti-forgery token
        var loginPage = await client.GetAsync("/login");
        var html = await loginPage.Content.ReadAsStringAsync();

        var token = ExtractAntiForgeryToken(html);

        // Step 2: POST /login with form data
        var formData = new Dictionary<string, string>
        {
            ["loginModel.Identifier"] = identifier,
            ["loginModel.Password"] = password,
            ["_handler"] = "loginform"
        };

        if (token != null)
            formData["__RequestVerificationToken"] = token;

        var content = new FormUrlEncodedContent(formData);
        var response = await client.PostAsync("/login", content);

        // Expect 302 redirect on successful login
        if (response.StatusCode != HttpStatusCode.Redirect &&
            response.StatusCode != HttpStatusCode.MovedPermanently)
        {
            throw new InvalidOperationException(
                $"Login failed for {identifier}. Status: {response.StatusCode}");
        }

        // Follow redirect to set all cookies
        var redirectUrl = response.Headers.Location?.ToString();
        if (redirectUrl != null)
        {
            await client.GetAsync(redirectUrl);
        }

        return client;
    }

    /// <summary>
    /// Creates an HttpClient with cookie support for NBomber scenarios.
    /// Does NOT perform login — use for manual cookie management.
    /// </summary>
    public static HttpClient CreateClientWithCookies(string baseUrl)
    {
        var handler = new HttpClientHandler
        {
            CookieContainer = new CookieContainer(),
            AllowAutoRedirect = true,
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };

        return new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
    }

    private static string? ExtractAntiForgeryToken(string html)
    {
        var match = AntiForgeryTokenRegex().Match(html);
        return match.Success ? match.Groups[1].Value : null;
    }

    [GeneratedRegex("""__RequestVerificationToken[^>]*value="([^"]+)""")]
    private static partial Regex AntiForgeryTokenRegex();
}
