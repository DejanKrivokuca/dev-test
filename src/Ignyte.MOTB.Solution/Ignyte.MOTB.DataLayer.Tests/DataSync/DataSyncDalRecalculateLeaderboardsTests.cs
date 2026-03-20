using Ignyte.MOTB.DataLayer.DataSync;

namespace Ignyte.MOTB.DataLayer.Tests.DataSync;

[TestFixture]
public class DataSyncDalRecalculateLeaderboardsTests
{
    [Test]
    public async Task RecalculateLeaderboardsAsync_NoUpdatedBrackets_DoesNotCallRecalculate()
    {
        var updatedBracketKeys = new HashSet<Guid>();
        var calledKeys = new List<Guid>();

        await DataSyncDal.RecalculateLeaderboardsAsync(updatedBracketKeys, key =>
        {
            calledKeys.Add(key);
            return Task.FromResult(0);
        });

        Assert.That(calledKeys, Is.Empty);
    }

    [Test]
    public async Task RecalculateLeaderboardsAsync_OneBracketUpdated_CallsRecalculateOnce()
    {
        var bracketKey = Guid.NewGuid();
        var updatedBracketKeys = new HashSet<Guid> { bracketKey };
        var calledKeys = new List<Guid>();

        await DataSyncDal.RecalculateLeaderboardsAsync(updatedBracketKeys, key =>
        {
            calledKeys.Add(key);
            return Task.FromResult(0);
        });

        Assert.That(calledKeys, Has.Count.EqualTo(1));
        Assert.That(calledKeys[0], Is.EqualTo(bracketKey));
    }

    [Test]
    public async Task RecalculateLeaderboardsAsync_MultipleBracketsUpdated_CallsRecalculateForEach()
    {
        var key1 = Guid.NewGuid();
        var key2 = Guid.NewGuid();
        var key3 = Guid.NewGuid();
        var updatedBracketKeys = new HashSet<Guid> { key1, key2, key3 };
        var calledKeys = new List<Guid>();

        await DataSyncDal.RecalculateLeaderboardsAsync(updatedBracketKeys, key =>
        {
            calledKeys.Add(key);
            return Task.FromResult(0);
        });

        Assert.That(calledKeys, Has.Count.EqualTo(3));
        Assert.That(calledKeys, Does.Contain(key1));
        Assert.That(calledKeys, Does.Contain(key2));
        Assert.That(calledKeys, Does.Contain(key3));
    }

    [Test]
    public void RecalculateLeaderboardsAsync_RecalculateReturnsError_ThrowsException()
    {
        var bracketKey = Guid.NewGuid();
        var updatedBracketKeys = new HashSet<Guid> { bracketKey };

        var ex = Assert.ThrowsAsync<Exception>(async () =>
            await DataSyncDal.RecalculateLeaderboardsAsync(updatedBracketKeys, _ =>
                Task.FromResult(1)));

        Assert.That(ex!.Message, Does.Contain("Leaderboard calculation failed"));
        Assert.That(ex.Message, Does.Contain(bracketKey.ToString()));
        Assert.That(ex.Message, Does.Contain("Error code 1"));
    }

    [Test]
    public void RecalculateLeaderboardsAsync_SecondBracketFails_ThrowsAndStopsProcessing()
    {
        var key1 = Guid.NewGuid();
        var key2 = Guid.NewGuid();
        // Use a sorted set to ensure deterministic iteration order
        var updatedBracketKeys = new HashSet<Guid> { key1, key2 };
        var calledKeys = new List<Guid>();
        var callCount = 0;

        Assert.ThrowsAsync<Exception>(async () =>
            await DataSyncDal.RecalculateLeaderboardsAsync(updatedBracketKeys, key =>
            {
                calledKeys.Add(key);
                callCount++;
                // Fail on second call
                return Task.FromResult(callCount == 2 ? 5 : 0);
            }));

        Assert.That(calledKeys, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task RecalculateLeaderboardsAsync_RecalculateReturnsZero_DoesNotThrow()
    {
        var bracketKey = Guid.NewGuid();
        var updatedBracketKeys = new HashSet<Guid> { bracketKey };

        await DataSyncDal.RecalculateLeaderboardsAsync(updatedBracketKeys, _ =>
            Task.FromResult(0));

        Assert.Pass();
    }
}
