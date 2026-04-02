using System.Net;
using System.Text.RegularExpressions;
using NBomber.CSharp;
using NBomber.Http;

namespace Ignyte.MOTB.LoadTests.Scenarios;

public static partial class S1_LoginFlowScenario
{
    private static int _loginOk;
    private static int _rateLimited;
    private static int _loginFailed;

    public static void Run(LoadTestSettings settings)
    {
        var userIndex = 0;
        _loginOk = 0;
        _rateLimited = 0;
        _loginFailed = 0;

        // Shared handler — pools TCP connections, no per-iteration socket creation.
        // UseCookies=false: we pass cookies manually between GET and POST within each iteration.
        var sharedHandler = new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            MaxConnectionsPerServer = settings.UserCount,
            AllowAutoRedirect = false,
            UseCookies = false,
            SslOptions = { RemoteCertificateValidationCallback = (_, _, _, _) => true }
        };

        var scenario = Scenario.Create("login_flow", async context =>
        {
            var index = Interlocked.Increment(ref userIndex);
            var identifier = settings.GetUsername(index % settings.UserCount + 1);

            using var client = new HttpClient(sharedHandler, disposeHandler: false)
            {
                BaseAddress = new Uri(settings.BaseUrl)
            };

            // Step 1: GET /login — extract anti-forgery token + cookies
            string cookies = "";
            var getLogin = await Step.Run("get_login_page", context, async () =>
            {
                var request = new HttpRequestMessage(HttpMethod.Get, "/login");
                var response = await client.SendAsync(request);
                var html = await response.Content.ReadAsStringAsync();

                // Extract antiforgery token from HTML
                var token = AntiForgeryTokenRegex().Match(html);
                if (token.Success)
                    context.ScenarioInstanceData["token"] = token.Groups[1].Value;

                // Capture Set-Cookie headers to forward to POST
                if (response.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders))
                {
                    cookies = string.Join("; ", setCookieHeaders
                        .Select(h => h.Split(';')[0])); // take only name=value, strip attributes
                }

                return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
            });

            if (getLogin.IsError) return Response.Fail();

            // Step 2: POST /login with credentials + cookies from step 1
            var postLogin = await Step.Run("post_login", context, async () =>
            {
                var formData = new Dictionary<string, string>
                {
                    ["loginModel.Identifier"] = identifier,
                    ["loginModel.Password"] = settings.Password,
                    ["_handler"] = "loginform"
                };

                if (context.ScenarioInstanceData.TryGetValue("token", out var tokenObj))
                    formData["__RequestVerificationToken"] = (string)tokenObj;

                var request = new HttpRequestMessage(HttpMethod.Post, "/login")
                {
                    Content = new FormUrlEncodedContent(formData)
                };

                // Forward cookies from GET response (antiforgery cookie required)
                if (!string.IsNullOrEmpty(cookies))
                    request.Headers.TryAddWithoutValidation("Cookie", cookies);

                var response = await client.SendAsync(request);

                switch (response.StatusCode)
                {
                    case HttpStatusCode.Redirect or HttpStatusCode.MovedPermanently:
                        Interlocked.Increment(ref _loginOk);
                        return Response.Ok(statusCode: "302", message: "Login success");

                    case HttpStatusCode.TooManyRequests:
                        Interlocked.Increment(ref _rateLimited);
                        return Response.Ok(statusCode: "429", message: "Rate limited");

                    default:
                        Interlocked.Increment(ref _loginFailed);
                        return Response.Fail(
                            statusCode: ((int)response.StatusCode).ToString(),
                            message: $"Unexpected: {response.StatusCode}");
                }
            });

            return postLogin;
        })
        .WithWarmUpDuration(TimeSpan.FromSeconds(settings.WarmUpSeconds))
        .WithLoadSimulations(
            Simulation.RampingConstant(copies: settings.UserCount, during: TimeSpan.FromSeconds(60)),
            Simulation.KeepConstant(copies: settings.UserCount, during: TimeSpan.FromSeconds(settings.DurationSeconds - 60))
        );

        NBomberRunner
            .RegisterScenarios(scenario)
            .WithReportFolder("reports/S1_LoginFlow")
            .Run();

        // Print login breakdown after test completes
        Console.WriteLine();
        Console.WriteLine("╔══════════════════════════════════════╗");
        Console.WriteLine("║       LOGIN RESULT BREAKDOWN         ║");
        Console.WriteLine("╠══════════════════════════════════════╣");
        Console.WriteLine($"║  Login success (302):  {_loginOk,10}  ║");
        Console.WriteLine($"║  Rate limited (429):   {_rateLimited,10}  ║");
        Console.WriteLine($"║  Failed (other):       {_loginFailed,10}  ║");
        Console.WriteLine($"║  Total POST /login:    {_loginOk + _rateLimited + _loginFailed,10}  ║");
        Console.WriteLine("╚══════════════════════════════════════╝");

        sharedHandler.Dispose();
    }

    [GeneratedRegex("""__RequestVerificationToken[^>]*value="([^"]+)""")]
    private static partial Regex AntiForgeryTokenRegex();
}
