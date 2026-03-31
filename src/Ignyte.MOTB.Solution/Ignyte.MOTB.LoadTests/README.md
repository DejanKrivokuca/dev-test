# MOTB Load Test Suite (NBomber)

Stress testing tool for the MOTB application using [NBomber](https://nbomber.com/) — simulates up to 1000+ concurrent authenticated users across 4 scenarios.

## Prerequisites

1. **Server running** on a known base URL (default: `https://localhost:5001`)
2. **Environment variable** with test user password:

```powershell
# PowerShell (current session)
$env:LOADTEST_PASSWORD = "YourTestPass123!"

# PowerShell (persistent, survives restart)
[Environment]::SetEnvironmentVariable("LOADTEST_PASSWORD", "YourTestPass123!", "User")

# Bash
export LOADTEST_PASSWORD="YourTestPass123!"
```

3. **Seed test users** before running any scenario (see Commands below)
4. **For S4 (Tournament Workflow):** Set `TournamentKey` and `GroupKey` GUIDs in `Config/LoadTestSettings.json`

## Configuration

Edit `Config/LoadTestSettings.json`:

| Setting | Default | Description |
|---------|---------|-------------|
| `BaseUrl` | `https://localhost:5001` | Target server URL |
| `UserCount` | `100` | Number of virtual users (configurable up to 1000+) |
| `DurationSeconds` | `300` | Test duration in seconds |
| `WarmUpSeconds` | `10` | Warm-up period before measurement |
| `UserPrefix` | `loadtest_user_` | Username prefix for seeded users |
| `ConnectionString` | local MOTB DB | SQL Server connection for seeding |
| `TournamentKey` | empty GUID | Required for S4 scenario |
| `GroupKey` | empty GUID | Required for S4 scenario |

## Commands

```bash
# Seed test users (default count from settings)
dotnet run --project Ignyte.MOTB.LoadTests.csproj -- seed

# Seed specific count
dotnet run --project Ignyte.MOTB.LoadTests.csproj -- seed --count 1000

# Run a specific scenario
dotnet run --project Ignyte.MOTB.LoadTests.csproj -- run S1

# Run all scenarios sequentially
dotnet run --project Ignyte.MOTB.LoadTests.csproj -- run ALL

# Remove all test users from database
dotnet run --project Ignyte.MOTB.LoadTests.csproj -- cleanup
```

## Scenarios

### S1 — Login Flow
**Tests:** Raw login throughput — concurrent POST /login with anti-forgery token handling.

- Ramps from 0 to `UserCount` users over 60s, then sustains for remaining duration
- Measures: requests/sec, latency p50/p95/p99, error rate
- Key bottleneck: PBKDF2 password hashing (250K iterations, CPU-bound)

### S2 — Authenticated Browsing
**Tests:** Page load performance for logged-in users navigating the app.

- Each user browses: Dashboard → Tournaments → Leaderboards → Groups
- 1-3s think-time between pages
- Constant `UserCount` users for full duration
- Measures: per-page latency, throughput, error rate

### S3 — SignalR Chat Load
**Tests:** WebSocket connection capacity and message throughput on chat hubs.

- Connects to `/SocialGroupChatHub`, registers, sends messages every 5-10s
- Ramps connections over 120s, then sustains
- Measures: connection success rate, message send latency, receive count
- Known: may surface `Dictionary` thread-safety bug in hub code

### S4 — Tournament Bracket Workflow
**Tests:** End-to-end user journey (most realistic scenario).

- Flow: Login → Dashboard → Groups → Join Tournament → Create Entry → View Bracket → Leaderboards
- 2-5s think-time between steps
- Capped at 500 concurrent users (heavier per-user load)
- Requires valid `TournamentKey` and `GroupKey` in settings

## Reports

NBomber generates HTML reports in `reports/` subfolder per scenario:
- `reports/S1_LoginFlow/`
- `reports/S2_AuthenticatedBrowsing/`
- `reports/S3_SignalRChat/`
- `reports/S4_TournamentWorkflow/`

Each report includes latency percentiles (p50, p95, p99), throughput, error rates, and step-level breakdown.

## Project Structure

```
Ignyte.MOTB.LoadTests/
├── Config/
│   └── LoadTestSettings.json       # Test configuration
├── Data/
│   └── TestUserSeeder.cs           # SQL-based user seed/cleanup
├── Helpers/
│   ├── AuthHelper.cs               # Login + cookie extraction
│   └── SignalRHelper.cs            # Hub connection factory
├── Scenarios/
│   ├── S1_LoginFlowScenario.cs
│   ├── S2_AuthenticatedBrowsingScenario.cs
│   ├── S3_SignalRChatScenario.cs
│   └── S4_TournamentWorkflowScenario.cs
├── LoadTestSettings.cs             # Settings POCO
├── Program.cs                      # CLI entry point
└── README.md
```

## Test User Details

- Username pattern: `loadtest_user_0001` through `loadtest_user_{N}`
- Email pattern: `loadtest_user_0001@test.com` through `loadtest_user_{N}@test.com`
- Role: Customer
- Password: from `LOADTEST_PASSWORD` environment variable (never hardcoded)
- Source column: `LoadTestSeeder` (easy to identify in DB)
- Seeder is idempotent — safe to run multiple times
