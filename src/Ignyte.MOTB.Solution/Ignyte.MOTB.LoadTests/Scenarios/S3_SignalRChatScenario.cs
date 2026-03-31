using Ignyte.MOTB.LoadTests.Helpers;
using Microsoft.AspNetCore.SignalR.Client;
using NBomber.CSharp;

namespace Ignyte.MOTB.LoadTests.Scenarios;

public static class S3_SignalRChatScenario
{
    private const string HubPath = "/SocialGroupChatHub";

    public static void Run(LoadTestSettings settings)
    {
        var userIndex = 0;
        var messagesReceived = 0;

        var scenario = Scenario.Create("signalr_chat_load", async context =>
        {
            HubConnection connection;
            string username;

            // Connect once per virtual user
            if (!context.ScenarioInstanceData.TryGetValue("hub_connection", out var existing))
            {
                var index = Interlocked.Increment(ref userIndex) % settings.UserCount + 1;
                username = settings.GetUsername(index);
                context.ScenarioInstanceData["username"] = username;

                // Login first to get auth cookies
                HttpClient client;
                try
                {
                    client = await AuthHelper.LoginAsync(settings.BaseUrl, username, settings.Password);
                    context.ScenarioInstanceData["http_client"] = client;
                }
                catch
                {
                    return Response.Fail(message: "Login failed");
                }

                var cookies = SignalRHelper.GetCookies(client);
                if (cookies == null)
                    return Response.Fail(message: "No cookies after login");

                connection = SignalRHelper.CreateHubConnection(settings.BaseUrl, HubPath, cookies);
                connection.On("ReceiveMessage", () =>
                {
                    Interlocked.Increment(ref messagesReceived);
                });

                // Step 1: Connect to hub
                var connectResult = await Step.Run("connect_hub", context, async () =>
                {
                    await connection.StartAsync();
                    return connection.State == HubConnectionState.Connected
                        ? Response.Ok()
                        : Response.Fail();
                });

                if (connectResult.IsError) return connectResult;

                context.ScenarioInstanceData["hub_connection"] = connection;

                // Step 2: Register
                await Step.Run("register", context, async () =>
                {
                    await connection.InvokeAsync("Register", username);
                    return Response.Ok();
                });
            }
            else
            {
                connection = (HubConnection)existing;
                username = (string)context.ScenarioInstanceData["username"];
            }

            // Step 3: Send a message
            var sendResult = await Step.Run("send_message", context, async () =>
            {
                await connection.InvokeAsync("SendMessage");
                return Response.Ok();
            });

            // Think-time: 5-10 seconds between messages
            await Task.Delay(Random.Shared.Next(5000, 10000));

            return sendResult;
        })
        .WithWarmUpDuration(TimeSpan.FromSeconds(settings.WarmUpSeconds))
        .WithLoadSimulations(
            Simulation.RampingConstant(copies: settings.UserCount, during: TimeSpan.FromSeconds(120)),
            Simulation.KeepConstant(copies: settings.UserCount, during: TimeSpan.FromSeconds(settings.DurationSeconds - 120))
        );

        NBomberRunner
            .RegisterScenarios(scenario)
            .WithReportFolder("reports/S3_SignalRChat")
            .Run();

        Console.WriteLine($"Total messages received across all clients: {messagesReceived}");
    }
}
