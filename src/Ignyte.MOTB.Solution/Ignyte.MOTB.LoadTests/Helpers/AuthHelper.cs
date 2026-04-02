using System.Net;
using System.Text.RegularExpressions;

namespace Ignyte.MOTB.LoadTests.Helpers;

public static partial class AuthHelper
{
    /// <summary>
    /// Performs login and returns an HttpClient with the auth cookie set.
    /// Uses HttpClientHandler for reliable cookie handling.
    /// Retries on 429 (rate limited) with exponential backoff.
    /// </summary>
    public static async Task<HttpClient> LoginAsync(string baseUrl, string identifier, string password, int maxRetries = 10)
    {
        for (var attempt = 0; attempt <= maxRetries; attempt++)
        {
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler
            {
                CookieContainer = cookieContainer,
                AllowAutoRedirect = false,
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            };

            var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };

            try
            {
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

                if (response.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.MovedPermanently)
                {
                    // Follow redirect to set all cookies
                    var redirectUrl = response.Headers.Location?.ToString();
                    if (redirectUrl != null)
                        await client.GetAsync(redirectUrl);

                    return client; // caller owns this client
                }

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    client.Dispose();
                    await Task.Delay(500 * (attempt + 1)); // backoff: 500ms, 1s, 1.5s, ...
                    continue;
                }

                throw new InvalidOperationException(
                    $"Login failed for {identifier}. Status: {response.StatusCode}");
            }
            catch (HttpRequestException) when (attempt < maxRetries)
            {
                // Socket error — retry
                client.Dispose();
                await Task.Delay(500 * (attempt + 1));
            }
        }

        throw new InvalidOperationException(
            $"Login failed for {identifier} after {maxRetries} retries.");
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
