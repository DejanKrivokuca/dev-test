using Ignyte.MOTB.BusinessLayer.Games;

namespace Ignyte.MOTB.BusinessLayer.Tests.Games;

[TestFixture]
public class BracketGameLinkerTests
{
    /// <summary>
    /// Builds an 8-team single-elimination bracket (7 games, 3 rounds).
    /// Round 1: games 1-4, Round 2: games 1-2, Round 3: game 1 (final).
    /// </summary>
    private static Dictionary<(int RoundNumber, int GameNumber), Guid?> Build8TeamBracket()
    {
        var map = new Dictionary<(int RoundNumber, int GameNumber), Guid?>
        {
            // Round 1 — 4 games
            [(1, 1)] = Guid.NewGuid(),
            [(1, 2)] = Guid.NewGuid(),
            [(1, 3)] = Guid.NewGuid(),
            [(1, 4)] = Guid.NewGuid(),
            // Round 2 — 2 games
            [(2, 1)] = Guid.NewGuid(),
            [(2, 2)] = Guid.NewGuid(),
            // Round 3 — 1 game (final)
            [(3, 1)] = Guid.NewGuid(),
        };
        return map;
    }

    [Test]
    public void ComputeParentChildLinks_Returns3Links_For8TeamBracket()
    {
        var map = Build8TeamBracket();

        var links = BracketGameLinker.ComputeParentChildLinks(map);

        Assert.That(links, Has.Count.EqualTo(3));
    }

    [Test]
    public void ComputeParentChildLinks_CorrectlyCalculatesParentKeys_8TeamBracket()
    {
        var map = Build8TeamBracket();

        var links = BracketGameLinker.ComputeParentChildLinks(map);

        // Round 3, Game 1 (final): feeds from Round 2 Game 1 and Game 2
        var final = links.First(l => l.RoundNumber == 3 && l.GameNumber == 1);
        Assert.That(final.Team1PreviousGameKey, Is.EqualTo(map[(2, 1)]));
        Assert.That(final.Team2PreviousGameKey, Is.EqualTo(map[(2, 2)]));

        // Round 2, Game 1: feeds from Round 1 Game 1 and Game 2
        var semi1 = links.First(l => l.RoundNumber == 2 && l.GameNumber == 1);
        Assert.That(semi1.Team1PreviousGameKey, Is.EqualTo(map[(1, 1)]));
        Assert.That(semi1.Team2PreviousGameKey, Is.EqualTo(map[(1, 2)]));

        // Round 2, Game 2: feeds from Round 1 Game 3 and Game 4
        var semi2 = links.First(l => l.RoundNumber == 2 && l.GameNumber == 2);
        Assert.That(semi2.Team1PreviousGameKey, Is.EqualTo(map[(1, 3)]));
        Assert.That(semi2.Team2PreviousGameKey, Is.EqualTo(map[(1, 4)]));
    }

    [Test]
    public void ComputeParentChildLinks_RoundOneGames_ShouldNotHaveParentLinks()
    {
        var map = Build8TeamBracket();

        var links = BracketGameLinker.ComputeParentChildLinks(map);

        Assert.That(links.Where(l => l.RoundNumber == 1), Is.Empty);
    }

    [Test]
    public void ComputeParentChildLinks_SkipsNullKeyedEntries()
    {
        var map = new Dictionary<(int RoundNumber, int GameNumber), Guid?>
        {
            [(1, 1)] = Guid.NewGuid(),
            [(1, 2)] = Guid.NewGuid(),
            [(2, 1)] = null, // null game key — should be skipped
        };

        var links = BracketGameLinker.ComputeParentChildLinks(map);

        Assert.That(links, Is.Empty);
    }
}
