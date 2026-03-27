using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.RazorComponents.SharedServices;

namespace Ignyte.MOTB.Blazor.Client.Tests.Services;

[TestFixture]
public class FantasyPickForMeServiceTests
{
    private class TestTeam : IPickableTeam
    {
        public int Seed { get; set; }
        public int FantasyValue { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>
    /// 32-team tournament setup simulating a real bracket.
    /// Seeds 1-16 = favorites (below average), Seeds 17-32 = underdogs (above average).
    /// Average seed = 16.5. Fantasy values decrease as seed increases (top seeds are most expensive).
    /// </summary>
    private static List<TestTeam> CreateStandard32Teams()
    {
        return
        [
            new() { Name = "Team1",  Seed = 1,  FantasyValue = 100 },
            new() { Name = "Team2",  Seed = 2,  FantasyValue = 95 },
            new() { Name = "Team3",  Seed = 3,  FantasyValue = 90 },
            new() { Name = "Team4",  Seed = 4,  FantasyValue = 85 },
            new() { Name = "Team5",  Seed = 5,  FantasyValue = 80 },
            new() { Name = "Team6",  Seed = 6,  FantasyValue = 75 },
            new() { Name = "Team7",  Seed = 7,  FantasyValue = 70 },
            new() { Name = "Team8",  Seed = 8,  FantasyValue = 65 },
            new() { Name = "Team9",  Seed = 9,  FantasyValue = 60 },
            new() { Name = "Team10", Seed = 10, FantasyValue = 55 },
            new() { Name = "Team11", Seed = 11, FantasyValue = 50 },
            new() { Name = "Team12", Seed = 12, FantasyValue = 48 },
            new() { Name = "Team13", Seed = 13, FantasyValue = 45 },
            new() { Name = "Team14", Seed = 14, FantasyValue = 42 },
            new() { Name = "Team15", Seed = 15, FantasyValue = 40 },
            new() { Name = "Team16", Seed = 16, FantasyValue = 38 },
            new() { Name = "Team17", Seed = 17, FantasyValue = 35 },
            new() { Name = "Team18", Seed = 18, FantasyValue = 33 },
            new() { Name = "Team19", Seed = 19, FantasyValue = 30 },
            new() { Name = "Team20", Seed = 20, FantasyValue = 28 },
            new() { Name = "Team21", Seed = 21, FantasyValue = 25 },
            new() { Name = "Team22", Seed = 22, FantasyValue = 23 },
            new() { Name = "Team23", Seed = 23, FantasyValue = 20 },
            new() { Name = "Team24", Seed = 24, FantasyValue = 18 },
            new() { Name = "Team25", Seed = 25, FantasyValue = 16 },
            new() { Name = "Team26", Seed = 26, FantasyValue = 14 },
            new() { Name = "Team27", Seed = 27, FantasyValue = 12 },
            new() { Name = "Team28", Seed = 28, FantasyValue = 10 },
            new() { Name = "Team29", Seed = 29, FantasyValue = 9 },
            new() { Name = "Team30", Seed = 30, FantasyValue = 8 },
            new() { Name = "Team31", Seed = 31, FantasyValue = 7 },
            new() { Name = "Team32", Seed = 32, FantasyValue = 5 }
        ];
    }

    #region AddUnderdogVsFavoritesTeamsUpToBudget

    [Test]
    public void UnderdogVsFavorites_ReturnsNonEmptyList_WhenTeamsAvailable()
    {
        var teams = CreateStandard32Teams();

        var result = FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
            teams, new List<TestTeam>(), 300, 50);

        Assert.That(result, Is.Not.Empty);
    }

    [Test]
    public void UnderdogVsFavorites_DoesNotExceedSalaryCap()
    {
        var teams = CreateStandard32Teams();
        const decimal salaryCap = 250;

        var result = FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
            teams, new List<TestTeam>(), salaryCap, 50);

        Assert.That(result.Sum(t => t.FantasyValue), Is.LessThanOrEqualTo(salaryCap));
    }

    [Test]
    public void UnderdogVsFavorites_AllFavorites_PrioritizesLowSeedTeams()
    {
        var teams = CreateStandard32Teams();
        decimal averageSeed = 16.5m;

        var result = FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
            teams, new List<TestTeam>(), 400, 100);

