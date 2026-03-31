using Ignyte.MOTB.LoadTests;
using Ignyte.MOTB.LoadTests.Data;
using Ignyte.MOTB.LoadTests.Scenarios;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("Config/LoadTestSettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build();

var settings = new LoadTestSettings();
configuration.GetSection("LoadTest").Bind(settings);

// Password from environment variable — never hardcoded
settings.Password = Environment.GetEnvironmentVariable("LOADTEST_PASSWORD") ?? string.Empty;

if (args.Length == 0)
{
    PrintUsage();
    return;
}

var command = args[0].ToLower();

switch (command)
{
    case "seed":
        var seedCount = settings.UserCount;
        if (args.Length > 1 && args[1] == "--count" && args.Length > 2)
            int.TryParse(args[2], out seedCount);

        if (string.IsNullOrEmpty(settings.Password))
        {
            Console.Error.WriteLine("ERROR: Set LOADTEST_PASSWORD environment variable before seeding.");
            return;
        }

        await TestUserSeeder.SeedUsersAsync(settings, seedCount);
        break;

    case "cleanup":
        await TestUserSeeder.CleanupUsersAsync(settings);
        break;

    case "run":
        if (args.Length < 2)
        {
            Console.Error.WriteLine("ERROR: Specify scenario: S1, S2, S3, S4, or ALL");
            return;
        }

        if (string.IsNullOrEmpty(settings.Password))
        {
            Console.Error.WriteLine("ERROR: Set LOADTEST_PASSWORD environment variable before running tests.");
            return;
        }

        var scenario = args[1].ToUpper();
        RunScenario(scenario, settings);
        break;

    default:
        PrintUsage();
        break;
}

static void RunScenario(string scenario, LoadTestSettings settings)
{
    switch (scenario)
    {
        case "S1":
            S1_LoginFlowScenario.Run(settings);
            break;
        case "S2":
            S2_AuthenticatedBrowsingScenario.Run(settings);
            break;
        case "S3":
            S3_SignalRChatScenario.Run(settings);
            break;
        case "S4":
            S4_TournamentWorkflowScenario.Run(settings);
            break;
        case "ALL":
            S1_LoginFlowScenario.Run(settings);
            S2_AuthenticatedBrowsingScenario.Run(settings);
            S3_SignalRChatScenario.Run(settings);
            S4_TournamentWorkflowScenario.Run(settings);
            break;
        default:
            Console.Error.WriteLine($"Unknown scenario: {scenario}. Use S1, S2, S3, S4, or ALL.");
            break;
    }
}

static void PrintUsage()
{
    Console.WriteLine("""
        MOTB Load Test Suite (NBomber)
        ==============================

        Prerequisites:
          Set environment variable: LOADTEST_PASSWORD=<your-test-password>
            PowerShell: $env:LOADTEST_PASSWORD = "YourPass123!"
            Bash:       export LOADTEST_PASSWORD="YourPass123!"

        Commands:
          seed [--count N]    Seed test users (default: from settings, override with --count)
          cleanup             Remove all loadtest_user_* users from database
          run <scenario>      Run a load test scenario

        Scenarios:
          S1    Login Flow — concurrent login throughput
          S2    Authenticated Browsing — page load under load
          S3    SignalR Chat — WebSocket connections & messaging
          S4    Tournament Workflow — end-to-end user journey
          ALL   Run all scenarios sequentially

        Examples:
          dotnet run -- seed
          dotnet run -- seed --count 1000
          dotnet run -- run S1
          dotnet run -- run ALL
          dotnet run -- cleanup
        """);
}
