using System.Net;
using Ignyte.MOTB.LoadTests.Helpers;
using NBomber.CSharp;

namespace Ignyte.MOTB.LoadTests.Scenarios;

public static class S2_AuthenticatedBrowsingScenario
{
    private static readonly string[] Pages =
    [
        "/customer/dashboard",
        "/customer/tournaments",
        "/customer/leaderboards",
        "/customer/groups"
    ];

    public static void Run(LoadTestSettings settings)
    {
        var userIndex = 0;

        var scenario = Scenario.Create("authenticated_browsing", async context =>
        {
            HttpClient client;

            // Login once per virtual user, reuse client with cookies
            if (!context.ScenarioInstanceData.TryGetValue("http_client", out var existing))
            {
                var index = Interlocked.Increment(ref userIndex) % settings.UserCount + 1;
                var username = settings.GetUsername(index);

                try
                {
                    client = await AuthHelper.LoginAsync(settings.BaseUrl, username, settings.Password);
                    context.ScenarioInstanceData["http_client"] = client;
                }
                catch
                {
                    return Response.Fail(message: "Login failed");
                }
            }
            else
            {
                client = (HttpClient)existing;
            }

            // Browse pages sequentially with think-time
            foreach (var page in Pages)
            {
                var stepName = page.Replace("/customer/", "browse_");

                var result = await Step.Run(stepName, context, async () =>
                {
                    var response = await client.GetAsync(page);
                    return response.IsSuccessStatusCode
                        ? Response.Ok(statusCode: ((int)response.StatusCode).ToString())
                        : Response.Fail(statusCode: ((int)response.StatusCode).ToString());
                });

                if (result.IsError) return result;

                // Think-time: 1-3 seconds between pages
                await Task.Delay(Random.Shared.Next(1000, 3000));
            }

            return Response.Ok();
        })
        .WithWarmUpDuration(TimeSpan.FromSeconds(settings.WarmUpSeconds))
        .WithLoadSimulations(
            Simulation.KeepConstant(copies: settings.UserCount, during: TimeSpan.FromSeconds(settings.DurationSeconds))
        );

        NBomberRunner
            .RegisterScenarios(scenario)
            .WithReportFolder("reports/S2_AuthenticatedBrowsing")
            .Run();
    }
}