        Assert.That(result, Is.Not.Empty);
        // With 100% favorites, favorites should be selected first; underdogs only via fallback
        var favorites = result.Where(t => t.Seed <= averageSeed).ToList();
        Assert.That(favorites.Count, Is.GreaterThan(0),
            "Should prioritize favorites when percentage is 100");
        // Favorites should be the majority of selected teams
        Assert.That(favorites.Count, Is.GreaterThanOrEqualTo(result.Count / 2),
            "Favorites should be at least half the selected teams");
    }

    [Test]
    public void UnderdogVsFavorites_AllUnderdogs_PrioritizesHighSeedTeams()
    {
        var teams = CreateStandard32Teams();
        decimal averageSeed = 16.5m;

        var result = FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
            teams, new List<TestTeam>(), 400, 0);

        Assert.That(result, Is.Not.Empty);
        // With 0% favorites, underdogs should be selected first; favorites only via fallback
        var underdogs = result.Where(t => t.Seed >= averageSeed).ToList();
        Assert.That(underdogs.Count, Is.GreaterThan(0),
            "Should prioritize underdogs when percentage is 0");
        // Underdogs should be the majority of selected teams
        Assert.That(underdogs.Count, Is.GreaterThanOrEqualTo(result.Count / 2),
            "Underdogs should be at least half the selected teams");
    }

    [Test]
    public void UnderdogVsFavorites_ThrowsOnInvalidPercentage_Negative()
    {
        var teams = CreateStandard32Teams();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
                teams, new List<TestTeam>(), 100, -1));
    }

    [Test]
    public void UnderdogVsFavorites_ThrowsOnInvalidPercentage_Over100()
    {
        var teams = CreateStandard32Teams();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
                teams, new List<TestTeam>(), 100, 101));
    }

    [Test]
    public void UnderdogVsFavorites_ReturnsNonEmptyList_WhenAllTeamsHaveSameSeed()
    {
        // This was the original bug: teams at the average seed were excluded from both pools
        var teams = new List<TestTeam>
        {
            new() { Name = "A", Seed = 5, FantasyValue = 10 },
            new() { Name = "B", Seed = 5, FantasyValue = 15 },
            new() { Name = "C", Seed = 5, FantasyValue = 20 },
            new() { Name = "D", Seed = 5, FantasyValue = 25 }
        };

        var result = FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
            teams, new List<TestTeam>(), 50, 50);

        Assert.That(result, Is.Not.Empty,
            "Should return teams even when all have the same seed (average seed boundary)");
    }

    [Test]
    public void UnderdogVsFavorites_FallsBackToOtherCategory_WhenDesiredCategoryExhausted()
    {
        // Only favorites available (all low seeds), but requesting 0% favorites (all underdogs)
        var teams = new List<TestTeam>
        {
            new() { Name = "Fav1", Seed = 1, FantasyValue = 10 },
            new() { Name = "Fav2", Seed = 2, FantasyValue = 15 },
            new() { Name = "Fav3", Seed = 3, FantasyValue = 20 },
            new() { Name = "Dog1", Seed = 10, FantasyValue = 200 } // too expensive
        };

        var result = FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
            teams, new List<TestTeam>(), 50, 0);

        Assert.That(result, Is.Not.Empty,
            "Should fall back to other category when desired category has no affordable teams");
    }

    [Test]
    public void UnderdogVsFavorites_PreservesExistingSelection_WhenNewTeamsCanBeAdded()
    {
        var teams = CreateStandard32Teams();
        var existing = new List<TestTeam> { teams[31] }; // Team32, Seed=32, FantasyValue=5

        var result = FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
            teams, existing, 300, 50);

        Assert.That(result.Count, Is.GreaterThan(1));
        Assert.That(result, Does.Contain(teams[31]),
            "Should preserve pre-selected teams");
    }

    [Test]
    public void UnderdogVsFavorites_ResetsAndRetries_WhenNoNewTeamsCanBeAdded()
    {
        var teams = CreateStandard32Teams();
        // Pre-select teams that fill the entire budget: Team1(100) + Team2(95) = 195
        var existing = new List<TestTeam> { teams[0], teams[1] };

        var result = FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
            teams, existing, 195, 50);

        // Should have reset and picked a fresh set since no new teams could be added
        Assert.That(result, Is.Not.Empty);
    }

    [Test]
    public void UnderdogVsFavorites_ReturnsEmptyList_WhenAllTeamsExceedBudget()
    {
        var teams = new List<TestTeam>
        {
            new() { Name = "Expensive1", Seed = 1, FantasyValue = 100 },
            new() { Name = "Expensive2", Seed = 8, FantasyValue = 100 }
        };

        var result = FantasyPickForMeService.AddUnderdogVsFavoritesTeamsUpToBudget(
            teams, new List<TestTeam>(), 10, 50);

        Assert.That(result, Is.Empty,
            "Should return empty when no team fits the budget");
    }

    #endregion

    #region AddRandomElementsUpToBudget

    [Test]
    public void AddRandom_ReturnsNonEmptyList_WhenTeamsAvailable()
    {
        var teams = CreateStandard32Teams();

        var result = FantasyPickForMeService.AddRandomElementsUpToBudget(
            teams, new List<TestTeam>(), 300);

        Assert.That(result, Is.Not.Empty);
    }

    [Test]
    public void AddRandom_DoesNotExceedSalaryCap()
    {
        var teams = CreateStandard32Teams();
        const decimal salaryCap = 250;

        var result = FantasyPickForMeService.AddRandomElementsUpToBudget(
            teams, new List<TestTeam>(), salaryCap);

        Assert.That(result.Sum(t => t.FantasyValue), Is.LessThanOrEqualTo(salaryCap));
    }

    [Test]
    public void AddRandom_ReturnsEmptyList_WhenAllTeamsExceedBudget()
    {
        var teams = new List<TestTeam>
        {
            new() { Name = "Expensive1", Seed = 1, FantasyValue = 100 },
            new() { Name = "Expensive2", Seed = 2, FantasyValue = 200 }
        };

        var result = FantasyPickForMeService.AddRandomElementsUpToBudget(
            teams, new List<TestTeam>(), 10);

        Assert.That(result, Is.Empty);
    }

    #endregion

    #region ShouldSelectFromFavorites

    [Test]
    public void ShouldSelectFromFavorites_ReturnsFalse_WhenTargetIs0()
    {
        Assert.That(FantasyPickForMeService.ShouldSelectFromFavorites(50, 0), Is.False);
    }

    [Test]
    public void ShouldSelectFromFavorites_ReturnsTrue_WhenTargetIs100()
    {
        Assert.That(FantasyPickForMeService.ShouldSelectFromFavorites(50, 100), Is.True);
    }

    [Test]
    public void ShouldSelectFromFavorites_ReturnsTrue_WhenCurrentBelowTarget()
    {
        Assert.That(FantasyPickForMeService.ShouldSelectFromFavorites(30, 50), Is.True);
    }

    [Test]
    public void ShouldSelectFromFavorites_ReturnsFalse_WhenCurrentAboveTarget()
    {
        Assert.That(FantasyPickForMeService.ShouldSelectFromFavorites(70, 50), Is.False);
    }

    #endregion

    #region CalculateFavoritesPercentage

    [Test]
    public void CalculateFavoritesPercentage_ReturnsZero_WhenListEmpty()
    {
        var result = FantasyPickForMeService.CalculateFavoritesPercentage(
            new List<TestTeam>(), 5m);

        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void CalculateFavoritesPercentage_Returns50_WhenHalfAreFavorites()
    {
        var teams = new List<TestTeam>
        {
            new() { Seed = 1, FantasyValue = 10 }, // favorite (< 5)
            new() { Seed = 8, FantasyValue = 10 }  // underdog (> 5)
        };

        var result = FantasyPickForMeService.CalculateFavoritesPercentage(teams, 5m);

        Assert.That(result, Is.EqualTo(50));
    }

    [Test]
    public void CalculateFavoritesPercentage_Returns100_WhenAllAreFavorites()
    {
        var teams = new List<TestTeam>
        {
            new() { Seed = 1, FantasyValue = 10 },
            new() { Seed = 2, FantasyValue = 10 }
        };

        var result = FantasyPickForMeService.CalculateFavoritesPercentage(teams, 5m);

        Assert.That(result, Is.EqualTo(100));
    }

    [Test]
    public void CalculateFavoritesPercentage_CountsTeamAtAverageSeedAsFavorite()
    {
        var teams = new List<TestTeam>
        {
            new() { Seed = 5, FantasyValue = 10 }, // seed == average → favorite
            new() { Seed = 8, FantasyValue = 10 }  // seed > average → underdog
        };

        var result = FantasyPickForMeService.CalculateFavoritesPercentage(teams, 5m);

        Assert.That(result, Is.EqualTo(50));
    }

    #endregion
}
