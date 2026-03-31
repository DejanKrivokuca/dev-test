namespace Ignyte.MOTB.LoadTests;

public class LoadTestSettings
{
    public string BaseUrl { get; set; } = "https://localhost:5001";
    public int UserCount { get; set; } = 100;
    public int DurationSeconds { get; set; } = 300;
    public int WarmUpSeconds { get; set; } = 10;
    public string UserPrefix { get; set; } = "loadtest_user_";
    public string ConnectionString { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Guid TournamentKey { get; set; }
    public Guid GroupKey { get; set; }
    public Guid GroupToTournamentKey { get; set; }

    public string GetEmail(int index) => $"{UserPrefix}{index:D4}@test.com";
    public string GetUsername(int index) => $"{UserPrefix}{index:D4}";
}
