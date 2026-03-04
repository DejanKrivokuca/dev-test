namespace Ignyte.MOTB.BusinessLayer.Games;

/// <summary>
/// Computes parent-child game links for tournament bracket rounds.
/// </summary>
public static class BracketGameLinker
{
    /// <summary>
    /// A link from a game in round 2+ to its two feeder games in the previous round.
    /// </summary>
    public record ParentChildLink(
        int RoundNumber,
        int GameNumber,
        Guid GameKey,
        Guid Team1PreviousGameKey,
        Guid Team2PreviousGameKey);

    /// <summary>
    /// Pure algorithm that calculates parent game keys for every game in round 2+.
    /// Null-keyed entries are skipped. Formula:
    ///   Team1Previous = (roundNumber - 1, gameNumber * 2 - 1)
    ///   Team2Previous = (roundNumber - 1, gameNumber * 2)
    /// </summary>
    public static List<ParentChildLink> ComputeParentChildLinks(
        Dictionary<(int RoundNumber, int GameNumber), Guid?> gameKeyMap)
    {
        var links = new List<ParentChildLink>();

        foreach (var ((roundNumber, gameNumber), gameKey) in gameKeyMap)
        {
            if (gameKey == null) continue;
            if (roundNumber <= 1) continue;

            var team1Key = (roundNumber - 1, gameNumber * 2 - 1);
            var team2Key = (roundNumber - 1, gameNumber * 2);

            if (!gameKeyMap.TryGetValue(team1Key, out var team1PreviousGameKey) || team1PreviousGameKey == null) continue;
            if (!gameKeyMap.TryGetValue(team2Key, out var team2PreviousGameKey) || team2PreviousGameKey == null) continue;

            links.Add(new ParentChildLink(
                roundNumber,
                gameNumber,
                gameKey.Value,
                team1PreviousGameKey.Value,
                team2PreviousGameKey.Value));
        }

        return links.OrderByDescending(l => l.RoundNumber).ThenBy(l => l.GameNumber).ToList();
    }
}
