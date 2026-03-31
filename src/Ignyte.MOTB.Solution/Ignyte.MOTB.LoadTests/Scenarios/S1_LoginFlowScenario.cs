using System.Net;
using System.Text.RegularExpressions;
using NBomber.CSharp;
using NBomber.Http;

namespace Ignyte.MOTB.LoadTests.Scenarios;

public static partial class S1_LoginFlowScenario
{
    public static void Run(LoadTestSettings settings)
    {
        var userIndex = 0;

        var scenario = Scenario.Create("login_flow", async context =>
        {
            var index = Interlocked.Increment(ref userIndex) % settings.UserCount + 1;
            var identifier = settings.GetUsername(index);

            var handler = new HttpClientHandler
            {
                CookieContainer = new CookieContainer(),
                AllowAutoRedirect = false,
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            };
            using var client = new HttpClient(handler) { BaseAddress = new Uri(settings.BaseUrl) };

            // Step 1: GET /login — extract anti-forgery token
            var getLogin = await Step.Run("get_login_page", context, async () =>
            {
                var response = await client.GetAsync("/login");
                var html = await response.Content.ReadAsStringAsync();
                var token = AntiForgeryTokenRegex().Match(html);

                if (token.Success)
                    context.ScenarioInstanceData["token"] = token.Groups[1].Value;

                return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
            });

            if (getLogin.IsError) return Response.Fail();

            // Step 2: POST /login with credentials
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

                var content = new FormUrlEncodedContent(formData);
                var response = await client.PostAsync("/login", content);

                return response.StatusCode switch
                {
                    HttpStatusCode.Redirect or HttpStatusCode.MovedPermanently
                        => Response.Ok(statusCode: ((int)response.StatusCode).ToString()),
                    HttpStatusCode.TooManyRequests
                        => Response.Ok(statusCode: "429", message: "Rate limited"),
                    _
                        => Response.Fail(statusCode: ((int)response.StatusCode).ToString())
                };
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
    }

    [GeneratedRegex("""__RequestVerificationToken[^>]*value="([^"]+)""")]
    private static partial Regex AntiForgeryTokenRegex();
}
