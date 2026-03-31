using Ignyte.MOTB.LoadTests.Helpers;
using NBomber.CSharp;

namespace Ignyte.MOTB.LoadTests.Scenarios;

public static class S4_TournamentWorkflowScenario
{
    public static void Run(LoadTestSettings settings)
    {
        if (settings.TournamentKey == Guid.Empty || settings.GroupKey == Guid.Empty || settings.GroupToTournamentKey == Guid.Empty)
        {
            Console.Error.WriteLine("ERROR: Set TournamentKey, GroupKey and GroupToTournamentKey in LoadTestSettings.json before running S4.");
            return;
        }

        var userIndex = 0;

        // End-to-end user journey with lower concurrency (heavier per-user)
        //var maxUsers = Math.Min(settings.UserCount, 500);
        var maxUsers = Math.Min(settings.UserCount, settings.UserCount);

        var scenario = Scenario.Create("tournament_workflow", async context =>
        {
            HttpClient client;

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

            // Step 1: Dashboard
            var dashboard = await Step.Run("dashboard", context, async () =>
            {
                var response = await client.GetAsync("/customer/dashboard");
                return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
            });
            if (dashboard.IsError) return dashboard;
            await Task.Delay(Random.Shared.Next(2000, 5000));

            // Step 2: Browse groups
            var groups = await Step.Run("browse_groups", context, async () =>
            {
                var response = await client.GetAsync("/customer/groups");
                return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
            });
            if (groups.IsError) return groups;
            await Task.Delay(Random.Shared.Next(2000, 5000));

            // Step 3: Join tournament page
            var joinTournament = await Step.Run("join_tournament", context, async () =>
            {
                var response = await client.GetAsync($"/customer/jointournament/{settings.GroupKey}");
                return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
            });
            if (joinTournament.IsError) return joinTournament;
            await Task.Delay(Random.Shared.Next(2000, 5000));

            // Step 4: Create entry page
            var createEntry = await Step.Run("create_traditional_entry_page", context, async () =>
            {
                var response = await client.GetAsync($"/customer/traditionalEntry/{settings.GroupToTournamentKey}");
                return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
            });
            if (createEntry.IsError) return createEntry;
            await Task.Delay(Random.Shared.Next(2000, 5000));

            // Step 5: View bracket
            var viewBracket = await Step.Run("view_bracket", context, async () =>
            {
                var response = await client.GetAsync($"/customer/tournamentbracket/view/{settings.TournamentKey}");
                return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
            });
            if (viewBracket.IsError) return viewBracket;
            await Task.Delay(Random.Shared.Next(2000, 5000));

            // Step 6: Check leaderboards
            var leaderboards = await Step.Run("leaderboards", context, async () =>
            {
                var response = await client.GetAsync("/customer/leaderboards");
                return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
            });

            return leaderboards;
        })
        .WithWarmUpDuration(TimeSpan.FromSeconds(settings.WarmUpSeconds))
        .WithLoadSimulations(
            Simulation.RampingConstant(copies: maxUsers, during: TimeSpan.FromSeconds(60)),
            Simulation.KeepConstant(copies: maxUsers, during: TimeSpan.FromSeconds(settings.DurationSeconds - 60))
        );

        NBomberRunner
            .RegisterScenarios(scenario)
            .WithReportFolder("reports/S4_TournamentWorkflow")
            .Run();
    }
}
